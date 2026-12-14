// Presentation / Tile.cs
// Dessine une tuile du menu. Le survol et le focus modifient sa bordure, et le clavier peut
// déclencher son clic.

using System.ComponentModel;

namespace HeroAcademy.Presentation.Controls;

public sealed class Tile : PaintedControl
{
    private string symbol = "", title = "", description = "";
    private bool hover;
    private readonly System.Windows.Forms.Timer animation = new() { Interval = 16 };
    private int glow;
    private const int Frames = 8;
    [DefaultValue("")] public string Symbol { get => symbol; set { symbol = value; Invalidate(); } }
    [DefaultValue("")] public string Title { get => title; set { title = value; AccessibleName = title; Invalidate(); } }
    [DefaultValue("")] public string Description { get => description; set { description = value; AccessibleDescription = value; Invalidate(); } }

    public Tile()
    {
        animation.Tick += Animate;
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.PushButton;
        TabStop = true;
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; StartTransition(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; StartTransition(); }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); StartTransition(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); StartTransition(); }
    private int Target => hover || Focused ? Frames : 0;

    private void StartTransition()
    {
        if (Disposing || IsDisposed || DesignMode) return;
        if (SystemInformation.IsMenuAnimationEnabled) animation.Start();
        else
        {
            glow = Target;
            Invalidate();
        }
    }

    private void Animate(object? sender, EventArgs e)
    {
        glow += Math.Sign(Target - glow);
        if (glow == Target) animation.Stop();
        Invalidate();
    }

    private Color Tint(Color from, Color to)
    {
        return Color.FromArgb(from.R + (to.R - from.R) * glow / Frames,
            from.G + (to.G - from.G) * glow / Frames, from.B + (to.B - from.B) * glow / Frames);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) animation.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        // La barre d’espace et Entrée activent la même action qu’un clic sur la tuile.
        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            OnClick(EventArgs.Empty);
        }
    }
    protected override void Draw(Graphics g)
    {
        Painter.RoundedRectangle(g, BoundsInside, Tint(Theme.Field, Color.FromArgb(86, 66, 65)),
            Theme.Panel, Tint(Theme.Border, Theme.Gold));
        int third = Height / 3;
        CaptionText(g, symbol, new(4, 4 - glow / 2, Width-8, third), Theme.Symbol, Tint(Theme.Gold, Theme.LightGold), true);
        CaptionText(g, title, new(4, third, Width-8, third), Theme.Section, Theme.LightGold, true);
        TextRenderer.DrawText(g, description, Font, new Rectangle(9, third*2, Width-18, third-3), Theme.Text,
            TextFormatFlags.WordBreak | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
    }
}
