using System.Text.RegularExpressions;

namespace SOPQualityManagement.Services;

public enum SectionChange
{
    Unchanged,
    Modified,
    Added,
    Removed
}

/// <summary>One heading and its body in a revision, with how it differs from the other revision.</summary>
public sealed class ComparisonSection
{
    public string Heading { get; init; } = string.Empty;
    public string BodyHtml { get; init; } = string.Empty;
    public SectionChange Change { get; init; }

    public bool HasBadge => Change != SectionChange.Unchanged;
    public string ChangeLabel => Change.ToString();
}

public sealed record RevisionComparison(bool HasPrevious, IReadOnlyList<ComparisonSection> Previous, IReadOnlyList<ComparisonSection> Current)
{
    public int ChangedCount => Current.Count(s => s.Change != SectionChange.Unchanged) + Previous.Count(s => s.Change == SectionChange.Removed);
}

/// <summary>
/// Simple per-section revision comparison: splits the HTML at h1–h3 headings and compares sections by heading
/// text and normalized body text. This is not Word-style track changes.
/// </summary>
public static partial class RevisionComparer
{
    public static RevisionComparison Compare(string? previousHtml, string currentHtml)
    {
        var current = Split(currentHtml);
        if (previousHtml is null)
        {
            return new RevisionComparison(false, [],
                current.Select(s => new ComparisonSection { Heading = s.Heading, BodyHtml = s.Body }).ToList());
        }

        var previous = Split(previousHtml);
        var previousByHeading = previous.GroupBy(s => Key(s.Heading)).ToDictionary(g => g.Key, g => g.First());
        var currentKeys = current.Select(s => Key(s.Heading)).ToHashSet();

        var currentSections = current.Select(s =>
        {
            var change = previousByHeading.TryGetValue(Key(s.Heading), out var old)
                ? (Normalize(old.Body) == Normalize(s.Body) ? SectionChange.Unchanged : SectionChange.Modified)
                : SectionChange.Added;
            return new ComparisonSection { Heading = s.Heading, BodyHtml = s.Body, Change = change };
        }).ToList();

        var previousSections = previous.Select(s =>
        {
            var key = Key(s.Heading);
            var change = !currentKeys.Contains(key)
                ? SectionChange.Removed
                : currentSections.First(c => Key(c.Heading) == key).Change == SectionChange.Modified ? SectionChange.Modified : SectionChange.Unchanged;
            return new ComparisonSection { Heading = s.Heading, BodyHtml = s.Body, Change = change };
        }).ToList();

        return new RevisionComparison(true, previousSections, currentSections);
    }

    private static List<(string Heading, string Body)> Split(string html)
    {
        var sections = new List<(string, string)>();
        var matches = HeadingRegex().Matches(html ?? string.Empty);
        var firstStart = matches.Count > 0 ? matches[0].Index : (html ?? string.Empty).Length;
        var intro = (html ?? string.Empty)[..firstStart];
        if (SOPService.ValidateContent(intro))
        {
            sections.Add(("Introduction", intro));
        }

        for (var i = 0; i < matches.Count; i++)
        {
            var start = matches[i].Index + matches[i].Length;
            var end = i + 1 < matches.Count ? matches[i + 1].Index : html!.Length;
            sections.Add((SOPService.ToPlainText(matches[i].Groups[1].Value), html![start..end]));
        }
        return sections;
    }

    private static string Key(string heading) => heading.Trim().ToLowerInvariant();

    private static string Normalize(string html) => SOPService.ToPlainText(html).ToLowerInvariant();

    [GeneratedRegex(@"<h[1-3][^>]*>(.*?)</h[1-3]>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex HeadingRegex();
}
