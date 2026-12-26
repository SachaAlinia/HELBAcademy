using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

// F3. Les réservations sont calculées à partir des séances de la semaine.
public sealed class VenueService
{
    private readonly DataStore _store;

    public VenueService(DataStore store)
    {
        _store = store;
    }

    public List<Venue> GetAll()
    {
        return _store.Venues.GetAll();
    }

    public Venue? GetById(int id)
    {
        return _store.Venues.GetById(id);
    }

    public decimal BookedHours(int id)
    {
        return Timetable.PlannedHours(_store.Trainings.GetAll(), CalendarScope.Venue, id);
    }

    public List<Venue> Search(string query, VenueType? type = null)
    {
        var result = new List<Venue>();
        foreach (Venue venue in GetAll())
        {
            // Un filtre vide accepte tous les types de lieux.
            if (type.HasValue && venue.Type != type.Value)
            {
                continue;
            }
            if (CatalogRules.Matches(venue.Name, query))
            {
                result.Add(venue);
            }
        }
        return result;
    }

    public void Add(Venue venue)
    {
        Validate(venue, isUpdate: false);
        _store.Venues.Add(venue);
    }

    public void Update(Venue venue)
    {
        if (GetById(venue.Id) == null)
        {
            throw new InvalidOperationException("The venue no longer exists.");
        }

        Validate(venue, isUpdate: true);
        _store.Venues.Update(venue);
    }

    public void Delete(int id)
    {
        CatalogRules.CheckUnused(_store.Trainings.GetAll(), CalendarScope.Venue, id);
        _store.Venues.Delete(id);
    }

    private void Validate(Venue venue, bool isUpdate)
    {
        ArgumentNullException.ThrowIfNull(venue);
        var errors = new List<string>();
        venue.Name = (venue.Name ?? "").Trim();

        if (venue.Name.Length == 0)
        {
            errors.Add("R8: A venue name is required.");
        }
        foreach (Venue other in GetAll())
        {
            // Une fiche peut garder son nom lors d'une modification.
            if (isUpdate && other.Id == venue.Id)
            {
                continue;
            }
            if (CatalogRules.SameName(venue.Name, other.Name))
            {
                errors.Add("R8: Another venue already has this name.");
            }
        }
        if (!Enum.IsDefined(venue.Type))
        {
            errors.Add("R5: Select a valid venue type.");
        }
        if (venue.Capacity < 1)
        {
            errors.Add("R4: Venue capacity must be at least one.");
        }

        if (isUpdate)
        {
            CheckExistingSessions(venue, errors);
        }
        BusinessRuleException.ThrowIfAny(errors);
    }

    // Le lieu doit encore convenir à chaque groupe qui l'a réservé.
    private void CheckExistingSessions(Venue venue, List<string> errors)
    {
        foreach (Training session in _store.Trainings.GetAll())
        {
            if (session.IsCancelled || session.VenueId != venue.Id)
            {
                continue;
            }
            Discipline? discipline = _store.Disciplines.GetById(session.DisciplineId);
            if (discipline == null)
            {
                continue;
            }
            if (TrainingRules.IsTooSmall(venue, discipline))
            {
                errors.Add($"R4: The updated venue is too small for {discipline.Name} (training #{session.Id}).");
            }
            if (TrainingRules.HasWrongType(venue, discipline))
            {
                errors.Add($"R5: The updated venue type is incompatible with " +
                           $"{discipline.Name} (training #{session.Id}).");
            }
        }
    }
}
