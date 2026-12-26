using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

// F1. La fiche du mentor et le tableau de la guilde utilisent le même calcul d'heures.
public sealed class MentorService
{
    private readonly DataStore _store;

    public MentorService(DataStore store)
    {
        _store = store;
    }

    public List<Mentor> GetAll()
    {
        return _store.Mentors.GetAll();
    }

    public Mentor? GetById(int id)
    {
        return _store.Mentors.GetById(id);
    }

    public decimal PlannedHours(int id)
    {
        return Timetable.PlannedHours(_store.Trainings.GetAll(), CalendarScope.Mentor, id);
    }

    public List<Mentor> Search(string query)
    {
        var result = new List<Mentor>();
        foreach (Mentor mentor in GetAll())
        {
            if (CatalogRules.Matches(mentor.Name, query) || CatalogRules.Matches(mentor.Nickname, query))
            {
                result.Add(mentor);
            }
        }
        return result;
    }

    public void Add(Mentor mentor)
    {
        Validate(mentor, isUpdate: false);
        _store.Mentors.Add(mentor);
    }

    public void Update(Mentor mentor)
    {
        if (GetById(mentor.Id) == null)
        {
            throw new InvalidOperationException("The mentor no longer exists.");
        }

        Validate(mentor, isUpdate: true);
        _store.Mentors.Update(mentor);
    }

    public void Delete(int id)
    {
        CatalogRules.CheckUnused(_store.Trainings.GetAll(), CalendarScope.Mentor, id);
        _store.Mentors.Delete(id);
    }

    private void Validate(Mentor mentor, bool isUpdate)
    {
        ArgumentNullException.ThrowIfNull(mentor);
        var errors = new List<string>();
        mentor.Name = (mentor.Name ?? "").Trim();
        mentor.Nickname = (mentor.Nickname ?? "").Trim();

        if (mentor.Name.Length == 0)
        {
            errors.Add("R8: A mentor name is required.");
        }
        foreach (Mentor other in GetAll())
        {
            // Le mentor peut garder son propre nom lors d'une modification.
            if (isUpdate && other.Id == mentor.Id)
            {
                continue;
            }
            if (CatalogRules.SameName(mentor.Name, other.Name))
            {
                errors.Add("R8: Another mentor already has this name.");
            }
        }
        if (!Enum.IsDefined(mentor.HeroClass))
        {
            errors.Add("R8: Select a valid hero class.");
        }
        if (mentor.Level < 1 || mentor.Level > 99)
        {
            errors.Add("R8: The mentor level must be between 1 and 99.");
        }
        if (mentor.MaxEndurance < 1 || mentor.MaxEndurance > 30)
        {
            errors.Add("R6: Endurance must be between 1 and 30 hours.");
        }

        if (isUpdate)
        {
            CheckExistingSessions(mentor, errors);
        }
        BusinessRuleException.ThrowIfAny(errors);
    }

    // Diminuer l'endurance ou changer la classe peut invalider une séance déjà planifiée.
    private void CheckExistingSessions(Mentor mentor, List<string> errors)
    {
        List<Training> sessions = _store.Trainings.GetAll();
        decimal hours = Timetable.PlannedHours(sessions, CalendarScope.Mentor, mentor.Id);
        if (hours > mentor.MaxEndurance)
        {
            errors.Add("R6: Existing training hours exceed this endurance.");
        }

        foreach (Training session in sessions)
        {
            if (session.IsCancelled || session.MentorId != mentor.Id)
            {
                continue;
            }
            Discipline? discipline = _store.Disciplines.GetById(session.DisciplineId);
            if (discipline != null)
            {
                TrainingRules.CheckClass(mentor, discipline, session.Id, errors);
            }
        }
    }
}
