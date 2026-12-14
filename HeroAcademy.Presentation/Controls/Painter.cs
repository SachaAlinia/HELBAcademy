// Presentation / Painter.cs
// Construit les formes arrondies réutilisées par les contrôles de l’interface.

using System.Drawing.Drawing2D;

namespace HeroAcademy.Presentation.Controls;

public static class Painter
{
    public static void RoundedRectangle(Graphics g, RectangleF rect, Color top, Color bottom, Color edge,
        float radius = 9, bool dashed = false)
    {
        if (rect.Width <= 1 || rect.Height <= 1) return;
        float d = Math.Min(2 * radius, Math.Min(rect.Width, rect.Height));
        // Les quatre arcs forment un seul contour qui peut être rempli puis bordé.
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

}
