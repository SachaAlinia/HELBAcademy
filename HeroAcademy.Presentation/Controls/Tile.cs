// Presentation / Tile.cs
// Dessine une tuile du menu. Le survol et le focus modifient sa bordure, et le clavier peut
// déclencher son clic.

using System.ComponentModel;

namespace HeroAcademy.Presentation.Controls;

public sealed class Tile : PaintedControl
{
    private string symbol = "", title = "", description = "";
    private bool hover;
    [DefaultValue("")] public string Symbol { get => symbol; set { symbol = value; Invalidate(); } }
    [DefaultValue("")] public string Title { get => title; set { title = value; AccessibleName = title; Invalidate(); } }
    [DefaultValue("")] public string Description { get => description; set { description = value; AccessibleDescription = value; Invalidate(); } }

    public Tile()
    {
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.PushButton;
        TabStop = true;
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; Invalidate(); }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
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
        Painter.RoundedRectangle(g, BoundsInside, Theme.Field, Theme.Panel, hover || Focused ? Theme.Gold : Theme.Border);
        int third = Height / 3;
        CaptionText(g, symbol, new(4, 4, Width-8, third), Theme.Symbol, Theme.Gold, true);
        CaptionText(g, title, new(4, third, Width-8, third), Theme.Section, Theme.LightGold, true);
        TextRenderer.DrawText(g, description, Font, new Rectangle(9, third*2, Width-18, third-3), Theme.Text,
            TextFormatFlags.WordBreak | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
    }
}
