// Presentation / AchievementCard.cs
// Affiche le titre, la description et l’état obtenu ou verrouillé d’un haut fait.

using System.ComponentModel;

namespace HeroAcademy.Presentation.Controls;

public sealed class AchievementCard : PaintedControl
{
    private static readonly Font TitleFont = new(Theme.Body, FontStyle.Bold);
    private string title = "", description = "";
    private bool unlocked;
    [DefaultValue("")] public string Title { get => title; set { title = value; Invalidate(); } }
    [DefaultValue("")] public string Description { get => description; set { description = value; Invalidate(); } }
    [DefaultValue(false)] public bool Unlocked { get => unlocked; set { unlocked = value; Invalidate(); } }
    protected override void Draw(Graphics g)
    {
        // L’état du haut fait commande la couleur et le remplissage de l’étoile.
        Color ink = unlocked ? Theme.LightGold : Theme.Muted;
        Painter.RoundedRectangle(g, BoundsInside, unlocked ? Color.FromArgb(75,59,45) : Theme.Field, Theme.Panel, unlocked ? Theme.Gold : Theme.Border);
        int iconWidth = Theme.Symbol.Height + 4;
        CaptionText(g, unlocked ? "★" : "☆", new(4, 0, iconWidth, Height), Theme.Symbol, ink, true);
        int textLeft = iconWidth + 8;
        int textWidth = Width - textLeft - 8;
        int titleHeight = TitleFont.Height + 6;
        CaptionText(g, title, new(textLeft, 6, textWidth, titleHeight), TitleFont, ink);
        if (textWidth > 0 && Height > titleHeight + 12)
        {
            TextRenderer.DrawText(g, description, Font, new Rectangle(textLeft, titleHeight + 6, textWidth, Height - titleHeight - 12),
                Theme.Text, TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
