namespace SOPQualityManagement.Models;

public enum SOPStatus
{
    Draft,
    InReview,
    ChangesRequested,
    Approved,
    Published
}

public enum AuditEventType
{
    SopUploaded,
    DocumentEdited,
    RevisionCreated,
    ReviewerAssigned,
    ReviewCommentAdded,
    ChangesRequested,
    ReviewApproved,
    SignatureCaptured,
    DocumentPublished
}

public enum WorkflowAction
{
    Edit,
    Save,
    Submit,
    Comment,
    RequestChanges,
    Approve,
    Preview,
    Sign,
    Publish,
    View,
    Export,
    ViewTimeline,
    CreateRevision
}

public enum ReviewKind
{
    Comment,
    ChangesRequested,
    Approved
}

public static class StatusText
{
    public static string ToDisplay(this SOPStatus status) => status switch
    {
        SOPStatus.InReview => "In Review",
        SOPStatus.ChangesRequested => "Changes Requested",
        _ => status.ToString()
    };

    public static string ToDisplay(this WorkflowAction action) => action switch
    {
        WorkflowAction.RequestChanges => "Request Changes",
        WorkflowAction.ViewTimeline => "View Timeline",
        WorkflowAction.CreateRevision => "Create Revision",
        _ => action.ToString()
    };
}
