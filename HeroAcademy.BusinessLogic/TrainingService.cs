// BusinessLogic / TrainingService.cs
// Pilote le cycle de vie des séances et prépare les vues lisibles utilisées dans la grille et le
// calendrier.

using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

public enum CalendarScope { Academy, Mentor, Venue, Discipline }

// Les séances visibles et leurs compteurs sont transmis ensemble au calendrier.
public sealed class CalendarSnapshot
{
    public List<TrainingView> Sessions { get; }
    public int PlannedCount { get; }
    public int CancelledCount { get; }
    public decimal PlannedHours { get; }

    internal CalendarSnapshot(List<TrainingView> sessions)
    {
        Sessions = sessions;
        int plannedCount = 0;
        decimal plannedHours = 0;
        foreach (TrainingView session in sessions)
        {
            if (session.IsCancelled) continue;
            plannedCount++;
            plannedHours += session.DurationHours;
        }
        PlannedCount = plannedCount;
        CancelledCount = sessions.Count - plannedCount;
        PlannedHours = plannedHours;
    }
}

// La grille et le calendrier utilisent les noms lisibles, tout en conservant les identifiants
// pour les actions.
public sealed class TrainingView : Entity
{
    public int DisciplineId { get; set; }
    public int MentorId { get; set; }
    public int VenueId { get; set; }
    public string DisciplineName { get; set; } = "";
    public string MentorName { get; set; } = "";
    public string VenueName { get; set; } = "";
    public HeroClass HeroClass { get; set; }
    public WeekDay WeekDay { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public TrainingStatus Status { get; set; }
    public string CancellationReason { get; set; } = "";
    // La durée est calculée à partir des heures de début et de fin. Elle alimente notamment les
    // totaux hebdomadaires.
    public decimal DurationHours { get { return (EndTime.Ticks - StartTime.Ticks) / (decimal)TimeSpan.TicksPerHour; } }
    public bool IsCancelled { get { return Status == TrainingStatus.Cancelled; } }
    public string DayText { get { return DisplayNames.Of(WeekDay); } }
    public string StatusText { get { return DisplayNames.Of(Status); } }
    public string StartText { get { return StartTime.ToString("HH:mm"); } }
    public string EndText { get { return EndTime.ToString("HH:mm"); } }
}

public sealed class TrainingService
{
    private readonly DataStore _store;
    public TrainingService(DataStore store) { _store = store; }
    public List<Training> GetAll() { return _store.Trainings.GetAll(); }
    public Training? GetById(int id) { return _store.Trainings.GetById(id); }
    public void Add(Training training) { Schedule(training); }

    // Traite une nouvelle séance : elle doit être planifiée et validée avant l’ajout au dépôt.
    public void Schedule(Training training)
    {
        ArgumentNullException.ThrowIfNull(training);
        if (training.Status != TrainingStatus.Planned) throw new BusinessRuleException("R10: A new training session must be planned before it can be cancelled.");
        // Une nouvelle séance doit être comparée à toutes les séances existantes.
        Validate(training, 0);
        training.CancellationReason = "";
        _store.Trainings.Add(training);
    }
    public void Update(Training training)
    {
        ArgumentNullException.ThrowIfNull(training);
        Training original = Require(training.Id);
        if (original.IsCancelled) throw new BusinessRuleException("R10: A cancelled training session is locked. Reactivate it before editing.");
        if (training.Status != TrainingStatus.Planned) throw new BusinessRuleException("R10: Use Cancel with a reason to cancel a training session.");
        // Exclure sa propre ligne évite un faux conflit et un double comptage des heures.
        Validate(training, training.Id);
        training.CancellationReason = "";
        _store.Trainings.Update(training);
    }
    // Libère le créneau en conservant la séance et le motif de son annulation.
    public void Cancel(int id, string reason)
    {
        Training training = Require(id);
        var errors = new List<string>();
        if (training.IsCancelled) errors.Add("R10: This training session is already cancelled.");
        if (string.IsNullOrWhiteSpace(reason)) errors.Add("R10: A cancellation reason is required.");
        // Tous les contrôles précédents peuvent contribuer au même message de refus.
        CatalogRules.Throw(errors);
        training.Status = TrainingStatus.Cancelled;
        training.CancellationReason = reason.Trim();
        _store.Trainings.Update(training);
    }
    // Revérifie les contraintes actuelles avant de rendre le créneau à la séance annulée.
    public void Reactivate(int id)
    {
        Training training = Require(id);
        if (!training.IsCancelled) throw new BusinessRuleException("R10: Only a cancelled training session can be reactivated.");
        Validate(training, id);
        training.Status = TrainingStatus.Planned;
        training.CancellationReason = "";
        _store.Trainings.Update(training);
    }
    public void Delete(int id)
    {
        Training training = Require(id);
        if (!training.IsCancelled) throw new BusinessRuleException("R10: Cancel a training session before deleting it.");
        _store.Trainings.Delete(id);
    }
    // Prépare les séances de la grille selon le mentor choisi et la visibilité des annulations.
    public List<TrainingView> GetViews(int? mentorId = null, bool showCancelled = false)
    {
        return GetCalendar(mentorId.HasValue ? CalendarScope.Mentor : CalendarScope.Academy, mentorId, showCancelled);
    }
    // Compte séparément les séances planifiées et annulées visibles et totalise les heures
    // planifiées.
    public CalendarSnapshot GetCalendarSnapshot(CalendarScope scope, int? entityId = null, bool showCancelled = false)
    {
        if (scope != CalendarScope.Academy && !entityId.HasValue)
            return new CalendarSnapshot(new List<TrainingView>());
        return new CalendarSnapshot(GetCalendar(scope, entityId, showCancelled));
    }
    public List<TrainingView> GetCalendar(CalendarScope scope, int? entityId = null, bool showCancelled = false)
    {
        var views = new List<TrainingView>();
        List<Mentor> mentors = _store.Mentors.GetAll();
        List<Discipline> disciplines = _store.Disciplines.GetAll();
        List<Venue> venues = _store.Venues.GetAll();
        foreach (Training training in GetAll())
        {
            if (training.IsCancelled && !showCancelled) continue;
            if (scope == CalendarScope.Mentor && (!entityId.HasValue || training.MentorId != entityId)) continue;
            if (scope == CalendarScope.Venue && (!entityId.HasValue || training.VenueId != entityId)) continue;
            if (scope == CalendarScope.Discipline && (!entityId.HasValue || training.DisciplineId != entityId)) continue;
            var view = new TrainingView
            {
                Id = training.Id, DisciplineId = training.DisciplineId, MentorId = training.MentorId, VenueId = training.VenueId,
                WeekDay = training.WeekDay, StartTime = training.StartTime, EndTime = training.EndTime,
                Status = training.Status, CancellationReason = training.CancellationReason,
                MentorName = $"[Missing mentor #{training.MentorId}]", DisciplineName = $"[Missing discipline #{training.DisciplineId}]", VenueName = $"[Missing venue #{training.VenueId}]"
            };
            foreach (Mentor mentor in mentors) if (mentor.Id == training.MentorId) view.MentorName = mentor.Name;
            foreach (Discipline discipline in disciplines) if (discipline.Id == training.DisciplineId) { view.DisciplineName = discipline.Name; view.HeroClass = discipline.HeroClass; }
            foreach (Venue venue in venues) if (venue.Id == training.VenueId) view.VenueName = venue.Name;
            // Insertion sort keeps the course implementation free of LINQ and lambdas.
            int index = 0;
            while (index < views.Count && ComesBefore(views[index], view)) index++;
            views.Insert(index, view);
        }
        return views;
    }
    private static bool ComesBefore(TrainingView first, TrainingView second)
    {
        if (first.WeekDay != second.WeekDay) return first.WeekDay < second.WeekDay;
        if (first.StartTime != second.StartTime) return first.StartTime < second.StartTime;
        if (first.EndTime != second.EndTime) return first.EndTime < second.EndTime;
        return first.Id < second.Id;
    }
    private Training Require(int id)
    {
        return GetById(id) ?? throw new InvalidOperationException($"Training #{id} no longer exists.");
    }
    private void Validate(Training training, int excludedId)
    {
        var errors = new List<string>();
        if (!Enum.IsDefined(training.WeekDay)) errors.Add("R1: Training must take place from Monday to Friday.");
        if (training.StartTime < Timetable.Opening || training.EndTime > Timetable.Closing || training.StartTime >= training.EndTime || !Timetable.IsSlot(training.StartTime) || !Timetable.IsSlot(training.EndTime))
            errors.Add("R1: Training must start before it ends, between 08:00 and 18:00, on half-hour boundaries.");
        Mentor? mentor = _store.Mentors.GetById(training.MentorId);
        Discipline? discipline = _store.Disciplines.GetById(training.DisciplineId);
        Venue? venue = _store.Venues.GetById(training.VenueId);
        if (mentor == null) errors.Add("R3: Select an existing mentor.");
        if (discipline == null) errors.Add("R7: Select an existing discipline.");
        if (venue == null) errors.Add("R2: Select an existing venue.");
        if (mentor != null && discipline != null) CatalogRules.CheckTrainingClass(mentor, discipline, training.Id, errors);
        decimal mentorHours = 0;
        decimal disciplineHours = 0;
        foreach (Training other in GetAll())
        {
            // Une séance annulée ne réserve plus ni le lieu, ni le mentor, ni les heures.
            if (other.Id == excludedId || other.IsCancelled) continue;
            // Un chevauchement devient un conflit si les deux séances utilisent le même mentor
            // ou le même lieu.
            if (Timetable.Overlap(training, other))
            {
                if (venue != null && other.VenueId == training.VenueId) errors.Add($"R2: {venue.Name} is already reserved on {training.WeekDay}, {other.StartTime:HH:mm}–{other.EndTime:HH:mm} (training #{other.Id}).");
                if (mentor != null && other.MentorId == training.MentorId) errors.Add($"R3: {mentor.Name} already teaches on {training.WeekDay}, {other.StartTime:HH:mm}–{other.EndTime:HH:mm} (training #{other.Id}).");
            }
            if (other.MentorId == training.MentorId) mentorHours += other.DurationHours;
            if (other.DisciplineId == training.DisciplineId) disciplineHours += other.DurationHours;
        }
        // Le lieu doit accueillir tout le groupe et correspondre au type exigé par la
        // discipline.
        if (venue != null && discipline != null)
        {
            if (venue.Capacity < discipline.Apprentices) errors.Add($"R4: {venue.Name} ({venue.Capacity} seats) is too small for {discipline.Apprentices} apprentices.");
            if (venue.Type != discipline.RequiredVenue) errors.Add($"R5: {discipline.Name} requires a {DisplayNames.Of(discipline.RequiredVenue)} venue; {venue.Name} is {DisplayNames.Of(venue.Type)}.");
        }
        // An invalid negative interval never subtracts hours from the weekly totals.
        decimal duration = Math.Max(0, training.DurationHours);
        if (mentor != null && mentorHours + duration > mentor.MaxEndurance) errors.Add($"R6: {mentor.Name} would be exhausted: {mentorHours + duration:0.##} h of training for an endurance of {mentor.MaxEndurance:0.##} h.");
        if (discipline != null && disciplineHours + duration > discipline.HoursPerWeek) errors.Add($"R7: {discipline.Name} would have {disciplineHours + duration:0.##} h planned for a weekly limit of {discipline.HoursPerWeek:0.##} h.");
        // Tous les contrôles précédents peuvent contribuer au même message de refus.
        CatalogRules.Throw(errors);
    }
}
