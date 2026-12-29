using Microsoft.Maui.Graphics;

namespace mind_map_maker.Controls;

/// <summary>A small yellow diagram glyph: one root node linked to two child nodes.</summary>
public sealed class DiagramIconDrawable : IDrawable
{
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var accent = Color.FromArgb("#FFC83D");
        canvas.StrokeColor = accent;
        canvas.StrokeSize = 1.5f;

        var w = dirtyRect.Width;
        var h = dirtyRect.Height;
        var rootX = w * 0.08f;
        var rootY = h * 0.35f;
        var nodeW = w * 0.42f;
        var nodeH = h * 0.30f;

        canvas.DrawLine(rootX + nodeW, rootY + nodeH / 2, w * 0.62f, h * 0.2f);
        canvas.DrawLine(rootX + nodeW, rootY + nodeH / 2, w * 0.62f, h * 0.8f);

        canvas.FillColor = accent;
        canvas.FillRoundedRectangle(rootX, rootY, nodeW, nodeH, 2);
        canvas.FillRoundedRectangle(w * 0.58f, h * 0.05f, w * 0.38f, h * 0.28f, 2);
        canvas.FillRoundedRectangle(w * 0.58f, h * 0.66f, w * 0.38f, h * 0.28f, 2);
    }
}
