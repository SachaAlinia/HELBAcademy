// Tests / GuildAndSeedTests.cs
// Contrôle le prestige et vérifie que le jeu de démonstration est cohérent avec les règles de
// planification.

using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

public sealed class GuildTests : AcademyTestBase
{
    // Sans heure planifiée, les mentors reposés donnent à eux seuls les 250 points initiaux de
    // ce scénario.
    [Fact]
    public void NoTrainingAwardsOnlyRestedMentorsAnd250Prestige()
    {
        var snapshot = Academy.Dashboard.GetSnapshot();
        Assert.Equal(250m, snapshot.Prestige);
        Assert.Equal(0m, snapshot.PlannedHours);
        Assert.Equal(0, snapshot.PlannedTrainings);
    }

    // Une séance annulée cesse de rapporter les points associés à sa durée.
    [Fact]
    public void CancelledSessionsDoNotContributeToPrestige()
    {
        int id = Schedule(Session());
        Assert.Equal(270m, Academy.Dashboard.GetSnapshot().Prestige);
        Academy.Trainings.Cancel(id, "Mentor absent.");
        Assert.Equal(250m, Academy.Dashboard.GetSnapshot().Prestige);
    }
}

public sealed class SeedDataTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "HeroAcademySeedTests", Guid.NewGuid().ToString("N"));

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
        foreach (var training in trainings)
            if (training.IsCancelled) cancelled++;
        Assert.Equal(4, cancelled);
        var snapshot = academy.Dashboard.GetSnapshot();
        Assert.Equal(26, snapshot.PlannedTrainings);
        Assert.Equal(45m, snapshot.PlannedHours);
        // 950 = 45 × 10 + 2 × 250: exactly two achievements.
        Assert.Equal(950m, snapshot.Prestige);
    }

    // Rejoue la planification des séances de démonstration pour vérifier leur compatibilité avec
    // les règles.
    [Fact]
    public void EveryPlannedSeedSessionCanBeScheduledThroughBusinessRules()
    {
        var source = OpenSeed();
        var trainings = source.Trainings.GetAll();
        string replayDirectory = Path.Combine(_directory, "Replay");
        Directory.CreateDirectory(replayDirectory);
        foreach (string filename in new[] { "mentors.json", "disciplines.json", "venues.json" })
            File.Copy(Path.Combine(_directory, filename), Path.Combine(replayDirectory, filename));
        var replay = new Academy(replayDirectory);
        foreach (var training in trainings)
        {
            if (training.Status != TrainingStatus.Planned) continue;
            training.Id = 0;
            replay.Trainings.Schedule(training);
        }
        Assert.Equal(26, replay.Trainings.GetAll().Count);
        Assert.Equal(950m, replay.Dashboard.GetSnapshot().Prestige);
    }

    private Academy OpenSeed()
    {
        Directory.CreateDirectory(_directory);
        foreach (string filename in new[] { "mentors.json", "disciplines.json", "venues.json", "trainings.json" })
            File.Copy(Path.Combine(AppContext.BaseDirectory, "SeedData", filename), Path.Combine(_directory, filename), true);
        return new Academy(_directory);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, true);
        GC.SuppressFinalize(this);
    }
}
