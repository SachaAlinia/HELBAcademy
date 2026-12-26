using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

public enum CalendarScope { Academy, Mentor, Venue, Discipline }

public static class Timetable
{
    public static readonly TimeOnly Opening = new TimeOnly(8, 0);
    public static readonly TimeOnly Closing = new TimeOnly(18, 0);
    public const int StepMinutes = 30;
    public const decimal OpeningHoursPerWeek = 50m; // 5 jours de 10 heures

    public static List<TimeOnly> Hours()
    {
        // La dernière valeur (18 h) est une fin possible pour la dernière séance.
        var hours = new List<TimeOnly>();
        for (TimeOnly hour = Opening; hour <= Closing; hour = hour.AddMinutes(StepMinutes))
        {
            hours.Add(hour);
        }
        return hours;
    }

    // R1. La fiche et le filtre des lieux libres utilisent les mêmes limites.
    internal static bool IsValidRange(TimeOnly start, TimeOnly end)
    {
        if (start < Opening || end > Closing || start >= end)
        {
            return false;
        }
        return IsSlot(start) && IsSlot(end);
    }

    internal static bool IsSlot(TimeOnly hour)
    {
        // Recréer l'heure à la minute près écarte aussi 10:00:01 et les fractions de seconde.
        return hour.Minute % StepMinutes == 0 && hour == new TimeOnly(hour.Hour, hour.Minute);
    }

    // R2 et R3. Chacun commence avant la fin de l'autre. Avec <, une séance
    // de 10 h à 12 h peut être suivie d'une autre qui commence à 12 h exactement.
    public static bool Overlap(TimeOnly start1, TimeOnly end1, TimeOnly start2, TimeOnly end2)
    {
        return start1 < end2 && start2 < end1;
    }

    // Des heures identiques sur deux jours différents peuvent coexister.
    public static bool Overlap(Training first, Training second)
    {
        return first.WeekDay == second.WeekDay &&
               Overlap(first.StartTime, first.EndTime, second.StartTime, second.EndTime);
    }

    // Le même numéro peut désigner un mentor, un lieu ou une discipline.
    // Le filtre indique quel identifiant de la séance il faut comparer.
    internal static bool Matches(Training session, CalendarScope scope, int? id)
    {
        switch (scope)
        {
            case CalendarScope.Mentor:
                return session.MentorId == id;
            case CalendarScope.Venue:
                return session.VenueId == id;
            case CalendarScope.Discipline:
                return session.DisciplineId == id;
            default:
                return true;
        }
    }

    internal static decimal PlannedHours(List<Training> sessions, CalendarScope scope, int id)
    {
        decimal hours = 0;
        foreach (Training session in sessions)
        {
            if (!session.IsCancelled && Matches(session, scope, id))
            {
                hours += session.DurationHours;
            }
        }
        return hours;
    }
}
