using HeroAcademy.Models;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation;

// Toutes les fenêtres partagent la palette et les polices de l'énoncé.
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

    public static Color ClassColor(HeroClass heroClass)
    {
        switch (heroClass)
        {
            case HeroClass.Warrior: return Color.FromArgb(178, 58, 50);
            case HeroClass.Mage: return Color.FromArgb(112, 78, 190);
            case HeroClass.Ranger: return Color.FromArgb(46, 140, 88);
            default: return Color.FromArgb(44, 128, 186); // Clerc
        }
    }

    public static void Apply(Control control)
    {
        control.Font = Body;
        control.ForeColor = Text;
        control.BackColor = control.Parent?.BackColor ?? Background;

        if (control is Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Gold;
            button.BackColor = Panel;
            button.ForeColor = LightGold;
        }
        else if (control is ComboBox comboBox)
        {
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = Field;
        }
        else if (control is TextBoxBase || control is NumericUpDown)
        {
            control.BackColor = Field;
        }
        else if (control is GroupBox)
        {
            control.BackColor = Panel;
            control.ForeColor = Gold;
        }
        else if (control is Label label)
        {
            StyleLabel(label);
        }
        else if (control is DataGridView grid)
        {
            StyleGrid(grid);
        }

        if (control is Button || control is Tile)
        {
            // Si le thème est appliqué deux fois, le clic doit rester audible une seule fois.
            control.MouseDown -= PlayClick;
            control.MouseDown += PlayClick;
        }

        // Récursion. Chaque conteneur applique à son tour le thème à ses enfants.
        foreach (Control child in control.Controls)
        {
            Apply(child);
        }
    }

    private static void StyleLabel(Label label)
    {
        // Les préfixes des noms viennent du concepteur WinForms (section 10 de l'énoncé).
        if (label.Name.StartsWith("lblTitre"))
        {
            label.Font = Heading;
            label.ForeColor = Gold;
        }
        else if (label.Name.StartsWith("lblSection"))
        {
            label.Font = Section;
            label.ForeColor = Gold;
        }
        else if (label.Name.StartsWith("lblSous"))
        {
            label.ForeColor = Muted;
        }
    }

    private static void StyleGrid(DataGridView grid)
    {
        // Désactiver le style Windows permet de choisir la couleur des en-têtes.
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
    }

    internal static void StyleCatalogGrid(DataGridView grid)
    {
        grid.BackgroundColor = Background;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(95, 73, 36);
        grid.DefaultCellStyle.SelectionForeColor = LightGold;
    }

    private static void PlayClick(object? sender, EventArgs e)
    {
        Sounds.Click();
    }
}
