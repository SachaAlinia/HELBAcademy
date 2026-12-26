using HeroAcademy.BusinessLogic;
using Xunit;

namespace HeroAcademy.Tests;

// Le bilan doit correspondre aux séances visibles pour chacun des trois filtres de F5.
public sealed class CalendarSummaryTests : AcademyTestBase
{
    [Theory]
    [InlineData(CalendarScope.Mentor)]
    [InlineData(CalendarScope.Venue)]
    [InlineData(CalendarScope.Discipline)]
    public void FilteredSummaryCountsVisibleCancellationsWithoutTheirHours(CalendarScope scope)
    {
        int planned = Schedule(Session("08:00", "09:30"));
        int cancelled = Schedule(Session("09:30", "12:00"));
        Academy.Trainings.Cancel(cancelled, "Equipment repair.");
        Schedule(Session("08:00", "10:00", mentor: 2, venue: 2, discipline: 2));
        int otherCancellation = Schedule(Session("10:00", "13:00", mentor: 2, venue: 2, discipline: 2));
        Academy.Trainings.Cancel(otherCancellation, "Weather closure.");

        var activeOnly = Academy.Trainings.GetCalendarSnapshot(scope, entityId: 1);
        Assert.Equal(planned, Assert.Single(activeOnly.Sessions).Id);
        Assert.Equal(1, activeOnly.PlannedCount);
        Assert.Equal(0, activeOnly.CancelledCount);
        Assert.Equal(1.5m, activeOnly.PlannedHours);

        // La séance grise s'ajoute au compteur des annulations, le total d'heures reste à 1,5.
        var includingCancelled = Academy.Trainings.GetCalendarSnapshot(scope, entityId: 1, showCancelled: true);
        Assert.Equal(2, includingCancelled.Sessions.Count);
        Assert.Equal(planned, includingCancelled.Sessions[0].Id);
        Assert.Equal(cancelled, includingCancelled.Sessions[1].Id);
        Assert.Equal(1, includingCancelled.PlannedCount);
        Assert.Equal(1, includingCancelled.CancelledCount);
        Assert.Equal(1.5m, includingCancelled.PlannedHours);
    }
}
