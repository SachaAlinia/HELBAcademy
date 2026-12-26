using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

// R10 protège le cycle de vie des séances. R9 conserve les références de l'historique.
public sealed class TrainingLifecycleTests : AcademyTestBase
{
    // Un motif vide ou constitué d’espaces doit être refusé.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CancellingRequiresAReason(string reason)
    {
        int id = Schedule(Session());
        try
        {
            Academy.Trainings.Cancel(id, reason);
            Assert.Fail("A cancellation reason is required.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R10:", error.Message);
        }
        Assert.Equal(TrainingStatus.Planned, GetTraining(id).Status);
    }

    [Fact]
    public void CancelledSessionReleasesResourcesAndWeeklyHours()
    {
        int id = Schedule(Session("08:00", "18:00"));
        // Après l'annulation, les dix heures peuvent être réutilisées intégralement.
        Academy.Trainings.Cancel(id, "Repairing the practice shields.");
        Assert.Equal(0m, Academy.Mentors.PlannedHours(1));
        Assert.Equal(0m, Academy.Disciplines.PlannedHours(1));
        Schedule(Session("08:00", "18:00"));
        Assert.Equal(2, Academy.Trainings.GetAll().Count);
    }

    [Fact]
    public void ReactivatingAReplacedSessionRevalidatesVenueConflict()
    {
        int id = Schedule(Session());
        Academy.Trainings.Cancel(id, "Mentor absent.");
        // Un autre mentor occupe le même lieu avant la réactivation.
        Schedule(Session(mentor: 2));
        try
        {
            Academy.Trainings.Reactivate(id);
            Assert.Fail("The venue is now occupied.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R2:", error.Message);
        }
        Assert.Equal(TrainingStatus.Cancelled, GetTraining(id).Status);
    }

    // Quand la séance redevient planifiée, l’ancien motif d’annulation doit être effacé.
    [Fact]
    public void ReactivatingAnAvailableSessionClearsCancellationReason()
    {
        int id = Schedule(Session());
        Academy.Trainings.Cancel(id, "Mentor absent.");
        Academy.Trainings.Reactivate(id);
        var training = GetTraining(id);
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
        var training = GetTraining(id);
        training.EndTime = new TimeOnly(13, 0);
        try
        {
            Academy.Trainings.Update(training);
            Assert.Fail("A cancelled session should be locked.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R10:", error.Message);
        }
        Assert.Equal(new TimeOnly(12, 0), GetTraining(id).EndTime);
    }

    // Compare la suppression dans les deux états possibles d’une séance.
    [Fact]
    public void PlannedSessionCannotBeDeletedButCancelledSessionCan()
    {
        int id = Schedule(Session());
        try
        {
            Academy.Trainings.Delete(id);
            Assert.Fail("Cancel the session before deleting it.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R10:", error.Message);
        }
        Academy.Trainings.Cancel(id, "Venue renovation.");
        Academy.Trainings.Delete(id);
        Assert.Empty(Academy.Trainings.GetAll());
    }

    [Theory]
    [InlineData(CalendarScope.Mentor)]
    [InlineData(CalendarScope.Discipline)]
    [InlineData(CalendarScope.Venue)]
    public void CancelledReferencesStillPreventCatalogDeletion(CalendarScope catalog)
    {
        int id = Schedule(Session());
        Academy.Trainings.Cancel(id, "Venue renovation.");

        // La même règle R9 doit protéger chacune des trois références de la séance.
        try
        {
            switch (catalog)
            {
                case CalendarScope.Mentor:
                    Academy.Mentors.Delete(1);
                    break;
                case CalendarScope.Discipline:
                    Academy.Disciplines.Delete(1);
                    break;
                case CalendarScope.Venue:
                    Academy.Venues.Delete(1);
                    break;
            }
            Assert.Fail("Cancelled sessions still refer to this record.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R9:", error.Message);
        }
    }
}
