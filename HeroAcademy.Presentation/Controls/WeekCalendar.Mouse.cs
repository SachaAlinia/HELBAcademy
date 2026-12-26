using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation.Controls;

// Même contrôle que dans WeekCalendar.cs. Ici, on convertit la position de la souris en créneau.
public sealed partial class WeekCalendar
{
    private readonly ToolTip _hint = new ToolTip();
    private TrainingView? _hovered;
    private TrainingView? _dragSession;
    private Point _dragOrigin;
    private float _grabOffset;
    private bool _dragging;
    private DropTarget? _dropTarget;

    // Le contrôle propose une position. CalendarForm transmet la demande au service.
    internal event Action<int, WeekDay, TimeOnly>? SessionMoved;

    private sealed class DropTarget
    {
        public WeekDay Day { get; set; }
        public TimeOnly Start { get; set; }
    }

    private TrainingView? FindSession(Point point)
    {
        foreach (Card card in _cards)
        {
            if (card.Bounds.Contains(point))
            {
                return card.Session;
            }
        }
        return null;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_dragSession == null)
        {
            ShowDetails(FindSession(e.Location));
        }
        else
        {
            UpdateDrag(e.Location);
        }
    }

    private void ShowDetails(TrainingView? session)
    {
        Cursor = session != null && !session.IsCancelled ? Cursors.Hand : Cursors.Default;
        if (session == _hovered)
        {
            return;
        }

        _hovered = session;
        if (session == null)
        {
            _hint.SetToolTip(this, null);
            return;
        }

        string text = $"{session.DisciplineName}\n{session.WeekDay}  {session.StartText}–{session.EndText}\n" +
                      $"{session.MentorName} · {session.VenueName}";
        if (session.IsCancelled)
        {
            text += "\nCancelled: " + session.CancellationReason;
        }
        _hint.SetToolTip(this, text);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left || SlotHeight <= 0)
        {
            return;
        }

        TrainingView? session = FindSession(e.Location);
        if (session == null || session.IsCancelled)
        {
            return;
        }

        _dragSession = session;
        _dragOrigin = e.Location;

        // Si on saisit la carte au milieu, conserver cet écart pendant le déplacement.
        float mouseSlot = (e.Y - HeaderHeight) / SlotHeight;
        _grabOffset = mouseSlot - SlotOf(session.StartTime);
        Focus();
        Capture = true;
    }

    private void UpdateDrag(Point point)
    {
        // Windows fournit un seuil pour distinguer un clic d'un glissement volontaire.
        Size threshold = SystemInformation.DragSize;
        int distanceX = Math.Abs(point.X - _dragOrigin.X);
        int distanceY = Math.Abs(point.Y - _dragOrigin.Y);
        if (!_dragging && distanceX < threshold.Width / 2 && distanceY < threshold.Height / 2)
        {
            return;
        }

        _dragging = true;
        _hovered = null;
        _hint.SetToolTip(this, null);
        _dropTarget = GetDropTarget(point);
        Cursor = _dropTarget == null ? Cursors.No : Cursors.SizeAll;
        Invalidate();
    }

    private DropTarget? GetDropTarget(Point point)
    {
        bool insideDay = point.X >= TimeGutter && point.X < Width - 2;
        bool insideHours = point.Y >= HeaderHeight && point.Y < Height - FooterHeight;
        if (!insideDay || !insideHours || DayWidth <= 0 || SlotHeight <= 0)
        {
            return null;
        }

        // Calcul inverse de CardBounds. La colonne donne le jour, la ligne arrondie
        // donne la demi-heure la plus proche du haut de la carte.
        int day = (int)((point.X - TimeGutter) / DayWidth);
        float mouseSlot = (point.Y - HeaderHeight) / SlotHeight;
        int slot = (int)MathF.Round(mouseSlot - _grabOffset);
        slot = Math.Clamp(slot, 0, SlotCount - 1);

        return new DropTarget
        {
            Day = (WeekDay)day,
            Start = Timetable.Opening.AddMinutes(slot * Timetable.StepMinutes)
        };
    }

    private void DrawDropTarget(Graphics g, TrainingView session, DropTarget target)
    {
        int x = (int)(TimeGutter + (int)target.Day * DayWidth) + 2;
        int y = (int)(HeaderHeight + SlotOf(target.Start) * SlotHeight) + 1;
        decimal slots = session.DurationHours * 60 / Timetable.StepMinutes;
        int durationHeight = (int)(slots * (decimal)SlotHeight);

        // Seul le dessin est limité au bord de la grille. Le service vérifiera
        // l'heure de fin réelle lorsque le bouton de la souris sera relâché.
        int height = Math.Min(durationHeight, Height - FooterHeight - y);
        if (height <= 0)
        {
            return;
        }
        var preview = new Rectangle(x, y, Math.Max(1, (int)DayWidth - 4), height);
        using var fill = new SolidBrush(Color.FromArgb(85, Theme.Gold));
        using var border = new Pen(Theme.LightGold, 2);
        g.FillRectangle(fill, preview);
        g.DrawRectangle(border, preview);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left || _dragSession == null)
        {
            return;
        }

        TrainingView session = _dragSession;
        DropTarget? target = _dragging ? GetDropTarget(e.Location) : null;
        ResetDrag();
        if (target == null)
        {
            return;
        }
        if (session.WeekDay != target.Day || session.StartTime != target.Start)
        {
            SessionMoved?.Invoke(session.Id, target.Day, target.Start);
        }
    }

    // Échap et la perte de capture annulent l'aperçu sans toucher au planning.
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape && _dragSession != null)
        {
            ResetDrag();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture)
        {
            ResetDrag();
        }
    }

    private void ResetDrag()
    {
        if (_dragSession == null)
        {
            return;
        }
        _dragSession = null;
        _dragging = false;
        _dropTarget = null;
        Capture = false;
        Cursor = Cursors.Default;
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _hint.Dispose();
        }
        base.Dispose(disposing);
    }
}
