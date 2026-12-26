using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

// Même contrôle à la création, à la modification et à la réactivation.
// L'import et le déplacement sur le calendrier passent aussi par TrainingService.
internal static class TrainingRules
{
    internal static void Validate(DataStore store, Training session, int excludedId)
    {
        var errors = new List<string>();
        CheckTime(session, errors);

        Mentor? mentor = store.Mentors.GetById(session.MentorId);
        Discipline? discipline = store.Disciplines.GetById(session.DisciplineId);
        Venue? venue = store.Venues.GetById(session.VenueId);

        // Si un choix manque, on peut encore signaler les erreurs indépendantes.
        // Par exemple, un mentor absent n'empêche pas de vérifier la capacité du lieu.
        if (mentor == null)
        {
            errors.Add("R3: Select an existing mentor.");
        }
        if (discipline == null)
        {
            errors.Add("R7: Select an existing discipline.");
        }
        if (venue == null)
        {
            errors.Add("R2: Select an existing venue.");
        }
        if (mentor != null && discipline != null)
        {
            CheckClass(mentor, discipline, session.Id, errors);
        }

        List<Training> others = OtherPlannedSessions(store.Trainings.GetAll(), excludedId);
        CheckConflicts(session, others, mentor, venue, errors);
        if (venue != null && discipline != null)
        {
            CheckVenue(venue, discipline, errors);
        }
        CheckWeeklyHours(session, others, mentor, discipline, errors);

        BusinessRuleException.ThrowIfAny(errors);
    }

    private static void CheckTime(Training session, List<string> errors)
    {
        if (!Enum.IsDefined(session.WeekDay))
        {
            errors.Add("R1: Training must take place from Monday to Friday.");
        }
        if (!Timetable.IsValidRange(session.StartTime, session.EndTime))
        {
            errors.Add("R1: Training must start before it ends, between 08:00 and 18:00, on half-hour boundaries.");
        }
    }

    internal static List<Training> OtherPlannedSessions(List<Training> sessions, int excludedId)
    {
        var others = new List<Training>();
        foreach (Training session in sessions)
        {
            // R10. Une annulation libère le créneau et les heures de la semaine.
            // Lors d'une modification, on retire aussi l'ancienne version de la séance.
            // À la création, excludedId vaut 0 et aucun enregistrement n'a cet identifiant.
            if (!session.IsCancelled && session.Id != excludedId)
            {
                others.Add(session);
            }
        }
        return others;
    }

    private static void CheckConflicts(Training session, List<Training> others,
        Mentor? mentor, Venue? venue, List<string> errors)
    {
        foreach (Training other in others)
        {
            if (!Timetable.Overlap(session, other))
            {
                continue;
            }

            // R2 et R3 sont indépendantes. Les deux ressources peuvent être occupées.
            string slot = $"{session.WeekDay}, {other.StartTime:HH:mm}–{other.EndTime:HH:mm} (training #{other.Id}).";
            if (venue != null && other.VenueId == venue.Id)
            {
                errors.Add($"R2: {venue.Name} is already reserved on {slot}");
            }
            if (mentor != null && other.MentorId == mentor.Id)
            {
                errors.Add($"R3: {mentor.Name} already teaches on {slot}");
            }
        }
    }

    // La fiche, la recherche de lieux libres et les modifications des catalogues
    // réutilisent les mêmes deux conditions. Seul le message dépend de l'opération.
    internal static bool IsTooSmall(Venue venue, Discipline discipline)
    {
        return venue.Capacity < discipline.Apprentices; // R4
    }

    internal static bool HasWrongType(Venue venue, Discipline discipline)
    {
        return venue.Type != discipline.RequiredVenue; // R5
    }

    private static void CheckVenue(Venue venue, Discipline discipline, List<string> errors)
    {
        if (IsTooSmall(venue, discipline))
        {
            errors.Add($"R4: {venue.Name} ({venue.Capacity} seats) is too small " +
                       $"for {discipline.Apprentices} apprentices.");
        }
        if (HasWrongType(venue, discipline))
        {
            string required = DisplayNames.Of(discipline.RequiredVenue);
            errors.Add($"R5: {discipline.Name} requires a {required} venue; {venue.Name} is {venue.TypeText}.");
        }
    }

    private static void CheckWeeklyHours(Training session, List<Training> others,
        Mentor? mentor, Discipline? discipline, List<string> errors)
    {
        // Une durée négative est déjà refusée par R1. Elle ne doit pas réduire le total.
        decimal duration = Math.Max(0, session.DurationHours);

        // On regarde toute la semaine. Atteindre la limite exacte est permis.
        if (mentor != null)
        {
            decimal total = Timetable.PlannedHours(others, CalendarScope.Mentor, mentor.Id) + duration;
            if (total > mentor.MaxEndurance)
            {
                errors.Add($"R6: {mentor.Name} would be exhausted: {total:0.##} h of training " +
                           $"for an endurance of {mentor.MaxEndurance:0.##} h.");
            }
        }
        if (discipline != null)
        {
            decimal total = Timetable.PlannedHours(others, CalendarScope.Discipline, discipline.Id) + duration;
            if (total > discipline.HoursPerWeek)
            {
                errors.Add($"R7: {discipline.Name} would have {total:0.##} h planned " +
                           $"for a weekly limit of {discipline.HoursPerWeek:0.##} h.");
            }
        }
    }

    // R11 s'applique aussi si on modifie la classe dans une fiche du catalogue.
    internal static void CheckClass(Mentor mentor, Discipline discipline, int trainingId, List<string> errors)
    {
        if (mentor.HeroClass == discipline.HeroClass)
        {
            return;
        }

        string reference = trainingId > 0 ? $" (training #{trainingId})" : "";
        errors.Add($"R11: {mentor.Name} ({mentor.ClassText}) can only teach disciplines of the same class. " +
                   $"{discipline.Name} is {discipline.ClassText}{reference}.");
    }
}
