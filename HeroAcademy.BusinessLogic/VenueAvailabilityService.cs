using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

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
        var occupied = new HashSet<int>();
        if (day.HasValue && Enum.IsDefined(day.Value) && start is TimeOnly from && end is TimeOnly to &&
            from >= Timetable.Opening && to <= Timetable.Closing && from < to &&
            Timetable.IsSlot(from) && Timetable.IsSlot(to))
        {
            foreach (Training training in _store.Trainings.GetAll())
            {
                if (training.Id != editingTrainingId && !training.IsCancelled && training.WeekDay == day.Value &&
                    Timetable.Overlap(from, to, training.StartTime, training.EndTime))
                {
                    occupied.Add(training.VenueId);
                }
            }
        }

        var available = new List<Venue>();
        foreach (Venue venue in _store.Venues.GetAll())
        {
            if (occupied.Contains(venue.Id)) continue;
            if (discipline != null && (venue.Type != discipline.RequiredVenue || venue.Capacity < discipline.Apprentices))
                continue;
            available.Add(venue);
        }
        return available;
    }
}
