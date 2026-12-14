// Presentation / Emblem.cs
// Dessine le médaillon qui associe la classe du héros à son niveau dans la fiche du mentor.

using System.ComponentModel;
using System.Drawing.Drawing2D;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation.Controls;

public sealed class Emblem : PaintedControl
{
    private HeroClass heroClass;
    private int level = 1;
    [DefaultValue(HeroClass.Warrior)] public HeroClass HeroClass { get => heroClass; set { heroClass = value; Invalidate(); } }
    [DefaultValue(1)] public int Level { get => level; set { level = value; Invalidate(); } }
    protected override void Draw(Graphics g)
    {
        int size = Math.Min(Width - 6, Height - 6);
        if (size < 4) return;
        Rectangle circle = new((Width-size)/2, (Height-size)/2, size, size);
        using LinearGradientBrush fill = new(circle, Theme.ClassColor(heroClass), Theme.Panel, 65);
        using Pen ring = new(Theme.Gold, 2);
        g.FillEllipse(fill, circle);
        g.DrawEllipse(ring, circle);
        // La classe choisit le symbole au centre du médaillon ; le niveau est dessiné en
        // dessous.
        string symbol = heroClass switch { HeroClass.Warrior => "⚔", HeroClass.Mage => "✦", HeroClass.Ranger => "➶", _ => "✚" };
        CaptionText(g, symbol, new(circle.X, circle.Y+2, size, size*2/3), Theme.Symbol, Color.White, true);
        CaptionText(g, $"Lv. {level}", new(circle.X, circle.Y+size/2, size, size/3), Font, Theme.LightGold, true);
    }
}
