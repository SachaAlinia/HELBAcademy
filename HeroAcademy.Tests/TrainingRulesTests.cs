using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

// R1 à R7. Chaque scénario change une condition puis vérifie la décision du service.
public sealed class TrainingRulesTests : AcademyTestBase
{
    [Fact]
    public void ConsecutiveSessionsInSameVenueAreAccepted()
    {
        // La fin du premier créneau est exactement le début du suivant.
        Schedule(Session("10:00", "12:00"));
        Schedule(Session("12:00", "14:00"));
        Assert.Equal(2, Academy.Trainings.GetAll().Count);
    }

    // Même un chevauchement partiel suffit à bloquer le lieu.
    [Theory]
    [InlineData("10:30", "11:30")]
    [InlineData("09:00", "13:00")]
    [InlineData("11:00", "13:00")]
    public void VenueRejectsEveryKindOfOverlap(string start, string end)
    {
        Schedule(Session());
        AssertScheduleRejected(Session(start, end, mentor: 2), "R2:");
    }

    // Changer de lieu laisse subsister le conflit si le même mentor enseigne aux deux séances.
    [Fact]
    public void MentorCannotOverlapInDifferentVenues()
    {
        Schedule(Session());
        AssertScheduleRejected(Session("11:00", "13:00", venue: 2), "R3:");
    }

    // Le lendemain, les mêmes ressources sont à nouveau disponibles pour ce créneau.
    [Fact]
    public void SameResourcesAtSameTimeOnAnotherDayAreAccepted()
    {
        Schedule(Session());
        Schedule(Session(day: WeekDay.Tuesday));
        Assert.Equal(2, Academy.Trainings.GetAll().Count);
    }

    // Le lieu doit accueillir tout le groupe d’apprentis.
    [Fact]
    public void VenueCapacityBelowApprenticesIsRejected()
    {
        var venue = GetVenue(1);
        venue.Capacity = 19;
        Academy.Venues.Update(venue);
        AssertScheduleRejected(Session(), "R4:");
    }

    // Une place par apprenti suffit, y compris à la limite exacte.
    [Fact]
    public void ExactVenueCapacityIsAccepted()
    {
        var venue = GetVenue(1);
        venue.Capacity = 20;
        Academy.Venues.Update(venue);
        Schedule(Session());
        Assert.Single(Academy.Trainings.GetAll());
    }

    // Un lieu assez grand peut quand même être incompatible avec la discipline.
    [Fact]
    public void WrongVenueTypeIsRejected()
    {
        AssertScheduleRejected(Session(venue: 3), "R5:");
    }

    // xUnit rejoue la même vérification R1 pour chaque paire d'heures.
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
        AssertScheduleRejected(Session(start, end), "R1:");
    }

    // Les valeurs exactement égales aux limites autorisées doivent passer la validation.
    [Fact]
    public void OpeningClosingAndExactEnduranceAreAccepted()
    {
        Schedule(Session("08:00", "18:00"));
        Assert.Equal(10m, Academy.Mentors.PlannedHours(1));
    }

    // Additionner les séances de la semaine permet de détecter le dépassement d’endurance.
    [Fact]
    public void WeeklyMentorEnduranceCannotBeExceeded()
    {
        Schedule(Session("08:00", "18:00"));
        AssertScheduleRejected(Session("08:00", "08:30", day: WeekDay.Tuesday), "R6:");
    }

    // Le plafond de la discipline s’applique au total hebdomadaire des séances.
    [Fact]
    public void WeeklyDisciplineHoursCannotBeExceeded()
    {
        var discipline = GetDiscipline(1);
        discipline.HoursPerWeek = 2m;
        Academy.Disciplines.Update(discipline);
        Schedule(Session());
        AssertScheduleRejected(Session("12:00", "12:30", mentor: 2), "R7:");
    }

    [Fact]
    public void UpdatingSessionDoesNotConflictWithItselfOrDoubleCountHours()
    {
        int id = Schedule(Session("08:00", "18:00"));
        // La journée est déjà pleine. Si le code comptait deux fois la séance, R6 échouerait.
        Academy.Trainings.Update(GetTraining(id));
        Assert.Equal(10m, Academy.Mentors.PlannedHours(1));
        Assert.Single(Academy.Trainings.GetAll());
    }

    [Fact]
    public void IndependentErrorsAreReportedTogetherAndNothingIsSaved()
    {
        Schedule(Session());
        var discipline = GetDiscipline(2);
        discipline.Apprentices = 50;
        Academy.Disciplines.Update(discipline);
        // Une seule tentative cumule heure invalide, lieu et mentor occupés et capacité insuffisante.
        var session = Session("10:15", "11:00", discipline: 2);
        AssertScheduleRejected(session, "R1:", "R2:", "R3:", "R4:");
        Assert.Single(Academy.Trainings.GetAll());
    }

    // Une séance doit désigner des éléments existants dans les catalogues.
    [Fact]
    public void MissingReferenceIsRejectedWithoutSaving()
    {
        AssertScheduleRejected(Session(mentor: 999), "R3:");
        Assert.Empty(Academy.Trainings.GetAll());
    }

    [Fact]
    public void MissingMentorDoesNotHideVenueAndDisciplineErrors()
    {
        var library = GetVenue(3);
        library.Capacity = 19;
        Academy.Venues.Update(library);
        var libraryDiscipline = GetDiscipline(2);
        libraryDiscipline.RequiredVenue = VenueType.Library;
        libraryDiscipline.Apprentices = 10;
        Academy.Disciplines.Update(libraryDiscipline);
        Schedule(Session(mentor: 2, venue: 3, discipline: 2));

        var arenaDiscipline = GetDiscipline(1);
        arenaDiscipline.HoursPerWeek = 2m;
        Academy.Disciplines.Update(arenaDiscipline);
        Schedule(Session("08:00", "10:00"));

        var session = Session(mentor: 999, venue: 3);
        AssertScheduleRejected(session, "R2:", "R3: Select an existing mentor.", "R4:", "R5:", "R7:");
        Assert.Equal(2, Academy.Trainings.GetAll().Count);
    }

    [Fact]
    public void MissingVenueDoesNotHideMentorOverlapAndEnduranceErrors()
    {
        Schedule(Session("08:00", "18:00"));

        AssertScheduleRejected(Session(venue: 999), "R2: Select an existing venue.", "R3:", "R6:");
        Assert.Single(Academy.Trainings.GetAll());
    }
}
