// Presentation / WeekCalendar.cs
// Dessine une semaine de séances. Les rectangles mémorisés pendant le dessin servent aussi à
// retrouver la carte sous la souris.

using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation.Controls;

public sealed class WeekCalendar : PaintedControl
{
    private readonly ToolTip hint = new();
    private readonly List<(Rectangle Bounds, TrainingView Session)> cards = new();
    private List<TrainingView> sessions = new();
    private TrainingView? hovered;
    private const int TimeGutter = 56;
    private const int HeaderHeight = 34;
    private const int FooterHeight = 14;
    private const int DayCount = 5;
    private static readonly int SlotCount = (int)(Timetable.Closing - Timetable.Opening).TotalMinutes / Timetable.StepMinutes;
    private float DayWidth => (Width - TimeGutter - 2) / (float)DayCount;
    private float SlotHeight => (Height - HeaderHeight - FooterHeight) / (float)SlotCount;

    private TrainingView? dragSession;
    private Point dragOrigin;
    private float grabOffset;
    private bool dragging;
    private (WeekDay Day, TimeOnly Start)? dropTarget;
    internal event Action<int, WeekDay, TimeOnly>? SessionMoved;


    public void Display(List<TrainingView> sessions)
    {
        ResetDrag();
        this.sessions = sessions;
        hovered = null;
        hint.SetToolTip(this, null);
        Invalidate();
    }

    protected override void Draw(Graphics g)
    {
        const int left = TimeGutter, top = HeaderHeight, bottom = FooterHeight;
        float dayWidth = DayWidth;
        float slotHeight = SlotHeight;
        cards.Clear();
        if (dayWidth <= 0 || slotHeight <= 0) return;
        using Pen hourLine = new(Theme.Border);
        using Pen halfLine = new(Theme.Field);
        using Font sessionHeading = new(Font.FontFamily, 8.5f, FontStyle.Bold, GraphicsUnit.Point);
        using Font sessionBody = new(Font.FontFamily, 8f, FontStyle.Regular, GraphicsUnit.Point);
        for (int slot = 0; slot <= SlotCount; slot++)
        {
            float y = top + slot * slotHeight;
            bool wholeHour = slot % 2 == 0;
            g.DrawLine(wholeHour ? hourLine : halfLine, left, y, Width-2, y);
            if (wholeHour) CaptionText(g, $"{8 + slot/2:00}:00", new(1,(int)y-10,left-2,20), Font, Theme.Muted);
        }
        for (int day = 0; day < DayCount; day++)
        {
            int x = (int)(left + day * dayWidth);
            CaptionText(g, DisplayNames.Of((WeekDay)day), new(x, 2, (int)dayWidth, top - 4), Theme.Section, Theme.Gold, true);
            g.DrawLine(hourLine, x, top, x, Height-bottom);
            DrawDay(g, (WeekDay)day, x, dayWidth, top, slotHeight, sessionHeading, sessionBody);
        }
        g.DrawLine(hourLine, Width - 2, top, Width - 2, Height - bottom);
        if (dragSession != null && dropTarget is { } target) DrawDropTarget(g, dragSession, target.Day, target.Start);
    }

    // Répartit les séances simultanées dans plusieurs colonnes à l’intérieur du même jour.
    private void DrawDay(Graphics g, WeekDay day, int left, float width, int top, float slotHeight,
        Font sessionHeading, Font sessionBody)
    {
        // The service orders sessions by start time. Each lane only needs its latest end.
        List<TimeOnly> laneEnds = new();
        List<(TrainingView Session, int Lane)> placements = new();
        foreach (TrainingView session in sessions)
        {
            if (session.WeekDay != day) continue;
            int lane = 0;
            while (lane < laneEnds.Count && laneEnds[lane] > session.StartTime) lane++;
            if (lane == laneEnds.Count) laneEnds.Add(session.EndTime);
            else laneEnds[lane] = session.EndTime;
            placements.Add((session,lane));
        }
        if (laneEnds.Count == 0) return;
        float laneWidth = width / laneEnds.Count;
        foreach (var placement in placements)
        {
            TrainingView session = placement.Session;
            float start = SlotOf(session.StartTime);
            Rectangle rect = new((int)(left + placement.Lane*laneWidth)+2, (int)(top+start*slotHeight)+1,
                Math.Max(1,(int)laneWidth-4), Math.Max(2,(int)(2*(float)session.DurationHours*slotHeight)-2));
            Color fill = session.IsCancelled ? Theme.Field : Theme.ClassColor(session.HeroClass);
            Painter.RoundedRectangle(g, rect, fill, ControlPaint.Dark(fill), session.IsCancelled ? Theme.Muted : fill, 5, session.IsCancelled);
            DrawSessionText(g, rect, session, sessionHeading, sessionBody);
            cards.Add((rect,session));
        }
    }

    // Ajoute les lignes de texte tant que la hauteur de la carte permet de les lire.
    private static void DrawSessionText(Graphics g, Rectangle bounds, TrainingView session, Font sessionHeading, Font sessionBody)
    {
        const int padding = 4;
        int lineHeight = Math.Max(sessionHeading.Height, sessionBody.Height);
        int textWidth = bounds.Width - 2 * padding;
        if (textWidth <= 0 || bounds.Height < lineHeight + padding) return;

        Color color = session.IsCancelled ? Theme.Muted : Color.White;
        var line = new Rectangle(bounds.X + padding, bounds.Y + padding, textWidth, lineHeight);
        CaptionText(g, session.DisciplineName, line, sessionHeading, color);
        if (line.Bottom + lineHeight > bounds.Bottom - padding) return;

        line.Offset(0, lineHeight);
        CaptionText(g, $"{session.StartTime:HH:mm}–{session.EndTime:HH:mm}", line, sessionBody, color);
        if (line.Bottom + lineHeight > bounds.Bottom - padding) return;

        line.Offset(0, lineHeight);
        CaptionText(g, $"{session.VenueName} · {session.MentorName}", line, sessionBody, color);
    }


    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left || SlotHeight <= 0) return;
        TrainingView? session = FindSession(e.Location);
        if (session == null || session.IsCancelled) return;
        dragSession = session;
        dragOrigin = e.Location;
        grabOffset = (e.Y - HeaderHeight) / SlotHeight - SlotOf(session.StartTime);
        Focus();
        Capture = true;
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button != MouseButtons.Left || dragSession == null) return;
        TrainingView session = dragSession;
        var target = dragging ? GetDropTarget(e.Location) : null;
        ResetDrag();
        if (target is { } destination && (session.WeekDay != destination.Day || session.StartTime != destination.Start))
            SessionMoved?.Invoke(session.Id, destination.Day, destination.Start);
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture) ResetDrag();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData != Keys.Escape || dragSession == null) return base.ProcessCmdKey(ref msg, keyData);
        ResetDrag();
        return true;
    }

    private void ResetDrag()
    {
        if (dragSession == null) return;
        dragSession = null;
        dragging = false;
        dropTarget = null;
        Capture = false;
        Cursor = Cursors.Default;
        Invalidate();
    }

    private TrainingView? FindSession(Point point)
    {
        foreach (var card in cards)
            if (card.Bounds.Contains(point)) return card.Session;
        return null;
    }

    private (WeekDay Day, TimeOnly Start)? GetDropTarget(Point point)
    {
        if (DayWidth <= 0 || SlotHeight <= 0 || point.X < TimeGutter || point.X >= Width - 2 ||
            point.Y < HeaderHeight || point.Y >= Height - FooterHeight)
            return null;

        var day = (WeekDay)(int)((point.X - TimeGutter) / DayWidth);
        float offset = (point.Y - HeaderHeight) / SlotHeight - grabOffset;
        int slot = Math.Clamp((int)MathF.Round(offset), 0, SlotCount - 1);
        return (day, Timetable.Opening.AddMinutes(slot * Timetable.StepMinutes));
    }

    private static float SlotOf(TimeOnly time) => (float)(time - Timetable.Opening).TotalMinutes / Timetable.StepMinutes;

    private void DrawDropTarget(Graphics g, TrainingView session, WeekDay day, TimeOnly start)
    {
        int x = (int)(TimeGutter + (int)day * DayWidth) + 2;
        int y = (int)(HeaderHeight + SlotOf(start) * SlotHeight) + 1;
        int durationHeight = (int)(session.DurationHours * 60m / Timetable.StepMinutes * (decimal)SlotHeight);
        int height = Math.Min(durationHeight, Height - FooterHeight - y);
        if (height <= 0) return;

        var preview = new Rectangle(x, y, Math.Max(1, (int)DayWidth - 4), height);
        using var fill = new SolidBrush(Color.FromArgb(85, Theme.Gold));
        using var border = new Pen(Theme.LightGold, 2);
        g.FillRectangle(fill, preview);
        g.DrawRectangle(border, preview);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (dragSession != null)
        {
            Size threshold = SystemInformation.DragSize;
            if (!dragging && Math.Abs(e.X - dragOrigin.X) < threshold.Width / 2 &&
                Math.Abs(e.Y - dragOrigin.Y) < threshold.Height / 2)
                return;
            dragging = true;
            hovered = null;
            hint.SetToolTip(this, null);
            dropTarget = GetDropTarget(e.Location);
            Cursor = dropTarget.HasValue ? Cursors.SizeAll : Cursors.No;
            Invalidate();
            return;
        }

        TrainingView? hit = FindSession(e.Location);
        Cursor = hit != null && !hit.IsCancelled ? Cursors.Hand : Cursors.Default;
        if (ReferenceEquals(hit, hovered)) return;
        hovered = hit;
        string? text = null;
        if (hit != null)
        {
            text = $"{hit.DisciplineName}\n{hit.WeekDay}  {hit.StartTime:HH:mm}–{hit.EndTime:HH:mm}\n{hit.MentorName} · {hit.VenueName}";
            if (hit.IsCancelled) text += "\nCancelled: " + hit.CancellationReason;
        }
        hint.SetToolTip(this, text);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) hint.Dispose();
        base.Dispose(disposing);
    }
}
