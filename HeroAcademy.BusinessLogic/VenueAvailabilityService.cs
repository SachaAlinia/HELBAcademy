using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

// Le filtre propose des lieux pour la fiche. Le service vérifie encore les règles à l'enregistrement.
public sealed class VenueAvailabilityService
{
    private readonly DataStore _store;

    public VenueAvailabilityService(DataStore store)
    {
        _store = store;
    }

    public List<Venue> GetAvailable(Discipline? discipline, WeekDay? day, TimeOnly? start, TimeOnly? end,
        int editingTrainingId = 0)
    {
        List<int> occupied = FindOccupiedVenues(day, start, end, editingTrainingId);
        var available = new List<Venue>();

        foreach (Venue venue in _store.Venues.GetAll())
        {
            if (occupied.Contains(venue.Id))
            {
                continue;
            }

            if (discipline != null)
            {
                if (TrainingRules.IsTooSmall(venue, discipline) ||
                    TrainingRules.HasWrongType(venue, discipline))
                {
                    continue;
                }
            }
            available.Add(venue);
        }
        return available;
    }

    private List<int> FindOccupiedVenues(WeekDay? day, TimeOnly? start, TimeOnly? end, int editingTrainingId)
    {
        var occupied = new List<int>();

        // Pendant la saisie, le créneau peut être incomplet. Seuls le type et
        // la capacité sont alors utilisés pour proposer des lieux.
        if (!day.HasValue || !start.HasValue || !end.HasValue)
        {
            return occupied;
        }
        if (!Enum.IsDefined(day.Value) || !Timetable.IsValidRange(start.Value, end.Value))
        {
            return occupied;
        }

        // On écarte les mêmes séances qu'au moment de la sauvegarde.
        List<Training> sessions = _store.Trainings.GetAll();
        foreach (Training session in TrainingRules.OtherPlannedSessions(sessions, editingTrainingId))
        {
            if (session.WeekDay == day.Value &&
                Timetable.Overlap(start.Value, end.Value, session.StartTime, session.EndTime))
            {
                occupied.Add(session.VenueId);
            }
        }
        return occupied;
    }
}
