using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace HeroAcademy.Presentation.Controls;

// Les cinq contrôles personnalisés partagent la préparation du dessin.
// Après un changement de propriété, Invalidate() demande à Windows de rappeler OnPaint.
public abstract class PaintedControl : Control
{
    protected PaintedControl()
    {
        DoubleBuffered = true; // Préparer l'image en mémoire pour éviter le scintillement.
        ResizeRedraw = true;   // Refaire les calculs quand la taille change.
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        // Dans le concepteur, le thème de la fenêtre n'est pas encore appliqué.
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            using var background = new SolidBrush(Theme.Background);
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
        if (Width > 4 && Height > 4)
        {
            Draw(e.Graphics);
        }
    }

    protected abstract void Draw(Graphics g);

    protected RectangleF BoundsInside
    {
        get { return new RectangleF(1, 1, Width - 3, Height - 3); }
    }

    protected static void CaptionText(Graphics g, string text, Rectangle rect,
        Font font, Color color, bool center = false)
    {
        if (rect.Width <= 0 || rect.Height <= 0)
        {
            return;
        }

        // Les textes longs se terminent par des points de suspension sans déborder sur le voisin.
        var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
        if (center)
        {
            flags |= TextFormatFlags.HorizontalCenter;
        }
        TextRenderer.DrawText(g, text, font, rect, color, flags);
    }
}
