// Tests / AcademyTestBase.cs
// Prépare une académie temporaire avec des catalogues connus pour rendre chaque scénario
// indépendant.

using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Tests;

public abstract class AcademyTestBase : IDisposable
{
    protected string DataDirectory { get; } = Path.Combine(Path.GetTempPath(), "HeroAcademyTests", Guid.NewGuid().ToString("N"));
    protected Academy Academy { get; }

    protected AcademyTestBase()
    {
        // Chaque scénario dispose de son propre dossier de données et de catalogues préparés
        // pour le test.
        Academy = new Academy(DataDirectory);
        Academy.Mentors.Add(new Mentor { Name = "Elara Flint", Level = 30, HeroClass = HeroClass.Warrior, MaxEndurance = 10m });
        Academy.Mentors.Add(new Mentor { Name = "Bram Ash", Level = 25, HeroClass = HeroClass.Warrior, MaxEndurance = 10m });
        Academy.Disciplines.Add(new Discipline { Name = "Copper Blades", HeroClass = HeroClass.Warrior, Apprentices = 20, RequiredVenue = VenueType.Arena, HoursPerWeek = 20m });
        Academy.Disciplines.Add(new Discipline { Name = "Silver Shields", HeroClass = HeroClass.Warrior, Apprentices = 20, RequiredVenue = VenueType.Arena, HoursPerWeek = 20m });
        Academy.Venues.Add(new Venue { Name = "Copper Arena", Type = VenueType.Arena, Capacity = 40 });
        Academy.Venues.Add(new Venue { Name = "Silver Arena", Type = VenueType.Arena, Capacity = 40 });
        Academy.Venues.Add(new Venue { Name = "Moon Archive", Type = VenueType.Library, Capacity = 40 });
    }

    protected static Training Session(string start = "10:00", string end = "12:00", int mentor = 1, int venue = 1, int discipline = 1, WeekDay day = WeekDay.Monday)
    {
        return new Training
        {
            MentorId = mentor, VenueId = venue, DisciplineId = discipline, WeekDay = day,
            StartTime = TimeOnly.Parse(start), EndTime = TimeOnly.Parse(end), Status = TrainingStatus.Planned
        };
    }

    // Enregistre la séance de test et renvoie son identifiant pour les opérations suivantes.
    protected int Schedule(Training training)
    {
        Academy.Trainings.Schedule(training);
        return Academy.Trainings.GetAll()[Academy.Trainings.GetAll().Count - 1].Id;
    }

    public void Dispose()
    {
        if (Directory.Exists(DataDirectory)) Directory.Delete(DataDirectory, true);
        GC.SuppressFinalize(this);
    }
}
