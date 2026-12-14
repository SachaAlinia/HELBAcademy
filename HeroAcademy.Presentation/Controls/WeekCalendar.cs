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

    public void Display(List<TrainingView> sessions)
    {
        this.sessions = sessions;
        hovered = null;
        hint.SetToolTip(this, null);
        Invalidate();
    }

    protected override void Draw(Graphics g)
    {
        const int left = 56, top = 34, bottom = 14;
        float dayWidth = (Width - left - 2) / 5f;
        float slotHeight = (Height - top - bottom) / 20f;
        cards.Clear();
        if (dayWidth <= 0 || slotHeight <= 0) return;
        using Pen hourLine = new(Theme.Border);
        using Pen halfLine = new(Theme.Field);
        using Font sessionHeading = new(Font.FontFamily, 8.5f, FontStyle.Bold, GraphicsUnit.Point);
        using Font sessionBody = new(Font.FontFamily, 8f, FontStyle.Regular, GraphicsUnit.Point);
        for (int slot = 0; slot <= 20; slot++)
        {
            float y = top + slot * slotHeight;
            bool wholeHour = slot % 2 == 0;
            g.DrawLine(wholeHour ? hourLine : halfLine, left, y, Width-2, y);
            if (wholeHour) CaptionText(g, $"{8 + slot/2:00}:00", new(1,(int)y-10,left-2,20), Font, Theme.Muted);
        }
        for (int day = 0; day < 5; day++)
        {
            int x = (int)(left + day * dayWidth);
            CaptionText(g, DisplayNames.Of((WeekDay)day), new(x, 2, (int)dayWidth, top - 4), Theme.Section, Theme.Gold, true);
            g.DrawLine(hourLine, x, top, x, Height-bottom);
            DrawDay(g, (WeekDay)day, x, dayWidth, top, slotHeight, sessionHeading, sessionBody);
        }
        g.DrawLine(hourLine, Width - 2, top, Width - 2, Height - bottom);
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
            float start = (float)(session.StartTime.ToTimeSpan().TotalMinutes - 480) / 30;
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

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        TrainingView? hit = null;
        foreach (var card in cards)
            if (card.Bounds.Contains(e.Location)) { hit = card.Session; break; }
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
