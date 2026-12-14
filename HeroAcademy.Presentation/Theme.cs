// Presentation / Theme.cs
// Définit les couleurs et les polices communes, puis applique la présentation aux contrôles de
// la fenêtre.

using HeroAcademy.Models;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation;

public static class Theme
{
    public static readonly Color Background = Color.FromArgb(24, 22, 33);
    public static readonly Color Panel = Color.FromArgb(38, 35, 52);
    public static readonly Color Field = Color.FromArgb(52, 48, 70);
    public static readonly Color Border = Color.FromArgb(82, 74, 108);
    public static readonly Color Text = Color.FromArgb(236, 229, 211);
    public static readonly Color Muted = Color.FromArgb(152, 145, 168);
    public static readonly Color Gold = Color.FromArgb(214, 176, 82);
    public static readonly Color LightGold = Color.FromArgb(246, 218, 150);
    internal static readonly Font Body = new("Segoe UI", 10);
    internal static readonly Font Heading = new("Palatino Linotype", 22, FontStyle.Bold);
    internal static readonly Font Section = new("Palatino Linotype", 13, FontStyle.Bold);
    internal static readonly Font Symbol = new("Segoe UI Symbol", 19);

    public static Color ClassColor(HeroClass heroClass) => heroClass switch
    {
        HeroClass.Warrior => Color.FromArgb(178, 58, 50),
        HeroClass.Mage => Color.FromArgb(112, 78, 190),
        HeroClass.Ranger => Color.FromArgb(46, 140, 88),
        _ => Color.FromArgb(44, 128, 186)
    };

    public static void Apply(Control control)
    {
        control.Font = Body;
        control.ForeColor = Text;
        control.BackColor = control.Parent?.BackColor ?? Background;
        // Le type du contrôle détermine les couleurs, la police ou la bordure à lui appliquer.
        switch (control)
        {
            case Button button:
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = Gold;
                button.BackColor = Panel;
                button.ForeColor = LightGold;
                button.MouseDown -= PlayClick;
                button.MouseDown += PlayClick;
                break;
            case Tile tile:
                tile.MouseDown -= PlayClick;
                tile.MouseDown += PlayClick;
                break;
            case ComboBox comboBox:
                comboBox.FlatStyle = FlatStyle.Flat;
                comboBox.BackColor = Field;
                break;
            case TextBoxBase or NumericUpDown:
                control.BackColor = Field;
                break;
            case GroupBox:
                control.BackColor = Panel;
                control.ForeColor = Gold;
                break;
            case Label when control.Name.StartsWith("lblTitre"):
                control.Font = Heading;
                control.ForeColor = Gold;
                break;
            case Label when control.Name.StartsWith("lblSection"):
                control.Font = Section;
                control.ForeColor = Gold;
                break;
            case Label when control.Name.StartsWith("lblSous"):
                control.ForeColor = Muted;
                break;
            case DataGridView grid:
                grid.EnableHeadersVisualStyles = false;
                grid.BackgroundColor = Panel;
                grid.GridColor = Border;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Field;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = LightGold;
                grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Field;
                grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = LightGold;
                grid.DefaultCellStyle.BackColor = Panel;
                grid.DefaultCellStyle.ForeColor = Text;
                grid.DefaultCellStyle.SelectionBackColor = Border;
                grid.DefaultCellStyle.SelectionForeColor = Color.White;
                grid.AlternatingRowsDefaultCellStyle.BackColor = Background;
                break;
        }
        foreach (Control child in control.Controls) Apply(child);
    }

    private static void PlayClick(object? sender, EventArgs e) => Sounds.Click();
}
