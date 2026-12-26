using System.ComponentModel;

namespace HeroAcademy.Presentation.Controls;

public enum GaugeMode { Progression, Fatigue }

public sealed class Gauge : PaintedControl
{
    private string _caption = "";
    private decimal _value;
    private decimal _maximum = 1;
    private GaugeMode _mode;

    [DefaultValue("")]
    public string Caption
    {
        get { return _caption; }
        set
        {
            _caption = value;
            Invalidate();
        }
    }

    [DefaultValue(typeof(decimal), "0")]
    public decimal Value
    {
        get { return _value; }
        set
        {
            _value = value;
            Invalidate();
        }
    }

    [DefaultValue(typeof(decimal), "1")]
    public decimal Maximum
    {
        get { return _maximum; }
        set
        {
            _maximum = value;
            Invalidate();
        }
    }

    [DefaultValue(GaugeMode.Progression)]
    public GaugeMode Mode
    {
        get { return _mode; }
        set
        {
            _mode = value;
            Invalidate();
        }
    }

    protected override void Draw(Graphics g)
    {
        // Le texte garde les vraies heures, même si on saisit une limite trop petite.
        // Seule la longueur de la barre est bornée entre 0 et 100 %.
        decimal ratio = 0;
        if (Maximum > 0)
        {
            ratio = Math.Clamp(Value / Maximum, 0, 1);
        }

        string amounts = $"{Value:0.##} / {Maximum:0.##} h";
        int amountWidth = TextRenderer.MeasureText(amounts, Font).Width + 4;
        int labelWidth = Width - amountWidth;
        var labelArea = new Rectangle(0, 0, labelWidth, Height - 13);
        var amountArea = new Rectangle(labelWidth, 0, amountWidth, Height - 13);
        CaptionText(g, Caption, labelArea, Font, Theme.Text);
        CaptionText(g, amounts, amountArea, Font, Theme.LightGold);

        // Dessiner d'abord le fond entier, puis la partie remplie par-dessus.
        var bar = new RectangleF(2, Height - 12, Width - 5, 9);
        Painter.RoundedRectangle(g, bar, Theme.Panel, Theme.Field, Theme.Border, 4);
        bar.Width *= (float)ratio;
        Color color = BarColor(ratio);
        Painter.RoundedRectangle(g, bar, color, color, color, 4);
    }

    private Color BarColor(decimal ratio)
    {
        if (Mode == GaugeMode.Progression)
        {
            return Theme.Gold;
        }

        // La fatigue passe à l'orange à 60 % et au rouge à 85 %.
        if (ratio < 0.60m)
        {
            return Color.SeaGreen;
        }
        if (ratio < 0.85m)
        {
            return Color.DarkOrange;
        }
        return Color.IndianRed;
    }
}
