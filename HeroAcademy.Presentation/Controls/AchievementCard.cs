using System.ComponentModel;

namespace HeroAcademy.Presentation.Controls;

public sealed class AchievementCard : PaintedControl
{
    private string title = "", description = "";
    private bool unlocked;
    [DefaultValue("")] public string Title { get => title; set { title = value; Invalidate(); } }
    [DefaultValue("")] public string Description { get => description; set { description = value; Invalidate(); } }
    [DefaultValue(false)] public bool Unlocked { get => unlocked; set { unlocked = value; Invalidate(); } }
    protected override void Draw(Graphics g)
    {
        Color ink = unlocked ? Theme.LightGold : Theme.Muted;
        Painter.RoundedRectangle(g, BoundsInside, unlocked ? Color.FromArgb(75,59,45) : Theme.Field, Theme.Panel, unlocked ? Theme.Gold : Theme.Border);
        CaptionText(g, unlocked ? "★" : "☆", new(7,0,44,Height), Theme.Symbol, ink, true);
        CaptionText(g, title, new(55,3,Width-61,Height/2), Theme.Section, ink);
        CaptionText(g, description, new(55,Height/2,Width-61,Height/2-3), Font, Theme.Text);
    }
}
