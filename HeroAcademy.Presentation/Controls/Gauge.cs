// Presentation / Gauge.cs
// Représente un nombre d’heures par rapport à un maximum. Le mode fatigue colore la barre selon
// l’endurance utilisée.

using System.ComponentModel;

namespace HeroAcademy.Presentation.Controls;

public enum GaugeMode { Progression, Fatigue }

public sealed class Gauge : PaintedControl
{
    private string caption = "";
    private decimal value, maximum = 1;
    private GaugeMode mode;
    [DefaultValue("")] public string Caption { get => caption; set { caption = value; Invalidate(); } }
    [DefaultValue(typeof(decimal),"0")] public decimal Value { get => value; set { this.value = value; Invalidate(); } }
    [DefaultValue(typeof(decimal),"1")] public decimal Maximum { get => maximum; set { maximum = value; Invalidate(); } }
    [DefaultValue(GaugeMode.Progression)] public GaugeMode Mode { get => mode; set { mode = value; Invalidate(); } }
    protected override void Draw(Graphics g)
    {
        // Le rapport valeur / maximum détermine la longueur de la barre ; il est borné entre
        // zéro et un.
        decimal ratio = maximum > 0 ? Math.Clamp(value / maximum, 0, 1) : 0;
        string amounts = $"{value:0.##} / {maximum:0.##} h";
        int right = TextRenderer.MeasureText(amounts, Font).Width + 4;
        CaptionText(g, caption, new(0,0,Width-right,Height-13), Font, Theme.Text);
        CaptionText(g, amounts, new(Width-right,0,right,Height-13), Font, Theme.LightGold);
        RectangleF bar = new(2, Height-12, Width-5, 9);
        Painter.RoundedRectangle(g, bar, Theme.Panel, Theme.Field, Theme.Border, 4);
        bar.Width *= (float)ratio;
        Color color = mode == GaugeMode.Progression ? Theme.Gold :
            ratio < .6m ? Color.SeaGreen : ratio < .85m ? Color.DarkOrange : Color.IndianRed;
        Painter.RoundedRectangle(g, bar, color, color, color, 4);
    }
}
