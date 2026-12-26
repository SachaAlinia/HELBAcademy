using System.ComponentModel;
using System.Drawing.Drawing2D;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation.Controls;

// La fiche modifie ces deux propriétés quand la classe ou le niveau change.
public sealed class Emblem : PaintedControl
{
    private HeroClass _heroClass;
    private int _level = 1;

    [DefaultValue(HeroClass.Warrior)]
    public HeroClass HeroClass
    {
        get { return _heroClass; }
        set
        {
            _heroClass = value;
            Invalidate();
        }
    }

    [DefaultValue(1)]
    public int Level
    {
        get { return _level; }
        set
        {
            _level = value;
            Invalidate();
        }
    }

    protected override void Draw(Graphics g)
    {
        // Partir du plus petit côté pour garder un cercle même dans une zone rectangulaire.
        int size = Math.Min(Width - 6, Height - 6);
        if (size < 4)
        {
            return;
        }
        var circle = new Rectangle((Width - size) / 2, (Height - size) / 2, size, size);

        using var fill = new LinearGradientBrush(circle, Theme.ClassColor(HeroClass), Theme.Panel, 65);
        using var ring = new Pen(Theme.Gold, 2);
        g.FillEllipse(fill, circle);
        g.DrawEllipse(ring, circle);

        // Le symbole de la classe occupe le centre du médaillon, le niveau s'affiche dessous.
        var symbolArea = new Rectangle(circle.X, circle.Y + 2, size, size * 2 / 3);
        var levelArea = new Rectangle(circle.X, circle.Y + size / 2, size, size / 3);
        CaptionText(g, ClassSymbol(), symbolArea, Theme.Symbol, Color.White, true);
        CaptionText(g, $"Lv. {Level}", levelArea, Font, Theme.LightGold, true);
    }

    private string ClassSymbol()
    {
        switch (HeroClass)
        {
            case HeroClass.Warrior: return "⚔";
            case HeroClass.Mage: return "✦";
            case HeroClass.Ranger: return "➶";
            default: return "✚";
        }
    }
}
