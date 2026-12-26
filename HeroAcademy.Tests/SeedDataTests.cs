using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

// Chaque test travaille sur sa copie des quatre JSON fournis avec l'application.
public sealed class SeedDataTests : IDisposable
{
    private readonly string _directory =
        Path.Combine(Path.GetTempPath(), "HeroAcademySeedTests", Guid.NewGuid().ToString("N"));

    // Vérifie les effectifs du jeu fourni et recalcule son prestige initial.
    [Fact]
    public void OfficialSeedDataHasRequiredCountsAndInitialPrestige()
    {
        var academy = OpenSeed();
        Assert.Equal(8, academy.Mentors.GetAll().Count);
        Assert.Equal(10, academy.Disciplines.GetAll().Count);
        Assert.Equal(8, academy.Venues.GetAll().Count);
        var trainings = academy.Trainings.GetAll();
        Assert.Equal(30, trainings.Count);
        int cancelled = 0;
        foreach (Training training in trainings)
        {
            if (training.IsCancelled)
            {
                cancelled++;
            }
        }
        Assert.Equal(4, cancelled);
        var snapshot = academy.Dashboard.GetSnapshot();
        Assert.Equal(26, snapshot.PlannedTrainings);
        Assert.Equal(45m, snapshot.PlannedHours);
        // Les 45 heures et les deux hauts faits donnent 45 × 10 + 2 × 250.
        Assert.Equal(2, snapshot.UnlockedAchievements);
        Assert.Equal(950m, snapshot.Prestige);
    }

    [Fact]
    public void EveryPlannedSeedSessionCanBeScheduledThroughBusinessRules()
    {
        var source = OpenSeed();
        var trainings = source.Trainings.GetAll();
        // Repartir des seuls catalogues pour soumettre chaque séance aux vraies règles.
        string replayDirectory = Path.Combine(_directory, "Replay");
        Directory.CreateDirectory(replayDirectory);
        foreach (string filename in new[] { "mentors.json", "disciplines.json", "venues.json" })
        {
            File.Copy(Path.Combine(_directory, filename), Path.Combine(replayDirectory, filename));
        }
        var replay = new Academy(replayDirectory);
        foreach (var training in trainings)
        {
            if (training.IsCancelled)
            {
                continue;
            }
            training.Id = 0;
            replay.Trainings.Schedule(training);
        }
        Assert.Equal(26, replay.Trainings.GetAll().Count);
        Assert.Equal(950m, replay.Dashboard.GetSnapshot().Prestige);
    }

    [Fact]
    public void DemoSeparatesMentorConflictFromVenueConflict()
    {
        // Le lundi, Morgane donne déjà Fireballs dans un autre lieu à 11 h.
        // La tour est libre et le plafond d'Ancient runes n'est pas atteint.
        var academy = OpenSeed();
        var session = new Training
        {
            DisciplineId = 4,
            MentorId = 2,
            VenueId = 4,
            WeekDay = WeekDay.Monday,
            StartTime = new TimeOnly(11, 0),
            EndTime = new TimeOnly(11, 30)
        };

        try
        {
            academy.Trainings.Schedule(session);
            Assert.Fail("Morgane is already teaching.");
        }
        catch (BusinessRuleException error)
        {
            Assert.StartsWith("R3: Morgane", error.Message);
            Assert.DoesNotContain(Environment.NewLine, error.Message);
        }
        Assert.Equal(30, academy.Trainings.GetAll().Count);
    }

    [Fact]
    public void DemoSanctuaryFreesAtHalfPastTen()
    {
        var academy = OpenSeed();
        var session = new Training
        {
            DisciplineId = 10,
            MentorId = 8,
            VenueId = 7,
            WeekDay = WeekDay.Monday,
            StartTime = new TimeOnly(10, 0),
            EndTime = new TimeOnly(10, 30)
        };

        // Le sanctuaire est occupé par Elwen jusqu'à 10 h 30.
        try
        {
            academy.Trainings.Schedule(session);
            Assert.Fail("The sanctuary is still occupied.");
        }
        catch (BusinessRuleException error)
        {
            Assert.StartsWith("R2: Dawn Sanctuary", error.Message);
            Assert.DoesNotContain(Environment.NewLine, error.Message);
        }

        // Décaler les deux bornes de 30 minutes suffit pour supprimer le conflit.
        session.StartTime = new TimeOnly(10, 30);
        session.EndTime = new TimeOnly(11, 0);
        academy.Trainings.Schedule(session);
        Assert.Equal(955m, academy.Dashboard.Prestige());
        academy.Trainings.Cancel(session.Id, "Demonstration");
        Assert.Equal(950m, academy.Dashboard.Prestige());
        academy.Trainings.Delete(session.Id);
        Assert.Equal(30, academy.Trainings.GetAll().Count);
    }

    private Academy OpenSeed()
    {
        Directory.CreateDirectory(_directory);
        foreach (string filename in new[] { "mentors.json", "disciplines.json", "venues.json", "trainings.json" })
        {
            string source = Path.Combine(AppContext.BaseDirectory, "SeedData", filename);
            File.Copy(source, Path.Combine(_directory, filename), overwrite: true);
        }
        return new Academy(_directory);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
        GC.SuppressFinalize(this);
    }
}
