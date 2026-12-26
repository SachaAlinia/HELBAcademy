using Xunit;

namespace HeroAcademy.Tests;

// Le prestige est recalculé après chaque changement du planning.
public sealed class GuildTests : AcademyTestBase
{
    [Fact]
    public void NoTrainingAwardsOnlyRestedMentorsAnd250Prestige()
    {
        var snapshot = Academy.Dashboard.GetSnapshot();
        // À vide, seul « Rested mentors » rapporte des points.
        Assert.Equal(1, snapshot.UnlockedAchievements);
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
