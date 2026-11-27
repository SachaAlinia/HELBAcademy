using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.ComponentModel;

namespace HeroAcademy.Presentation.Controls;

public abstract class PaintedControl : Control
{
    protected PaintedControl()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        if (Width > 4 && Height > 4) Draw(e.Graphics);
    }

    protected abstract void Draw(Graphics g);

    protected static void Surface(Graphics g, RectangleF rect, Color top, Color bottom, Color edge,
        float radius = 9, bool dashed = false)
    {
        if (rect.Width <= 1 || rect.Height <= 1) return;
        float d = Math.Min(2 * radius, Math.Min(rect.Width, rect.Height));
        using GraphicsPath path = new();
        path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        using LinearGradientBrush fill = new(rect, top, bottom, 90);
        using Pen pen = new(edge);
        if (dashed) pen.DashStyle = DashStyle.Dash;
        g.FillPath(fill, path);
        g.DrawPath(pen, path);
    }

    protected static void CaptionText(Graphics g, string text, Rectangle rect, Font font, Color color, bool center = false)
    {
        if (rect.Width <= 0 || rect.Height <= 0) return;
        var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        if (center) flags |= TextFormatFlags.HorizontalCenter;
        TextRenderer.DrawText(g, text, font, rect, color, flags);
    }

    protected RectangleF BoundsInside => new(1, 1, Width - 3, Height - 3);
}
