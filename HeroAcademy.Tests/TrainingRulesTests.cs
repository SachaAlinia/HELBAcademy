using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

public sealed class TrainingRulesTests : AcademyTestBase
{
    [Fact]
    public void ConsecutiveSessionsInSameVenueAreAccepted()
    {
        Schedule(Session("10:00", "12:00"));
        Schedule(Session("12:00", "14:00"));
        Assert.Equal(2, Academy.Trainings.GetAll().Count);
    }

    [Theory]
    [InlineData("10:30", "11:30")]
    [InlineData("09:00", "13:00")]
    [InlineData("11:00", "13:00")]
    public void VenueRejectsEveryKindOfOverlap(string start, string end)
    {
        Schedule(Session());
        var error = Assert.Throws<BusinessRuleException>(() => Schedule(Session(start, end, mentor: 2)));
        Assert.Contains("R2", error.Message);
    }

    [Fact]
    public void MentorCannotOverlapInDifferentVenues()
    {
        Schedule(Session());
        var error = Assert.Throws<BusinessRuleException>(() => Schedule(Session("11:00", "13:00", venue: 2)));
        Assert.Contains("R3", error.Message);
    }

    [Fact]
    public void SameResourcesAtSameTimeOnAnotherDayAreAccepted()
    {
        Schedule(Session());
        Schedule(Session(day: WeekDay.Tuesday));
        Assert.Equal(2, Academy.Trainings.GetAll().Count);
    }

    [Fact]
    public void VenueCapacityBelowApprenticesIsRejected()
    {
        var venue = Academy.Venues.GetById(1)!;
        venue.Capacity = 19;
        Academy.Venues.Update(venue);
        Assert.Contains("R4", Assert.Throws<BusinessRuleException>(() => Schedule(Session())).Message);
    }

    [Fact]
    public void ExactVenueCapacityIsAccepted()
    {
        var venue = Academy.Venues.GetById(1)!;
        venue.Capacity = 20;
        Academy.Venues.Update(venue);
        Schedule(Session());
        Assert.Single(Academy.Trainings.GetAll());
    }

    [Fact]
    public void WrongVenueTypeIsRejected()
    {
        Assert.Contains("R5", Assert.Throws<BusinessRuleException>(() => Schedule(Session(venue: 3))).Message);
    }

    [Theory]
    [InlineData("07:30", "08:30")]
    [InlineData("17:30", "18:30")]
    [InlineData("12:00", "10:00")]
    [InlineData("10:15", "11:00")]
    [InlineData("10:00", "11:15")]
    [InlineData("10:00", "10:00")]
    [InlineData("10:00:01", "11:00")]
    public void InvalidHoursAreRejected(string start, string end)
    {
        Assert.Contains("R1", Assert.Throws<BusinessRuleException>(() => Schedule(Session(start, end))).Message);
    }

    [Fact]
    public void OpeningClosingAndExactEnduranceAreAccepted()
    {
        Schedule(Session("08:00", "18:00"));
        Assert.Equal(10m, Academy.Mentors.PlannedHours(1));
    }

    [Fact]
    public void WeeklyMentorEnduranceCannotBeExceeded()
    {
        Schedule(Session("08:00", "18:00"));
        Assert.Contains("R6", Assert.Throws<BusinessRuleException>(() => Schedule(Session("08:00", "08:30", day: WeekDay.Tuesday))).Message);
    }

    [Fact]
    public void WeeklyDisciplineHoursCannotBeExceeded()
    {
        var discipline = Academy.Disciplines.GetById(1)!;
        discipline.HoursPerWeek = 2m;
        Academy.Disciplines.Update(discipline);
        Schedule(Session());
        Assert.Contains("R7", Assert.Throws<BusinessRuleException>(() => Schedule(Session("12:00", "12:30", mentor: 2))).Message);
    }

    [Fact]
    public void UpdatingSessionDoesNotConflictWithItselfOrDoubleCountHours()
    {
        int id = Schedule(Session("08:00", "18:00"));
        Academy.Trainings.Update(Academy.Trainings.GetById(id)!);
        Assert.Equal(10m, Academy.Mentors.PlannedHours(1));
        Assert.Single(Academy.Trainings.GetAll());
    }

    [Fact]
    public void IndependentErrorsAreReportedTogetherAndNothingIsSaved()
    {
        Schedule(Session());
        var discipline = Academy.Disciplines.GetById(2)!;
        discipline.Apprentices = 50;
        Academy.Disciplines.Update(discipline);
        var error = Assert.Throws<BusinessRuleException>(() => Schedule(Session("10:15", "11:00", discipline: 2)));
        Assert.Contains("R1", error.Message);
        Assert.Contains("R2", error.Message);
        Assert.Contains("R3", error.Message);
        Assert.Contains("R4", error.Message);
        Assert.Single(Academy.Trainings.GetAll());
    }

    [Fact]
    public void MissingReferenceIsRejectedWithoutSaving()
    {
        Assert.Throws<BusinessRuleException>(() => Schedule(Session(mentor: 999)));
        Assert.Empty(Academy.Trainings.GetAll());
    }

    [Fact]
    public void MissingMentorDoesNotHideVenueAndDisciplineErrors()
    {
        var library = Academy.Venues.GetById(3)!;
        library.Capacity = 19;
        Academy.Venues.Update(library);
        var libraryDiscipline = Academy.Disciplines.GetById(2)!;
        libraryDiscipline.RequiredVenue = VenueType.Library;
        libraryDiscipline.Apprentices = 10;
        Academy.Disciplines.Update(libraryDiscipline);
        Schedule(Session(mentor: 2, venue: 3, discipline: 2));

        var arenaDiscipline = Academy.Disciplines.GetById(1)!;
        arenaDiscipline.HoursPerWeek = 2m;
        Academy.Disciplines.Update(arenaDiscipline);
        Schedule(Session("08:00", "10:00"));

        var error = Assert.Throws<BusinessRuleException>(ScheduleWithMissingMentor);
        Assert.Contains("R2:", error.Message);
        Assert.Contains("R3: Select an existing mentor.", error.Message);
        Assert.Contains("R4:", error.Message);
        Assert.Contains("R5:", error.Message);
        Assert.Contains("R7:", error.Message);
        Assert.Equal(2, Academy.Trainings.GetAll().Count);

        void ScheduleWithMissingMentor() { Academy.Trainings.Schedule(Session(mentor: 999, venue: 3)); }
    }

    [Fact]
    public void MissingVenueDoesNotHideMentorOverlapAndEnduranceErrors()
    {
        Schedule(Session("08:00", "18:00"));

        var error = Assert.Throws<BusinessRuleException>(ScheduleWithMissingVenue);
        Assert.Contains("R2: Select an existing venue.", error.Message);
        Assert.Contains("R3:", error.Message);
        Assert.Contains("R6:", error.Message);
        Assert.Single(Academy.Trainings.GetAll());

        void ScheduleWithMissingVenue() { Academy.Trainings.Schedule(Session(venue: 999)); }
    }
}
