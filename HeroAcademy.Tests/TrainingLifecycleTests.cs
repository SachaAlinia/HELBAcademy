// Tests / TrainingLifecycleTests.cs
// Suit les transitions entre planifié et annulé et les conséquences sur les créneaux et les
// références.

using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

public sealed class TrainingLifecycleTests : AcademyTestBase
{
    // Un motif vide ou constitué d’espaces doit être refusé.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CancellingRequiresAReason(string reason)
    {
        int id = Schedule(Session());
        Assert.Contains("R10", Assert.Throws<BusinessRuleException>(() => Academy.Trainings.Cancel(id, reason)).Message);
        Assert.Equal(TrainingStatus.Planned, Academy.Trainings.GetById(id)!.Status);
    }

    // Vérifie que l’annulation rend le créneau et le quota hebdomadaire disponibles.
    [Fact]
    public void CancelledSessionReleasesResourcesAndWeeklyHours()
    {
        int id = Schedule(Session("08:00", "18:00"));
        Academy.Trainings.Cancel(id, "Repairing the practice shields.");
        Assert.Equal(0m, Academy.Mentors.PlannedHours(1));
        Assert.Equal(0m, Academy.Disciplines.PlannedHours(1));
        Schedule(Session("08:00", "18:00"));
        Assert.Equal(2, Academy.Trainings.GetAll().Count);
    }

    // Une autre séance occupe maintenant le lieu : la réactivation doit échouer.
    [Fact]
    public void ReactivatingAReplacedSessionRevalidatesVenueConflict()
    {
        int id = Schedule(Session());
        Academy.Trainings.Cancel(id, "Mentor absent.");
        Schedule(Session(mentor: 2));
        Assert.Contains("R2", Assert.Throws<BusinessRuleException>(() => Academy.Trainings.Reactivate(id)).Message);
        Assert.Equal(TrainingStatus.Cancelled, Academy.Trainings.GetById(id)!.Status);
    }

    // Quand la séance redevient planifiée, l’ancien motif d’annulation doit être effacé.
    [Fact]
    public void ReactivatingAnAvailableSessionClearsCancellationReason()
    {
        int id = Schedule(Session());
        Academy.Trainings.Cancel(id, "Mentor absent.");
        Academy.Trainings.Reactivate(id);
        var training = Academy.Trainings.GetById(id)!;
        Assert.Equal(TrainingStatus.Planned, training.Status);
        Assert.Equal("", training.CancellationReason);
        Assert.Equal(2m, Academy.Mentors.PlannedHours(1));
    }

    // Une séance annulée est verrouillée jusqu’à sa réactivation.
    [Fact]
    public void CancelledSessionCannotBeEdited()
    {
        int id = Schedule(Session());
        Academy.Trainings.Cancel(id, "Forge repairs.");
        var training = Academy.Trainings.GetById(id)!;
        training.EndTime = new TimeOnly(13, 0);
        Assert.Contains("R10", Assert.Throws<BusinessRuleException>(() => Academy.Trainings.Update(training)).Message);
        Assert.Equal(new TimeOnly(12, 0), Academy.Trainings.GetById(id)!.EndTime);
    }

    // Compare la suppression dans les deux états possibles d’une séance.
    [Fact]
    public void PlannedSessionCannotBeDeletedButCancelledSessionCan()
    {
        int id = Schedule(Session());
        Assert.Contains("R10", Assert.Throws<BusinessRuleException>(() => Academy.Trainings.Delete(id)).Message);
        Academy.Trainings.Cancel(id, "Venue renovation.");
        Academy.Trainings.Delete(id);
        Assert.Empty(Academy.Trainings.GetAll());
    }

    // L’historique d’une séance annulée a toujours besoin de ses références aux catalogues.
    [Fact]
    public void CancelledReferencesStillPreventCatalogDeletion()
    {
        int id = Schedule(Session());
        Academy.Trainings.Cancel(id, "Venue renovation.");
        Assert.Contains("R9", Assert.Throws<BusinessRuleException>(() => Academy.Mentors.Delete(1)).Message);
        Assert.Contains("R9", Assert.Throws<BusinessRuleException>(() => Academy.Disciplines.Delete(1)).Message);
        Assert.Contains("R9", Assert.Throws<BusinessRuleException>(() => Academy.Venues.Delete(1)).Message);
    }
}
