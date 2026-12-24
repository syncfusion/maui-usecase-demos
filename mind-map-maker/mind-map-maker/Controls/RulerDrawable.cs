using Microsoft.Maui.Graphics;

namespace mind_map_maker.Controls;

/// <summary>
/// A lightweight ruler drawn with a GraphicsView. SfDiagram has no native ruler in this package version,
/// so the ruler sits beside the diagram and does not take input. Tick spacing follows the diagram zoom.
/// </summary>
public sealed class RulerDrawable : IDrawable
{
    private const int MinorUnits = 10;
    private const int MajorEvery = 5;

    public bool IsHorizontal { get; init; }

    public double Zoom { get; set; } = 1;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FillColor = Color.FromArgb("#F2F2F2");
        canvas.FillRectangle(dirtyRect);

        canvas.StrokeColor = Color.FromArgb("#8A8A8A");
        canvas.StrokeSize = 1;
        canvas.FontColor = Color.FromArgb("#5F6368");
        canvas.FontSize = 9;

        var length = IsHorizontal ? dirtyRect.Width : dirtyRect.Height;
        var thickness = IsHorizontal ? dirtyRect.Height : dirtyRect.Width;
        var step = (float)(MinorUnits * Zoom);

        for (var i = 0; i * step < length; i++)
        {
            var position = i * step;
            var isMajor = i % MajorEvery == 0;
            var tick = isMajor ? thickness * 0.6f : thickness * 0.3f;

            if (IsHorizontal)
            {
                canvas.DrawLine(position, thickness - tick, position, thickness);
                if (isMajor)
                {
                    canvas.DrawString((i * MinorUnits).ToString(), position + 2, 0, 40, thickness - tick,
                        HorizontalAlignment.Left, VerticalAlignment.Top);
                }
            }
            else
            {
                canvas.DrawLine(thickness - tick, position, thickness, position);
                if (isMajor)
                {
                    canvas.DrawString((i * MinorUnits).ToString(), 0, position + 2, thickness - tick, 14,
                        HorizontalAlignment.Left, VerticalAlignment.Top);
                }
            }
        }
    }
}
