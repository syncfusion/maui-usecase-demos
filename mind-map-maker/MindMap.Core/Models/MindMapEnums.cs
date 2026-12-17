namespace MindMapMaker.Core.Models;

public enum TopicShape
{
    RoundedRectangle,
    Rectangle,
    Ellipse,
}

/// <summary>Side of the central topic. Auto asks the app to choose the side by balance.</summary>
public enum BranchSide
{
    Auto,
    Left,
    Right,
}

/// <summary>Bezier is not offered: the spike (S3) found no Bezier segment in SfDiagram, so Section 12 falls back to Orthogonal.</summary>
public enum ConnectorKind
{
    Straight,
    Orthogonal,
}
