namespace SprintManagementBoard;

/// <summary>
/// GanttTaskModel is a row of the Gantt chart. A parent row represents a team member with the date span and average progress of their tasks; its children are the individual tasks.
/// </summary>
public class GanttTaskModel
{
    /// <summary>
    /// Gets or sets the unique row identifier within the Gantt chart.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the display name of the row (member name for parent rows, task title for task rows).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the start date of the row.
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// Gets or sets the end date of the row.
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Gets or sets the progress of the row as a percentage (0-100).
    /// </summary>
    public int Progress { get; set; }

    /// <summary>
    /// Gets or sets the predecessor row ids, comma separated, in the format expected by the Gantt dependency mapping.
    /// </summary>
    public string? Predecessors { get; set; }

    /// <summary>
    /// Gets or sets the child rows (the tasks of a team member).
    /// </summary>
    public List<GanttTaskModel> Children { get; set; } = new();
}
