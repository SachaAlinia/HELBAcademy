using System.ComponentModel;

namespace HeroAcademy.Presentation.Controls;

// Une tuile réagit au survol et au clavier comme un bouton du menu.
public sealed class Tile : PaintedControl
{
    private string _symbol = "";
    private string _title = "";
    private string _description = "";
    private bool _hover;
    private readonly System.Windows.Forms.Timer _animation = new System.Windows.Forms.Timer();
    private const int Frames = 8;
    private int _glow;

    [DefaultValue("")]
    public string Symbol
    {
        get { return _symbol; }
        set
        {
            _symbol = value;
            Invalidate();
        }
    }

    [DefaultValue("")]
    public string Title
    {
        get { return _title; }
        set
        {
            _title = value;
            AccessibleName = value;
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
            AccessibleDescription = value;
            Invalidate();
        }
    }

    public Tile()
    {
        _animation.Interval = 16;
        _animation.Tick += Animate;
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.PushButton;
        TabStop = true;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hover = true;
        StartTransition();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = false;
        StartTransition();
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        StartTransition();
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        StartTransition();
    }

    // La barre d’espace et Entrée activent la même action qu’un clic sur la tuile.
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            OnClick(EventArgs.Empty);
        }
    }

    private int Target
    {
        get { return _hover || Focused ? Frames : 0; }
    }

    private void StartTransition()
    {
        if (Disposing || IsDisposed || DesignMode)
        {
            return;
        }

        // Respecter la préférence Windows. Sans animation on passe directement à l'état final.
        if (SystemInformation.IsMenuAnimationEnabled)
        {
            _animation.Start();
        }
        else
        {
            _glow = Target;
            Invalidate();
        }
    }

    private void Animate(object? sender, EventArgs e)
    {
        // Un pas par déclenchement du minuteur. Si la souris repart, le sens s'inverse.
        if (_glow < Target)
        {
            _glow++;
        }
        else if (_glow > Target)
        {
            _glow--;
        }
        if (_glow == Target)
        {
            _animation.Stop();
        }
        Invalidate();
    }

    private Color Tint(Color from, Color to)
    {
        // Chaque composante parcourt la même fraction du chemin entre les deux couleurs.
        int red = from.R + (to.R - from.R) * _glow / Frames;
        int green = from.G + (to.G - from.G) * _glow / Frames;
        int blue = from.B + (to.B - from.B) * _glow / Frames;
        return Color.FromArgb(red, green, blue);
    }

    protected override void Draw(Graphics g)
    {
        Color top = Tint(Theme.Field, Color.FromArgb(86, 66, 65));
        Color border = Tint(Theme.Border, Theme.Gold);
        Painter.RoundedRectangle(g, BoundsInside, top, Theme.Panel, border);

        int third = Height / 3;
        var symbolArea = new Rectangle(4, 4 - _glow / 2, Width - 8, third);
        var titleArea = new Rectangle(4, third, Width - 8, third);
        var descriptionArea = new Rectangle(9, third * 2, Width - 18, third - 3);

        CaptionText(g, Symbol, symbolArea, Theme.Symbol, Tint(Theme.Gold, Theme.LightGold), true);
        CaptionText(g, Title, titleArea, Theme.Section, Theme.LightGold, true);
        TextRenderer.DrawText(g, Description, Font, descriptionArea, Theme.Text,
            TextFormatFlags.WordBreak | TextFormatFlags.HorizontalCenter |
            TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _animation.Dispose();
        }
        base.Dispose(disposing);
    }
}
