using System.ComponentModel;

namespace HeroAcademy.Presentation.Controls;

// Le service décide si l'objectif est atteint. La carte ne fait que le représenter.
public sealed class AchievementCard : PaintedControl
{
    private static readonly Font TitleFont = new Font(Theme.Body, FontStyle.Bold);
    private string _title = "";
    private string _description = "";
    private bool _unlocked;

    [DefaultValue("")]
    public string Title
    {
        get { return _title; }
        set
        {
            _title = value;
            Invalidate();
        }
    }

    [DefaultValue("")]
    public string Description
    {
        get { return _description; }
        set
        {
            _description = value;
            Invalidate();
        }
    }

    [DefaultValue(false)]
    public bool Unlocked
    {
        get { return _unlocked; }
        set
        {
            _unlocked = value;
            Invalidate();
        }
    }

    protected override void Draw(Graphics g)
    {
        Color ink = Unlocked ? Theme.LightGold : Theme.Muted;
        Color fill = Unlocked ? Color.FromArgb(75, 59, 45) : Theme.Field;
        Color border = Unlocked ? Theme.Gold : Theme.Border;
        Painter.RoundedRectangle(g, BoundsInside, fill, Theme.Panel, border);

        // Réserver la colonne de gauche à l'étoile puis utiliser le reste pour les deux textes.
        int iconWidth = Theme.Symbol.Height + 4;
        var iconArea = new Rectangle(4, 0, iconWidth, Height);
        CaptionText(g, Unlocked ? "★" : "☆", iconArea, Theme.Symbol, ink, true);

        int textLeft = iconWidth + 8;
        int textWidth = Width - textLeft - 8;
        int titleHeight = TitleFont.Height + 6;
        var titleArea = new Rectangle(textLeft, 6, textWidth, titleHeight);
        CaptionText(g, Title, titleArea, TitleFont, ink);

        int remaining = Height - titleHeight - 12;
        if (textWidth > 0 && remaining > 0)
        {
            var descriptionArea = new Rectangle(textLeft, titleHeight + 6, textWidth, remaining);
            TextRenderer.DrawText(g, Description, Font, descriptionArea, Theme.Text,
                TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
