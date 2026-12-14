// BusinessLogic / CatalogServices.cs
// Réunit les règles communes et les trois services des catalogues de mentors, de disciplines et
// de lieux.

using HeroAcademy.Models;
using HeroAcademy.DataAccess;

namespace HeroAcademy.BusinessLogic;

internal static class CatalogRules
{
    internal static void Throw(List<string> errors) { if (errors.Count > 0) throw new BusinessRuleException(errors); }
    internal static bool Matches(string value, string query) { return value.Contains(query, StringComparison.OrdinalIgnoreCase); }
    internal static void CheckTrainingClass(Mentor mentor, Discipline discipline, int trainingId, List<string> errors)
    {
        if (mentor.HeroClass == discipline.HeroClass) return;
        string training = trainingId > 0 ? $" (training #{trainingId})" : "";
        errors.Add($"R11: {mentor.Name} ({DisplayNames.Of(mentor.HeroClass)}) can only teach disciplines of the same class. {discipline.Name} is {DisplayNames.Of(discipline.HeroClass)}{training}.");
    }
    internal static decimal Hours(DataStore store, int id, string kind)
    {
        decimal hours = 0;
        foreach (Training training in store.Trainings.GetAll())
        {
            if (training.IsCancelled) continue;
            if ((kind == "mentor" && training.MentorId == id) || (kind == "discipline" && training.DisciplineId == id) || (kind == "venue" && training.VenueId == id)) hours += training.DurationHours;
        }
        return hours;
    }
    // R9 interdit d’effacer une référence utilisée, même lorsque la séance correspondante a été
    // annulée.
    internal static void CheckUnused(DataStore store, int id, string kind)
    {
        foreach (Training training in store.Trainings.GetAll())
        {
            if ((kind == "mentor" && training.MentorId == id) || (kind == "discipline" && training.DisciplineId == id) || (kind == "venue" && training.VenueId == id))
                throw new BusinessRuleException($"R9: This {kind} is referenced by training #{training.Id}, including cancelled sessions, and cannot be deleted.");
        }
    }
}

public sealed class MentorService
{
    private readonly DataStore _store;
    public MentorService(DataStore store) { _store = store; }
    public List<Mentor> GetAll() { return _store.Mentors.GetAll(); }
    public Mentor? GetById(int id) { return _store.Mentors.GetById(id); }
    public decimal PlannedHours(int id) { return CatalogRules.Hours(_store, id, "mentor"); }
    public List<Mentor> Search(string query)
    {
        var result = new List<Mentor>();
        foreach (Mentor mentor in GetAll())
            if (CatalogRules.Matches(mentor.Name, query) || CatalogRules.Matches(mentor.Nickname, query)) result.Add(mentor);
        return result;
    }
    public void Add(Mentor mentor) { Validate(mentor, false); _store.Mentors.Add(mentor); }
    public void Update(Mentor mentor)
    {
        if (GetById(mentor.Id) == null) throw new InvalidOperationException("The mentor no longer exists.");
        Validate(mentor, true); _store.Mentors.Update(mentor);
    }
    public void Delete(int id) { CatalogRules.CheckUnused(_store, id, "mentor"); _store.Mentors.Delete(id); }
    private void Validate(Mentor mentor, bool update)
    {
        ArgumentNullException.ThrowIfNull(mentor);
        var errors = new List<string>();
        mentor.Name = (mentor.Name ?? "").Trim(); mentor.Nickname = (mentor.Nickname ?? "").Trim();
        if (mentor.Name.Length == 0) errors.Add("R8: A mentor name is required.");
        foreach (Mentor other in GetAll())
            if ((!update || other.Id != mentor.Id) && string.Equals(mentor.Name, other.Name.Trim(), StringComparison.OrdinalIgnoreCase)) errors.Add("R8: Another mentor already has this name.");
        if (!Enum.IsDefined(mentor.HeroClass)) errors.Add("R8: Select a valid hero class.");
        if (mentor.Level < 1 || mentor.Level > 99) errors.Add("R8: The mentor level must be between 1 and 99.");
        if (mentor.MaxEndurance < 1 || mentor.MaxEndurance > 30) errors.Add("R6: Endurance must be between 1 and 30 hours.");
        if (update)
        {
            if (PlannedHours(mentor.Id) > mentor.MaxEndurance) errors.Add("R6: Existing training hours exceed this endurance.");
            foreach (Training training in _store.Trainings.GetAll())
            {
                if (training.IsCancelled || training.MentorId != mentor.Id) continue;
                Discipline? discipline = _store.Disciplines.GetById(training.DisciplineId);
                if (discipline != null) CatalogRules.CheckTrainingClass(mentor, discipline, training.Id, errors);
            }
        }
        // Tous les contrôles précédents peuvent contribuer au même message de refus.
        CatalogRules.Throw(errors);
    }
}

public sealed class DisciplineService
{
    private readonly DataStore _store;
    public DisciplineService(DataStore store) { _store = store; }
    public List<Discipline> GetAll() { return _store.Disciplines.GetAll(); }
    public Discipline? GetById(int id) { return _store.Disciplines.GetById(id); }
    public decimal PlannedHours(int id) { return CatalogRules.Hours(_store, id, "discipline"); }
    public List<Discipline> Search(string query, VenueType? requiredVenue = null)
    {
        var result = new List<Discipline>();
        foreach (Discipline discipline in GetAll())
            if (CatalogRules.Matches(discipline.Name, query) && (!requiredVenue.HasValue || discipline.RequiredVenue == requiredVenue)) result.Add(discipline);
        return result;
    }
    public void Add(Discipline discipline) { Validate(discipline, false); _store.Disciplines.Add(discipline); }
    public void Update(Discipline discipline)
    {
        if (GetById(discipline.Id) == null) throw new InvalidOperationException("The discipline no longer exists.");
        Validate(discipline, true); _store.Disciplines.Update(discipline);
    }
    public void Delete(int id) { CatalogRules.CheckUnused(_store, id, "discipline"); _store.Disciplines.Delete(id); }
    private void Validate(Discipline discipline, bool update)
    {
        ArgumentNullException.ThrowIfNull(discipline);
        var errors = new List<string>();
        discipline.Name = (discipline.Name ?? "").Trim();
        if (discipline.Name.Length == 0) errors.Add("R8: A discipline name is required.");
        foreach (Discipline other in GetAll())
            if ((!update || other.Id != discipline.Id) && string.Equals(discipline.Name, other.Name.Trim(), StringComparison.OrdinalIgnoreCase)) errors.Add("R8: Another discipline already has this name.");
        if (!Enum.IsDefined(discipline.HeroClass)) errors.Add("R8: Select a valid hero class.");
        if (!Enum.IsDefined(discipline.RequiredVenue)) errors.Add("R5: Select a valid required venue type.");
        if (discipline.Apprentices < 1) errors.Add("R4: A discipline must have at least one apprentice.");
        if (discipline.HoursPerWeek <= 0 || discipline.HoursPerWeek % 0.5m != 0) errors.Add("R7: Weekly hours must be positive and a multiple of half an hour.");
        if (update)
        {
            if (PlannedHours(discipline.Id) > discipline.HoursPerWeek) errors.Add("R7: Existing training hours exceed the new weekly hours.");
            foreach (Training training in _store.Trainings.GetAll())
            {
                if (training.IsCancelled || training.DisciplineId != discipline.Id) continue;
                Mentor? mentor = _store.Mentors.GetById(training.MentorId);
                if (mentor != null) CatalogRules.CheckTrainingClass(mentor, discipline, training.Id, errors);
                Venue? venue = _store.Venues.GetById(training.VenueId);
                if (venue == null) continue;
                // Le lieu doit accueillir tout le groupe et correspondre au type exigé par la
                // discipline.
                if (venue.Capacity < discipline.Apprentices) errors.Add($"R4: {venue.Name} is too small for the new apprentice count (training #{training.Id}).");
                if (venue.Type != discipline.RequiredVenue) errors.Add($"R5: {venue.Name} has the wrong type for the updated discipline (training #{training.Id}).");
            }
        }
        // Tous les contrôles précédents peuvent contribuer au même message de refus.
        CatalogRules.Throw(errors);
    }
}

public sealed class VenueService
{
    private readonly DataStore _store;
    public VenueService(DataStore store) { _store = store; }
    public List<Venue> GetAll() { return _store.Venues.GetAll(); }
    public Venue? GetById(int id) { return _store.Venues.GetById(id); }
    public decimal BookedHours(int id) { return CatalogRules.Hours(_store, id, "venue"); }
    public List<Venue> Search(string query, VenueType? type = null)
    {
        var result = new List<Venue>();
        foreach (Venue venue in GetAll()) if (CatalogRules.Matches(venue.Name, query) && (!type.HasValue || venue.Type == type)) result.Add(venue);
        return result;
    }
    public void Add(Venue venue) { Validate(venue, false); _store.Venues.Add(venue); }
    public void Update(Venue venue)
    {
        if (GetById(venue.Id) == null) throw new InvalidOperationException("The venue no longer exists.");
        Validate(venue, true); _store.Venues.Update(venue);
    }
    public void Delete(int id) { CatalogRules.CheckUnused(_store, id, "venue"); _store.Venues.Delete(id); }
    private void Validate(Venue venue, bool update)
    {
        ArgumentNullException.ThrowIfNull(venue);
        var errors = new List<string>();
        venue.Name = (venue.Name ?? "").Trim();
        if (venue.Name.Length == 0) errors.Add("R8: A venue name is required.");
        foreach (Venue other in GetAll())
            if ((!update || other.Id != venue.Id) && string.Equals(venue.Name, other.Name.Trim(), StringComparison.OrdinalIgnoreCase)) errors.Add("R8: Another venue already has this name.");
        if (!Enum.IsDefined(venue.Type)) errors.Add("R5: Select a valid venue type.");
        if (venue.Capacity < 1) errors.Add("R4: Venue capacity must be at least one.");
        if (update)
        {
            foreach (Training training in _store.Trainings.GetAll())
            {
                if (training.IsCancelled || training.VenueId != venue.Id) continue;
                Discipline? discipline = _store.Disciplines.GetById(training.DisciplineId);
                if (discipline == null) continue;
                // Le lieu doit accueillir tout le groupe et correspondre au type exigé par la
                // discipline.
                if (venue.Capacity < discipline.Apprentices) errors.Add($"R4: The updated venue is too small for {discipline.Name} (training #{training.Id}).");
                if (venue.Type != discipline.RequiredVenue) errors.Add($"R5: The updated venue type is incompatible with {discipline.Name} (training #{training.Id}).");
            }
        }
        // Tous les contrôles précédents peuvent contribuer au même message de refus.
        CatalogRules.Throw(errors);
    }
}
