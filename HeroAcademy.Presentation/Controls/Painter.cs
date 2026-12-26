using System.Drawing.Drawing2D;

namespace HeroAcademy.Presentation.Controls;

// Les cartes, les jauges et les tuiles utilisent le même contour arrondi.
public static class Painter
{
    public static void RoundedRectangle(Graphics g, RectangleF rect, Color top, Color bottom, Color edge,
        float radius = 9, bool dashed = false)
    {
        if (rect.Width <= 1 || rect.Height <= 1)
        {
            return;
        }

        // Les quatre coins sont des quarts de cercle. Leur diamètre doit tenir
        // dans le plus petit côté, même pour une jauge presque vide.
        float diameter = Math.Min(2 * radius, Math.Min(rect.Width, rect.Height));
        float right = rect.Right - diameter;
        float bottomY = rect.Bottom - diameter;

        using var path = new GraphicsPath();
        path.AddArc(rect.Left, rect.Top, diameter, diameter, 180, 90);
        path.AddArc(right, rect.Top, diameter, diameter, 270, 90);
        path.AddArc(right, bottomY, diameter, diameter, 0, 90);
        path.AddArc(rect.Left, bottomY, diameter, diameter, 90, 90);
        path.CloseFigure();

        // using libère les objets GDI+ à la fin de chaque dessin.
        using var fill = new LinearGradientBrush(rect, top, bottom, 90);
        using var pen = new Pen(edge);
        if (dashed)
        {
            pen.DashStyle = DashStyle.Dash;
        }
        g.FillPath(fill, path);
        g.DrawPath(pen, path);
    }
}
