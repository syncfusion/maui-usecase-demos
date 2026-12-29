namespace MindMapMaker.Models;

public enum TopicShape
{
    RoundedRectangle,
    Rectangle,
    Ellipse,
    Diamond,
    Hexagon,
    Octagon,
    Pentagon,
    Triangle,
    Star,
    Parallelogram,
    Cylinder,
    Decagon,
    Trapezoid,
}

/// <summary>Side of the central topic. Auto asks the app to choose the side by balance.</summary>
public enum BranchSide
{
    Auto,
    Left,
    Right,
}

public enum ConnectorKind
{
    Straight,
    Bezier,
}

public enum StrokePattern
{
    Solid,
    Dashed,
    Dotted,
}

/// <summary>Horizontal grows the map left and right; Vertical grows it up and down.</summary>
public enum MapOrientation
{
    Horizontal,
    Vertical,
}

/// <summary>Arrangement of the main topics around the central topic.</summary>
public enum MapLayoutStyle
{
    Balanced,
    Right,
    Left,
    Compact,
}
