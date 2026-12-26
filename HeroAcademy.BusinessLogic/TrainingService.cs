using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

// F4. Ce service décide quelles opérations sont possibles selon l'état de la séance (R10).
public sealed class TrainingService
{
    private readonly DataStore _store;

    public TrainingService(DataStore store)
    {
        _store = store;
    }

    public List<Training> GetAll()
    {
        return _store.Trainings.GetAll();
    }

    public Training? GetById(int id)
    {
        return _store.Trainings.GetById(id);
    }

    private Training Require(int id)
    {
        Training? training = GetById(id);
        if (training == null)
        {
            throw new InvalidOperationException($"Training #{id} no longer exists.");
        }
        return training;
    }

    public void Add(Training training)
    {
        Schedule(training);
    }

    public void Schedule(Training training)
    {
        ArgumentNullException.ThrowIfNull(training);
        if (training.Status != TrainingStatus.Planned)
        {
            throw new BusinessRuleException("R10: A new training session must be planned before it can be cancelled.");
        }

        // L'enregistrement ne commence que si toutes les vérifications passent.
        TrainingRules.Validate(_store, training, excludedId: 0);
        training.CancellationReason = "";
        _store.Trainings.Add(training);
    }

    public void Update(Training training)
    {
        ArgumentNullException.ThrowIfNull(training);
        Training original = Require(training.Id);
        if (original.IsCancelled)
        {
            throw new BusinessRuleException(
                "R10: A cancelled training session is locked. Reactivate it before editing.");
        }
        if (training.Status != TrainingStatus.Planned)
        {
            throw new BusinessRuleException("R10: Use Cancel with a reason to cancel a training session.");
        }

        // L'ancienne version est encore dans le fichier. On l'exclut des comparaisons.
        TrainingRules.Validate(_store, training, excludedId: training.Id);
        training.CancellationReason = "";
        _store.Trainings.Update(training);
    }

    // Le glisser-déposer ne change que le jour et l'heure de départ.
    // On garde la durée d'origine puis on suit la même validation qu'avec le bouton Save.
    public void Move(int id, WeekDay day, TimeOnly start)
    {
        Training session = Require(id);
        TimeSpan duration = session.EndTime - session.StartTime;
        session.WeekDay = day;
        session.StartTime = start;
        session.EndTime = start.Add(duration);
        Update(session);
    }

    // Libère le créneau en conservant la séance et le motif de son annulation.
    public void Cancel(int id, string reason)
    {
        Training training = Require(id);
        var errors = new List<string>();
        if (training.IsCancelled)
        {
            errors.Add("R10: This training session is already cancelled.");
        }
        if (string.IsNullOrWhiteSpace(reason))
        {
            errors.Add("R10: A cancellation reason is required.");
        }
        BusinessRuleException.ThrowIfAny(errors);

        training.Status = TrainingStatus.Cancelled;
        training.CancellationReason = reason.Trim();
        _store.Trainings.Update(training);
    }

    public void Reactivate(int id)
    {
        Training training = Require(id);
        if (!training.IsCancelled)
        {
            throw new BusinessRuleException("R10: Only a cancelled training session can be reactivated.");
        }

        // Quelqu'un a pu réserver le même lieu depuis l'annulation.
        // On vérifie à nouveau le planning avant d'effacer le motif.
        TrainingRules.Validate(_store, training, excludedId: id);
        training.Status = TrainingStatus.Planned;
        training.CancellationReason = "";
        _store.Trainings.Update(training);
    }

    public void Delete(int id)
    {
        Training training = Require(id);
        if (!training.IsCancelled)
        {
            throw new BusinessRuleException("R10: Cancel a training session before deleting it.");
        }
        _store.Trainings.Delete(id);
    }

    // La grille F4 propose seulement un filtre par mentor. Le calendrier F5 offre plus de choix.
    public List<TrainingView> GetViews(int? mentorId = null, bool showCancelled = false)
    {
        CalendarScope scope = mentorId.HasValue ? CalendarScope.Mentor : CalendarScope.Academy;
        return GetCalendar(scope, mentorId, showCancelled);
    }

    public CalendarSnapshot GetCalendarSnapshot(CalendarScope scope, int? entityId = null, bool showCancelled = false)
    {
        if (scope != CalendarScope.Academy && !entityId.HasValue)
        {
            return new CalendarSnapshot(new List<TrainingView>());
        }

        List<TrainingView> sessions = GetCalendar(scope, entityId, showCancelled);
        return new CalendarSnapshot(sessions);
    }

    public List<TrainingView> GetCalendar(CalendarScope scope, int? entityId = null, bool showCancelled = false)
    {
        // On lit chaque catalogue une seule fois pour toute la grille.
        List<Mentor> mentors = _store.Mentors.GetAll();
        List<Discipline> disciplines = _store.Disciplines.GetAll();
        List<Venue> venues = _store.Venues.GetAll();
        var views = new List<TrainingView>();

        foreach (Training session in GetAll())
        {
            if (session.IsCancelled && !showCancelled)
            {
                continue;
            }
            if (!Timetable.Matches(session, scope, entityId))
            {
                continue;
            }

            var view = new TrainingView(session, mentors, disciplines, venues);
            view.InsertInOrder(views);
        }
        return views;
    }
}
