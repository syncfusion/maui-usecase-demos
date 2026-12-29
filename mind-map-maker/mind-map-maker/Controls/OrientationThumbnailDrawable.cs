using Microsoft.Maui.Graphics;
using MindMapMaker.Models;

namespace mind_map_maker.Controls;

/// <summary>Draws a small preview of one layout style: a root with its main topics on each side.</summary>
public sealed class OrientationThumbnailDrawable : IDrawable
{
    public MapLayoutStyle Style { get; init; }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FillColor = Colors.White;
        canvas.FillRectangle(dirtyRect);

        var (leftCount, rightCount, gapX, gapY) = Style switch
        {
            MapLayoutStyle.Left => (3, 0, 40f, 13f),
            MapLayoutStyle.Right => (0, 3, 40f, 13f),
            MapLayoutStyle.Compact => (2, 2, 26f, 9f),
            _ => (2, 2, 40f, 13f),
        };

        var cx = dirtyRect.Center.X;
        var cy = dirtyRect.Center.Y;
        const float rootWidth = 22;
        const float rootHeight = 12;

        canvas.StrokeColor = Color.FromArgb("#9E9E9E");
        canvas.StrokeSize = 1;
        DrawSide(canvas, cx, cy, rootWidth, -1, leftCount, gapX, gapY);
        DrawSide(canvas, cx, cy, rootWidth, 1, rightCount, gapX, gapY);

        canvas.FillColor = Color.FromArgb("#D3EBFC");
        canvas.StrokeColor = Color.FromArgb("#75BDF1");
        canvas.FillRoundedRectangle(cx - rootWidth / 2, cy - rootHeight / 2, rootWidth, rootHeight, 6);
        canvas.DrawRoundedRectangle(cx - rootWidth / 2, cy - rootHeight / 2, rootWidth, rootHeight, 6);
    }

    private static void DrawSide(ICanvas canvas, float cx, float cy, float rootWidth, int sign, int count, float gapX, float gapY)
    {
        const float childWidth = 14;
        const float childHeight = 6;
        for (var i = 0; i < count; i++)
        {
            var childX = cx + sign * gapX;
            var childY = cy + (i - (count - 1) / 2f) * gapY;
            canvas.DrawLine(cx + sign * rootWidth / 2, cy, childX, childY);

            canvas.FillColor = Color.FromArgb("#BDBDBD");
            canvas.FillRoundedRectangle(childX - childWidth / 2, childY - childHeight / 2, childWidth, childHeight, 2);
        }
    }
}
