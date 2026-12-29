using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using SOPQualityManagement.Models;

namespace SOPQualityManagement.Services;

/// <summary>Metadata entered on Upload SOP for a new document.</summary>
public sealed record NewSopRequest(string Title, string Department, string Owner, string SopType, string ContentHtml,
    string? SourceFileName, string? TemplateId, string SourceDescription, byte[]? OriginalFile);

/// <summary>
/// Holds the SOPs in memory, applies the workflow rules, records audit events and revision snapshots,
/// and saves every change through LocalDataService. A change is applied to a copy, saved, and only then swapped in,
/// so a failed save leaves the data as it was.
/// </summary>
public sealed partial class SOPService
{
    public const string CurrentUser = "Dr. Elena Vance";
    public const string CurrentUserTitle = "QA Director";
    public const string SaveFailedMessage = "Could not save. Your changes are kept — try again.";

    /// <summary>The Status Rules table: the statuses in which each action is allowed.</summary>
    private static readonly Dictionary<WorkflowAction, SOPStatus[]> Rules = new()
    {
        [WorkflowAction.Edit] = [SOPStatus.Draft, SOPStatus.ChangesRequested],
        [WorkflowAction.Save] = [SOPStatus.Draft, SOPStatus.ChangesRequested],
        [WorkflowAction.Submit] = [SOPStatus.Draft, SOPStatus.ChangesRequested],
        [WorkflowAction.Comment] = [SOPStatus.InReview],
        [WorkflowAction.RequestChanges] = [SOPStatus.InReview],
        [WorkflowAction.Approve] = [SOPStatus.InReview],
        [WorkflowAction.Preview] = [SOPStatus.Approved],
        [WorkflowAction.Sign] = [SOPStatus.Approved],
        [WorkflowAction.Publish] = [SOPStatus.Approved],
        [WorkflowAction.View] = [SOPStatus.Draft, SOPStatus.InReview, SOPStatus.ChangesRequested, SOPStatus.Approved, SOPStatus.Published],
        [WorkflowAction.Export] = [SOPStatus.Published],
        [WorkflowAction.ViewTimeline] = [SOPStatus.Draft, SOPStatus.InReview, SOPStatus.ChangesRequested, SOPStatus.Approved, SOPStatus.Published],
        [WorkflowAction.CreateRevision] = [SOPStatus.Published]
    };

    private static readonly Dictionary<string, string> TypePrefixes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Manufacturing"] = "MFG",
        ["Laboratory"] = "LAB",
        ["Healthcare"] = "HLT"
    };

    private readonly LocalDataService _store;
    private readonly TimeProvider _time;
    private readonly ILogger<SOPService> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private SOPData _data = new();
    private Task? _initTask;
    private SOPModel? _currentSop;

    public SOPService(LocalDataService store, TimeProvider time, ILogger<SOPService> logger)
    {
        _store = store;
        _time = time;
        _logger = logger;
    }

    /// <summary>Raised after any successful change, and when the current SOP changes.</summary>
    public event EventHandler? Changed;

    public IReadOnlyList<SOPModel> Sops => _data.Sops;
    public IReadOnlyList<SOPTemplateModel> Templates => _data.Reference.Templates;
    public IReadOnlyList<string> Departments => _data.Reference.Departments;
    public IReadOnlyList<string> SopTypes => _data.Reference.SopTypes;
    public IReadOnlyList<SampleUser> Users => _data.Reference.Users;
    public string? LoadNotice => _store.LoadNotice;

    public int PendingApprovalCount => Sops.Count(s => s.Status is SOPStatus.InReview or SOPStatus.Approved);

    /// <summary>The SOP every workflow page works on.</summary>
    public SOPModel? CurrentSop
    {
        get => _currentSop;
        set
        {
            _currentSop = value;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }

    public Task InitializeAsync() => _initTask ??= LoadAsync();

    private async Task LoadAsync()
    {
        _data = await _store.LoadAsync();
    }

    public SOPModel? Find(string id) => Sops.FirstOrDefault(s => s.Id == id);

    public bool CanPerform(SOPModel sop, WorkflowAction action) =>
        Rules.TryGetValue(action, out var allowed) && allowed.Contains(sop.Status);

    public static string RejectionMessage(SOPModel sop, WorkflowAction action) =>
        $"{action.ToDisplay()} is not allowed while the SOP is {sop.Status.ToDisplay()}.";

    /// <summary>Content is valid when it has any text after removing markup and white space.</summary>
    public static bool ValidateContent(string? html) => !string.IsNullOrWhiteSpace(ToPlainText(html));

    public static string ToPlainText(string? html)
    {
        if (string.IsNullOrEmpty(html))
        {
            return string.Empty;
        }
        var text = TagRegex().Replace(html, " ");
        text = WebUtility.HtmlDecode(text).Replace('\u00A0', ' ');
        return SpaceRegex().Replace(text, " ").Trim();
    }

    public IReadOnlyList<AuditEventModel> GetTimeline(string sopId) =>
        _data.Events
            .Select((e, index) => (e, index))
            .Where(x => x.e.SopId == sopId)
            .OrderByDescending(x => x.e.OccurredOn)
            .ThenByDescending(x => x.index)
            .Select(x => x.e)
            .ToList();

    public IReadOnlyList<ReviewCommentModel> GetComments(string sopId) =>
        _data.Reviews.Where(r => r.SopId == sopId && r.Kind is ReviewKind.Comment or ReviewKind.ChangesRequested)
            .OrderByDescending(r => r.CreatedOn).ToList();

    public IReadOnlyList<ReviewCommentModel> GetDecisions(string sopId) =>
        _data.Reviews.Where(r => r.SopId == sopId && r.Kind is ReviewKind.ChangesRequested or ReviewKind.Approved)
            .OrderByDescending(r => r.CreatedOn).ToList();

    /// <summary>The reviewer comments that asked for the current changes (shown in the Editor).</summary>
    public IReadOnlyList<ReviewCommentModel> GetChangeRequests(SOPModel sop) =>
        _data.Reviews.Where(r => r.SopId == sop.Id && r.Version == sop.Version && r.Kind == ReviewKind.ChangesRequested)
            .OrderByDescending(r => r.CreatedOn).ToList();

    /// <summary>The revision the current content is compared with, or null for a first submission.</summary>
    public SOPRevisionModel? GetPreviousRevision(SOPModel sop)
    {
        var revisions = sop.Revisions.OrderBy(r => r.CreatedOn).ToList();
        if (revisions.Count == 0)
        {
            return null;
        }
        var last = revisions[^1];
        var lastIsCurrent = last.Version == sop.Version && last.Status == sop.Status && last.ContentHtml == sop.ContentHtml;
        if (!lastIsCurrent)
        {
            return last;
        }
        // Skip snapshots of the same submission (for example the Approved copy of an In Review snapshot).
        for (var i = revisions.Count - 2; i >= 0; i--)
        {
            if (revisions[i].ContentHtml != sop.ContentHtml || revisions[i].Version != sop.Version)
            {
                return revisions[i];
            }
        }
        return null;
    }

    public RevisionComparison GetComparison(SOPModel sop) =>
        RevisionComparer.Compare(GetPreviousRevision(sop)?.ContentHtml, sop.ContentHtml);

    public SampleUser? DefaultReviewer(string department) =>
        Users.FirstOrDefault(u => u.IsDefaultReviewer && u.Department == department);

    public async Task<WorkflowResult> CreateAsync(NewSopRequest request)
    {
        await InitializeAsync();
        var prefix = TypePrefixes.TryGetValue(request.SopType, out var p) ? p : "GEN";
        var next = Sops
            .Where(s => s.Id.StartsWith($"SOP-{prefix}-", StringComparison.Ordinal))
            .Select(s => int.TryParse(s.Id[(prefix.Length + 5)..], out var n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max() + 1;
        var id = $"SOP-{prefix}-{next:000}";
        var now = Now;

        if (request.OriginalFile is { Length: > 0 })
        {
            try
            {
                await _store.SaveUploadAsync(id, request.OriginalFile);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                _logger.LogError(ex, "Could not keep the uploaded original for {Id}.", id);
                return WorkflowResult.Fail(SaveFailedMessage);
            }
        }

        var sop = new SOPModel
        {
            Id = id,
            Title = request.Title.Trim(),
            Department = request.Department,
            SopType = request.SopType,
            Owner = request.Owner,
            Version = "1.0",
            Status = SOPStatus.Draft,
            ContentHtml = request.ContentHtml,
            SourceFileName = request.SourceFileName,
            TemplateId = request.TemplateId,
            CreatedOn = now,
            LastUpdated = now
        };

        return await CommitAsync(sop, isNew: true, (s, data) =>
        {
            AddEvent(data, s, AuditEventType.SopUploaded, "SOP Uploaded", request.SourceDescription);
            return "SOP created.";
        });
    }

    public Task<WorkflowResult> SaveDraftAsync(string id, string html) =>
        ChangeAsync(id, WorkflowAction.Save, (s, data) =>
        {
            s.ContentHtml = html;
            s.LastUpdated = Now;
            AddEvent(data, s, AuditEventType.DocumentEdited, "Document Edited", "Draft content saved in the Rich Text Editor.");
            return "Draft saved";
        });

    public Task<WorkflowResult> SubmitAsync(string id, string html) =>
        ChangeAsync(id, WorkflowAction.Submit, (s, data) =>
        {
            if (!ValidateContent(html))
            {
                return Reject("Add SOP content before submitting for review.");
            }
            var resubmit = s.Status == SOPStatus.ChangesRequested;
            var reviewer = DefaultReviewer(s.Department)?.Name ?? CurrentUser;
            s.ContentHtml = html;
            s.Status = SOPStatus.InReview;
            s.Reviewer = reviewer;
            s.ReviewAssignedOn = Now;
            s.LastUpdated = Now;
            AddRevision(s, resubmit ? "Resubmitted after requested changes" : "Submitted for review");
            AddEvent(data, s, AuditEventType.ReviewerAssigned, "Reviewer Assigned",
                resubmit ? $"Resubmitted with the requested changes; routed to {reviewer}." : $"Routed to {reviewer} for review.");
            return resubmit ? "SOP resubmitted for review." : "SOP submitted for review.";
        });

    public Task<WorkflowResult> AddCommentAsync(string id, string text) =>
        ChangeAsync(id, WorkflowAction.Comment, (s, data) =>
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return Reject("Enter a comment before saving.");
            }
            AddReview(data, s, ReviewKind.Comment, text.Trim());
            AddEvent(data, s, AuditEventType.ReviewCommentAdded, "Review Comment Added", text.Trim());
            return "Comment added.";
        });

    public Task<WorkflowResult> RequestChangesAsync(string id, string comment) =>
        ChangeAsync(id, WorkflowAction.RequestChanges, (s, data) =>
        {
            if (string.IsNullOrWhiteSpace(comment))
            {
                return Reject("A review comment is required to request changes.");
            }
            s.Status = SOPStatus.ChangesRequested;
            s.LastUpdated = Now;
            AddReview(data, s, ReviewKind.ChangesRequested, comment.Trim());
            AddEvent(data, s, AuditEventType.ChangesRequested, "Changes Requested", comment.Trim());
            return "Changes requested. The author can now edit the SOP.";
        });

    public Task<WorkflowResult> ApproveAsync(string id) =>
        ChangeAsync(id, WorkflowAction.Approve, (s, data) =>
        {
            if (!ValidateContent(s.ContentHtml))
            {
                return Reject("This SOP has no content and cannot be approved.");
            }
            s.Status = SOPStatus.Approved;
            s.ApprovedBy = CurrentUser;
            s.ApprovedOn = Now;
            s.LastUpdated = Now;
            AddRevision(s, "Approved for publication");
            AddReview(data, s, ReviewKind.Approved, "Approved for publication.");
            AddEvent(data, s, AuditEventType.ReviewApproved, "Review Approved", $"Approved by {CurrentUser}; ready for signature and publication.");
            return "SOP approved. It can now be signed and published.";
        });

    public Task<WorkflowResult> PublishAsync(string id, string signatureStrokes, DateTime? effectiveDate) =>
        ChangeAsync(id, WorkflowAction.Publish, (s, data) =>
        {
            if (string.IsNullOrWhiteSpace(signatureStrokes))
            {
                return Reject("Sign in the signature box before publishing.");
            }
            if (effectiveDate is null)
            {
                return Reject("Select an effective date.");
            }
            var now = Now;
            s.Publication = new PublicationRecord
            {
                Approver = CurrentUser,
                EffectiveDate = DateTime.SpecifyKind(effectiveDate.Value.Date, DateTimeKind.Utc),
                PublishedOn = now,
                SignatureStrokes = signatureStrokes
            };
            AddEvent(data, s, AuditEventType.SignatureCaptured, "Signature Captured",
                "Electronic signature captured with the Syncfusion Signature Pad (demonstration only).");
            s.Status = SOPStatus.Published;
            s.LastUpdated = now;
            AddRevision(s, "Published as controlled SOP");
            AddEvent(data, s, AuditEventType.DocumentPublished, "Document Published",
                $"Released as a controlled {s.SopType.ToLowerInvariant()} SOP (effective {effectiveDate.Value:yyyy-MM-dd}).");
            return "SOP published.";
        });

    public Task<WorkflowResult> CreateRevisionAsync(string id) =>
        ChangeAsync(id, WorkflowAction.CreateRevision, (s, data) =>
        {
            var published = s.Version;
            s.Version = NextMinorVersion(s.Version);
            s.Status = SOPStatus.Draft;
            s.Reviewer = null;
            s.ReviewAssignedOn = null;
            s.ApprovedBy = null;
            s.ApprovedOn = null;
            s.Publication = null;
            s.LastUpdated = Now;
            AddEvent(data, s, AuditEventType.RevisionCreated, "Revision Created", $"Draft v{s.Version} created from published v{published}.");
            return $"Draft v{s.Version} created.";
        });

    public static string NextMinorVersion(string version)
    {
        var parts = version.Split('.');
        var major = int.TryParse(parts[0], out var m) ? m : 1;
        var minor = parts.Length > 1 && int.TryParse(parts[1], out var n) ? n : 0;
        return $"{major}.{minor + 1}";
    }

    private DateTime Now => _time.GetUtcNow().UtcDateTime;

    private sealed class RejectedException(string message) : Exception(message);

    private static string Reject(string message) => throw new RejectedException(message);

    private async Task<WorkflowResult> ChangeAsync(string id, WorkflowAction action, Func<SOPModel, SOPData, string> change)
    {
        await InitializeAsync();
        var existing = Find(id);
        if (existing is null)
        {
            return WorkflowResult.Fail("The SOP could not be found.");
        }
        if (!CanPerform(existing, action))
        {
            return WorkflowResult.Fail(RejectionMessage(existing, action));
        }
        return await CommitAsync(Clone(existing), isNew: false, change);
    }

    private async Task<WorkflowResult> CommitAsync(SOPModel copy, bool isNew, Func<SOPModel, SOPData, string> change)
    {
        await _gate.WaitAsync();
        try
        {
            var next = new SOPData
            {
                SchemaVersion = _data.SchemaVersion,
                Reference = _data.Reference,
                Sops = [.. _data.Sops],
                Reviews = [.. _data.Reviews],
                Events = [.. _data.Events]
            };

            string message;
            try
            {
                message = change(copy, next);
            }
            catch (RejectedException rejected)
            {
                return WorkflowResult.Fail(rejected.Message);
            }

            var index = next.Sops.FindIndex(s => s.Id == copy.Id);
            if (isNew || index < 0)
            {
                next.Sops.Add(copy);
            }
            else
            {
                next.Sops[index] = copy;
            }

            try
            {
                await _store.SaveAsync(next);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Saving {Id} failed.", copy.Id);
                return WorkflowResult.Fail(SaveFailedMessage);
            }

            _data = next;
            if (isNew || _currentSop?.Id == copy.Id)
            {
                _currentSop = copy;
            }
            Changed?.Invoke(this, EventArgs.Empty);
            return WorkflowResult.Ok(message, copy);
        }
        finally
        {
            _gate.Release();
        }
    }

    private void AddRevision(SOPModel sop, string note) =>
        sop.Revisions.Add(new SOPRevisionModel
        {
            Version = sop.Version,
            Status = sop.Status,
            ContentHtml = sop.ContentHtml,
            Author = sop.Status == SOPStatus.InReview ? sop.Owner : CurrentUser,
            CreatedOn = Now,
            Note = note
        });

    private void AddReview(SOPData data, SOPModel sop, ReviewKind kind, string text) =>
        data.Reviews.Add(new ReviewCommentModel
        {
            Id = $"RVW-{Guid.NewGuid():N}"[..12],
            SopId = sop.Id,
            Version = sop.Version,
            Reviewer = CurrentUser,
            Kind = kind,
            Text = text,
            CreatedOn = Now
        });

    private void AddEvent(SOPData data, SOPModel sop, AuditEventType type, string title, string description) =>
        data.Events.Add(new AuditEventModel
        {
            Id = $"EVT-{Guid.NewGuid():N}"[..12],
            SopId = sop.Id,
            Type = type,
            Title = title,
            Version = sop.Version,
            Description = description,
            PerformedBy = CurrentUser,
            OccurredOn = Now,
            Status = sop.Status
        });

    private static SOPModel Clone(SOPModel sop) =>
        JsonSerializer.Deserialize<SOPModel>(JsonSerializer.Serialize(sop, LocalDataService.JsonOptions), LocalDataService.JsonOptions)!;

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex TagRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex SpaceRegex();
}
