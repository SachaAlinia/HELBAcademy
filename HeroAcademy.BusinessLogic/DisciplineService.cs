using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

// F2. Chaque discipline fixe le nombre d'apprentis, le lieu requis et le volume hebdomadaire.
public sealed class DisciplineService
{
    private readonly DataStore _store;

    public DisciplineService(DataStore store)
    {
        _store = store;
    }

    public List<Discipline> GetAll()
    {
        return _store.Disciplines.GetAll();
    }

    public Discipline? GetById(int id)
    {
        return _store.Disciplines.GetById(id);
    }

    public decimal PlannedHours(int id)
    {
        return Timetable.PlannedHours(_store.Trainings.GetAll(), CalendarScope.Discipline, id);
    }

    public List<Discipline> Search(string query, VenueType? requiredVenue = null)
    {
        var result = new List<Discipline>();
        foreach (Discipline discipline in GetAll())
        {
            // Un filtre vide accepte tous les types de lieux.
            if (requiredVenue.HasValue && discipline.RequiredVenue != requiredVenue.Value)
            {
                continue;
            }
            if (CatalogRules.Matches(discipline.Name, query))
            {
                result.Add(discipline);
            }
        }
        return result;
    }

    public void Add(Discipline discipline)
    {
        Validate(discipline, isUpdate: false);
        _store.Disciplines.Add(discipline);
    }

    public void Update(Discipline discipline)
    {
        if (GetById(discipline.Id) == null)
        {
            throw new InvalidOperationException("The discipline no longer exists.");
        }

        Validate(discipline, isUpdate: true);
        _store.Disciplines.Update(discipline);
    }

    public void Delete(int id)
    {
        CatalogRules.CheckUnused(_store.Trainings.GetAll(), CalendarScope.Discipline, id);
        _store.Disciplines.Delete(id);
    }

    private void Validate(Discipline discipline, bool isUpdate)
    {
        ArgumentNullException.ThrowIfNull(discipline);
        var errors = new List<string>();
        discipline.Name = (discipline.Name ?? "").Trim();

        if (discipline.Name.Length == 0)
        {
            errors.Add("R8: A discipline name is required.");
        }
        foreach (Discipline other in GetAll())
        {
            // Une fiche peut garder son nom lors d'une modification.
            if (isUpdate && other.Id == discipline.Id)
            {
                continue;
            }
            if (CatalogRules.SameName(discipline.Name, other.Name))
            {
                errors.Add("R8: Another discipline already has this name.");
            }
        }
        if (!Enum.IsDefined(discipline.HeroClass))
        {
            errors.Add("R8: Select a valid hero class.");
        }
        if (!Enum.IsDefined(discipline.RequiredVenue))
        {
            errors.Add("R5: Select a valid required venue type.");
        }
        if (discipline.Apprentices < 1)
        {
            errors.Add("R4: A discipline must have at least one apprentice.");
        }

        // Un multiple de 0,5 donne un reste nul. Par exemple 1,5 h est accepté, 1,25 h est refusé.
        if (discipline.HoursPerWeek <= 0 || discipline.HoursPerWeek % 0.5m != 0)
        {
            errors.Add("R7: Weekly hours must be positive and a multiple of half an hour.");
        }

        if (isUpdate)
        {
            CheckExistingSessions(discipline, errors);
        }
        BusinessRuleException.ThrowIfAny(errors);
    }

    private void CheckExistingSessions(Discipline discipline, List<string> errors)
    {
        List<Training> sessions = _store.Trainings.GetAll();
        decimal hours = Timetable.PlannedHours(sessions, CalendarScope.Discipline, discipline.Id);
        if (hours > discipline.HoursPerWeek)
        {
            errors.Add("R7: Existing training hours exceed the new weekly hours.");
        }

        // Un changement de classe ou d'effectif peut rendre le mentor ou le lieu incompatible.
        foreach (Training session in sessions)
        {
            if (session.IsCancelled || session.DisciplineId != discipline.Id)
            {
                continue;
            }

            Mentor? mentor = _store.Mentors.GetById(session.MentorId);
            if (mentor != null)
            {
                TrainingRules.CheckClass(mentor, discipline, session.Id, errors);
            }

            Venue? venue = _store.Venues.GetById(session.VenueId);
            if (venue == null)
            {
                continue;
            }
            if (TrainingRules.IsTooSmall(venue, discipline))
            {
                errors.Add($"R4: {venue.Name} is too small for the new apprentice count (training #{session.Id}).");
            }
            if (TrainingRules.HasWrongType(venue, discipline))
            {
                errors.Add($"R5: {venue.Name} has the wrong type for the updated discipline (training #{session.Id}).");
            }
        }
    }
}
