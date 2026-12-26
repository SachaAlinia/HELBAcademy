using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation.Controls;

// F5. Ce fichier dessine la semaine. WeekCalendar.Mouse.cs gère le survol et les déplacements.
public sealed partial class WeekCalendar : PaintedControl
{
    private const int TimeGutter = 56;
    private const int HeaderHeight = 34;
    private const int FooterHeight = 14;
    private const int DayCount = 5;
    private static readonly int SlotCount =
        (int)(Timetable.Closing - Timetable.Opening).TotalMinutes / Timetable.StepMinutes;

    private List<TrainingView> _sessions = new List<TrainingView>();
    private readonly List<Card> _cards = new List<Card>();

    // Une carte mémorise son rectangle pour qu'un simple test de position
    // retrouve la séance sous la souris, même quand deux séances commencent ensemble.
    private sealed class Card
    {
        public TrainingView Session { get; }
        public int Lane { get; }
        public Rectangle Bounds { get; set; }

        public Card(TrainingView session, int lane)
        {
            Session = session;
            Lane = lane;
        }
    }

    private float DayWidth
    {
        get { return (Width - TimeGutter - 2) / (float)DayCount; }
    }

    private float SlotHeight
    {
        get { return (Height - HeaderHeight - FooterHeight) / (float)SlotCount; }
    }

    public void Display(List<TrainingView> sessions)
    {
        ResetDrag();
        _sessions = sessions;
        _hovered = null;
        _hint.SetToolTip(this, null);
        Invalidate();
    }

    protected override void Draw(Graphics g)
    {
        _cards.Clear();
        if (DayWidth <= 0 || SlotHeight <= 0)
        {
            return;
        }

        DrawTimeLines(g);
        using var border = new Pen(Theme.Border);
        using var heading = new Font(Font.FontFamily, 8.5f, FontStyle.Bold, GraphicsUnit.Point);
        using var body = new Font(Font.FontFamily, 8f, FontStyle.Regular, GraphicsUnit.Point);

        for (int day = 0; day < DayCount; day++)
        {
            int left = (int)(TimeGutter + day * DayWidth);
            var title = new Rectangle(left, 2, (int)DayWidth, HeaderHeight - 4);
            CaptionText(g, DisplayNames.Of((WeekDay)day), title, Theme.Section, Theme.Gold, true);
            g.DrawLine(border, left, HeaderHeight, left, Height - FooterHeight);
            DrawDay(g, (WeekDay)day, left, heading, body);
        }
        g.DrawLine(border, Width - 2, HeaderHeight, Width - 2, Height - FooterHeight);

        // L'aperçu vient en dernier pour rester visible au-dessus des cartes.
        if (_dragSession != null && _dropTarget != null)
        {
            DrawDropTarget(g, _dragSession, _dropTarget);
        }
    }

    private void DrawTimeLines(Graphics g)
    {
        using var hourLine = new Pen(Theme.Border);
        using var halfLine = new Pen(Theme.Field);
        for (int slot = 0; slot <= SlotCount; slot++)
        {
            float y = HeaderHeight + slot * SlotHeight;
            TimeOnly time = Timetable.Opening.AddMinutes(slot * Timetable.StepMinutes);
            if (time.Minute == 0)
            {
                g.DrawLine(hourLine, TimeGutter, y, Width - 2, y);
                var label = new Rectangle(1, (int)y - 10, TimeGutter - 2, 20);
                CaptionText(g, time.ToString("HH':'mm"), label, Font, Theme.Muted);
            }
            else
            {
                g.DrawLine(halfLine, TimeGutter, y, Width - 2, y);
            }
        }
    }

    private void DrawDay(Graphics g, WeekDay day, int left, Font heading, Font body)
    {
        // Premier passage. Placer chaque séance dans le premier couloir disponible.
        var laneEnds = new List<TimeOnly>();
        var dayCards = new List<Card>();
        foreach (TrainingView session in _sessions)
        {
            if (session.WeekDay == day)
            {
                int lane = FindLane(session, laneEnds);
                dayCards.Add(new Card(session, lane));
            }
        }
        if (dayCards.Count == 0)
        {
            return;
        }

        // Second passage. On connaît maintenant le nombre de couloirs de ce jour.
        float laneWidth = DayWidth / laneEnds.Count;
        foreach (Card card in dayCards)
        {
            card.Bounds = CardBounds(card, left, laneWidth);
            DrawCard(g, card, heading, body);
            _cards.Add(card);
        }
    }

    private static int FindLane(TrainingView session, List<TimeOnly> laneEnds)
    {
        // Le service trie les séances par heure de début. Il suffit donc de
        // retenir la dernière heure de fin de chaque couloir.
        for (int lane = 0; lane < laneEnds.Count; lane++)
        {
            if (laneEnds[lane] <= session.StartTime)
            {
                laneEnds[lane] = session.EndTime;
                return lane;
            }
        }

        // Tous les couloirs sont occupés. On en ouvre un à droite.
        laneEnds.Add(session.EndTime);
        return laneEnds.Count - 1;
    }

    private static float SlotOf(TimeOnly time)
    {
        // À 10 h 30, il s'est écoulé 150 minutes depuis 8 h, soit 5 demi-heures.
        float minutes = (float)(time - Timetable.Opening).TotalMinutes;
        return minutes / Timetable.StepMinutes;
    }

    private Rectangle CardBounds(Card card, int left, float laneWidth)
    {
        // x dépend du jour et du couloir. y dépend du nombre de demi-heures depuis l'ouverture.
        int x = (int)(left + card.Lane * laneWidth);
        int y = (int)(HeaderHeight + SlotOf(card.Session.StartTime) * SlotHeight);
        float slots = (float)card.Session.DurationHours * 60 / Timetable.StepMinutes;
        int height = (int)(slots * SlotHeight);

        // Une petite marge sépare deux cartes voisines.
        return new Rectangle(x + 2, y + 1, Math.Max(1, (int)laneWidth - 4), Math.Max(2, height - 2));
    }

    private static void DrawCard(Graphics g, Card card, Font heading, Font body)
    {
        TrainingView session = card.Session;
        Rectangle bounds = card.Bounds;
        Color fill = session.IsCancelled ? Theme.Field : Theme.ClassColor(session.HeroClass);
        Color border = session.IsCancelled ? Theme.Muted : fill;
        Painter.RoundedRectangle(g, bounds, fill, ControlPaint.Dark(fill), border, 5, session.IsCancelled);

        // Une carte courte peut ne contenir que le titre. L'infobulle reste complète.
        const int padding = 4;
        int lineHeight = Math.Max(heading.Height, body.Height);
        int textWidth = bounds.Width - 2 * padding;
        if (textWidth <= 0 || bounds.Height < lineHeight + padding)
        {
            return;
        }

        Color color = session.IsCancelled ? Theme.Muted : Color.White;
        var line = new Rectangle(bounds.X + padding, bounds.Y + padding, textWidth, lineHeight);
        CaptionText(g, session.DisciplineName, line, heading, color);

        line.Offset(0, lineHeight);
        if (line.Bottom <= bounds.Bottom - padding)
        {
            CaptionText(g, $"{session.StartText}–{session.EndText}", line, body, color);
        }

        line.Offset(0, lineHeight);
        if (line.Bottom <= bounds.Bottom - padding)
        {
            CaptionText(g, $"{session.VenueName} · {session.MentorName}", line, body, color);
        }
    }
}
