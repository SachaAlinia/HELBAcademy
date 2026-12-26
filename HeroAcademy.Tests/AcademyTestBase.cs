using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

// xUnit crée une instance par test. Chaque scénario dispose donc de sa propre académie.
public abstract class AcademyTestBase : IDisposable
{
    protected string DataDirectory { get; }
    protected Academy Academy { get; }

    protected AcademyTestBase()
    {
        string uniqueName = Guid.NewGuid().ToString("N");
        DataDirectory = Path.Combine(Path.GetTempPath(), "HeroAcademyTests", uniqueName);
        Academy = new Academy(DataDirectory);

        // Les deux mentors peuvent enseigner les deux disciplines. Les deux arènes
        // conviennent au groupe. Le troisième lieu est une bibliothèque pour tester R5.
        Academy.Mentors.Add(new Mentor
        {
            Name = "Elara Flint",
            Level = 30,
            HeroClass = HeroClass.Warrior,
            MaxEndurance = 10m
        });
        Academy.Mentors.Add(new Mentor
        {
            Name = "Bram Ash",
            Level = 25,
            HeroClass = HeroClass.Warrior,
            MaxEndurance = 10m
        });

        Academy.Disciplines.Add(new Discipline
        {
            Name = "Copper Blades",
            HeroClass = HeroClass.Warrior,
            Apprentices = 20,
            RequiredVenue = VenueType.Arena,
            HoursPerWeek = 20m
        });
        Academy.Disciplines.Add(new Discipline
        {
            Name = "Silver Shields",
            HeroClass = HeroClass.Warrior,
            Apprentices = 20,
            RequiredVenue = VenueType.Arena,
            HoursPerWeek = 20m
        });

        Academy.Venues.Add(new Venue
        {
            Name = "Copper Arena",
            Type = VenueType.Arena,
            Capacity = 40
        });
        Academy.Venues.Add(new Venue
        {
            Name = "Silver Arena",
            Type = VenueType.Arena,
            Capacity = 40
        });
        Academy.Venues.Add(new Venue
        {
            Name = "Moon Archive",
            Type = VenueType.Library,
            Capacity = 40
        });
    }

    // Séance valide par défaut. Un test ne précise que les valeurs qui l'intéressent.
    protected static Training Session(string start = "10:00", string end = "12:00",
        int mentor = 1, int venue = 1, int discipline = 1, WeekDay day = WeekDay.Monday)
    {
        return new Training
        {
            MentorId = mentor,
            VenueId = venue,
            DisciplineId = discipline,
            WeekDay = day,
            StartTime = TimeOnly.Parse(start),
            EndTime = TimeOnly.Parse(end),
            Status = TrainingStatus.Planned
        };
    }

    protected int Schedule(Training training)
    {
        Academy.Trainings.Schedule(training);
        // Le dépôt a attribué un Id à l'objet qui lui a été donné.
        return training.Id;
    }

    // Même principe que l'exemple de la page 24. Si le service accepte la séance,
    // le test échoue. En cas de refus, chaque erreur attendue doit être présente.
    protected void AssertScheduleRejected(Training session, params string[] expectedErrors)
    {
        try
        {
            Academy.Trainings.Schedule(session);
            Assert.Fail("The training session should have been rejected.");
        }
        catch (BusinessRuleException error)
        {
            foreach (string message in expectedErrors)
            {
                Assert.Contains(message, error.Message);
            }
        }
    }

    // Vérifier l'existence avant de lire les champs permet d'identifier une donnée de test manquante.
    protected Mentor GetMentor(int id)
    {
        Mentor? item = Academy.Mentors.GetById(id);
        Assert.NotNull(item);
        return item;
    }

    protected Venue GetVenue(int id)
    {
        Venue? item = Academy.Venues.GetById(id);
        Assert.NotNull(item);
        return item;
    }

    protected Discipline GetDiscipline(int id)
    {
        Discipline? item = Academy.Disciplines.GetById(id);
        Assert.NotNull(item);
        return item;
    }

    protected Training GetTraining(int id)
    {
        Training? item = Academy.Trainings.GetById(id);
        Assert.NotNull(item);
        return item;
    }

    public void Dispose()
    {
        // Le dossier est propre à ce test. Les fichiers de démonstration restent intacts.
        if (Directory.Exists(DataDirectory))
        {
            Directory.Delete(DataDirectory, recursive: true);
        }
        GC.SuppressFinalize(this);
    }
}
