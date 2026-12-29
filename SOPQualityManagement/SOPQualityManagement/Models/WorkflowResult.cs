namespace SOPQualityManagement.Models;

/// <summary>The outcome of a workflow action: success, or the message that says why it was rejected.</summary>
public sealed record WorkflowResult(bool Success, string Message, SOPModel? Sop = null)
{
    public static WorkflowResult Ok(string message, SOPModel? sop = null) => new(true, message, sop);
    public static WorkflowResult Fail(string message) => new(false, message);
}
