using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

// Les listes de la fiche et du calendrier doivent raconter la même semaine.
public sealed class CalendarBehaviorTests : AcademyTestBase
{
    [Fact]
    public void SessionsAreSortedByDayStartEndAndId()
    {
        int friday = Schedule(Session("08:00", "09:00", day: WeekDay.Friday));
        int later = Schedule(Session("14:00", "15:00"));
        int longer = Schedule(Session("10:00", "12:00"));
        int shorter = Schedule(Session("10:00", "11:00", mentor: 2, venue: 2));
        Academy.Trainings.Cancel(shorter, "New group.");
        int replacement = Schedule(Session("10:00", "11:00", mentor: 2, venue: 2));

        var rows = Academy.Trainings.GetViews(showCancelled: true);

        // Même début à 10 h. La séance la plus courte passe en premier.
        Assert.Equal(5, rows.Count);
        Assert.Equal(shorter, rows[0].Id);
        Assert.Equal(replacement, rows[1].Id);
        Assert.Equal(longer, rows[2].Id);
        Assert.Equal(later, rows[3].Id);
        Assert.Equal(friday, rows[4].Id);
        Assert.Equal("New group.", rows[0].CancellationReason);
        Assert.Equal("Bram Ash", rows[1].MentorName);
        Assert.Equal("Silver Arena", rows[1].VenueName);
        Assert.Equal("Copper Blades", rows[1].DisciplineName);
    }

    [Fact]
    public void EmptyFilterDoesNotDisplayUnrelatedSessions()
    {
        Schedule(Session());
        var calendar = Academy.Trainings.GetCalendarSnapshot(CalendarScope.Mentor);
        Assert.Empty(calendar.Sessions);
        Assert.Equal(0m, calendar.PlannedHours);
    }

    [Fact]
    public void MissingCatalogsKeepTheSessionVisibleWithItsIds()
    {
        Schedule(Session());
        File.Delete(Path.Combine(DataDirectory, "mentors.json"));
        File.Delete(Path.Combine(DataDirectory, "disciplines.json"));
        File.Delete(Path.Combine(DataDirectory, "venues.json"));

        var row = Assert.Single(Academy.Trainings.GetViews());
        Assert.Equal("[Missing mentor #1]", row.MentorName);
        Assert.Equal("[Missing discipline #1]", row.DisciplineName);
        Assert.Equal("[Missing venue #1]", row.VenueName);
    }

    [Fact]
    public void MovingSessionKeepsDurationAndFreesOldSlot()
    {
        // Le calendrier soumet la nouvelle position au même service que la fiche.
        int id = Schedule(Session("08:30", "10:00"));
        Academy.Trainings.Move(id, WeekDay.Tuesday, new TimeOnly(16, 30));

        Schedule(Session("08:30", "10:00"));
        Assert.Equal(3m, Academy.Mentors.PlannedHours(1));
        Training moved = GetTraining(id);
        Assert.Equal(WeekDay.Tuesday, moved.WeekDay);
        Assert.Equal(new TimeOnly(18, 0), moved.EndTime);
        Assert.Equal(1.5m, moved.DurationHours);
    }

    [Fact]
    public void RejectedMoveKeepsTheOriginalTime()
    {
        int id = Schedule(Session("08:30", "10:00"));
        Schedule(Session("10:30", "12:00", mentor: 2));

        try
        {
            Academy.Trainings.Move(id, WeekDay.Monday, new TimeOnly(10, 0));
            Assert.Fail("The venue is already booked.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R2:", error.Message);
        }
        Training unchanged = GetTraining(id);
        Assert.Equal(new TimeOnly(8, 30), unchanged.StartTime);
        Assert.Equal(new TimeOnly(10, 0), unchanged.EndTime);
    }

    [Fact]
    public void MovingPastClosingTimeIsRejected()
    {
        int id = Schedule(Session("08:30", "10:00"));
        try
        {
            Academy.Trainings.Move(id, WeekDay.Friday, new TimeOnly(17, 0));
            Assert.Fail("The session would end after closing.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R1:", error.Message);
        }
        Assert.Equal(WeekDay.Monday, GetTraining(id).WeekDay);
    }
}
