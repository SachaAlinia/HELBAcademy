// Presentation / PaintedControl.cs
// Sert de base aux contrôles dessinés : WinForms fournit la surface, puis chaque contrôle y
// dessine son contenu.

using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace HeroAcademy.Presentation.Controls;

public abstract class PaintedControl : Control
{
    protected PaintedControl()
    {
        // WinForms prépare le dessin en mémoire avant de l’afficher, pour limiter le
        // scintillement.
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            using SolidBrush background = new(Theme.Background);
            e.Graphics.FillRectangle(background, e.ClipRectangle);
            return;
        }

        base.OnPaintBackground(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        if (Width > 4 && Height > 4) Draw(e.Graphics);
    }

    protected abstract void Draw(Graphics g);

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
