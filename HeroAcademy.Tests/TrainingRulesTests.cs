// Tests / TrainingRulesTests.cs
// Met les règles de planification à l’épreuve, notamment les limites exactes, les conflits et le
// cumul des erreurs.

using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

public sealed class TrainingRulesTests : AcademyTestBase
{
    // La fin de la première séance peut coïncider exactement avec le début de la suivante.
    [Fact]
    public void ConsecutiveSessionsInSameVenueAreAccepted()
    {
        Schedule(Session("10:00", "12:00"));
        Schedule(Session("12:00", "14:00"));
        Assert.Equal(2, Academy.Trainings.GetAll().Count);
    }

    // Les créneaux partiellement superposés ou inclus les uns dans les autres réservent le même
    // lieu.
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

    // Changer de lieu laisse subsister le conflit si le même mentor enseigne aux deux séances.
    [Fact]
    public void MentorCannotOverlapInDifferentVenues()
    {
        Schedule(Session());
        var error = Assert.Throws<BusinessRuleException>(() => Schedule(Session("11:00", "13:00", venue: 2)));
        Assert.Contains("R3", error.Message);
    }

    // Le jour fait partie du créneau : les mêmes ressources peuvent être réutilisées le
    // lendemain.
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
        var venue = Academy.Venues.GetById(1)!;
        venue.Capacity = 19;
        Academy.Venues.Update(venue);
        Assert.Contains("R4", Assert.Throws<BusinessRuleException>(() => Schedule(Session())).Message);
    }

    // Une place par apprenti suffit, y compris à la limite exacte.
    [Fact]
    public void ExactVenueCapacityIsAccepted()
    {
        var venue = Academy.Venues.GetById(1)!;
        venue.Capacity = 20;
        Academy.Venues.Update(venue);
        Schedule(Session());
        Assert.Single(Academy.Trainings.GetAll());
    }

    // Un lieu assez grand peut quand même être incompatible avec la discipline.
    [Fact]
    public void WrongVenueTypeIsRejected()
    {
        Assert.Contains("R5", Assert.Throws<BusinessRuleException>(() => Schedule(Session(venue: 3))).Message);
    }

    // Les horaires fournis permettent de vérifier les bornes, la durée et les demi-heures.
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
        Assert.Contains("R6", Assert.Throws<BusinessRuleException>(() => Schedule(Session("08:00", "08:30", day: WeekDay.Tuesday))).Message);
    }

    // Le plafond de la discipline s’applique au total hebdomadaire des séances.
    [Fact]
    public void WeeklyDisciplineHoursCannotBeExceeded()
    {
        var discipline = Academy.Disciplines.GetById(1)!;
        discipline.HoursPerWeek = 2m;
        Academy.Disciplines.Update(discipline);
        Schedule(Session());
        Assert.Contains("R7", Assert.Throws<BusinessRuleException>(() => Schedule(Session("12:00", "12:30", mentor: 2))).Message);
    }

    // Une modification remplace une séance existante : sa durée ancienne doit être exclue du
    // calcul.
    [Fact]
    public void UpdatingSessionDoesNotConflictWithItselfOrDoubleCountHours()
    {
        int id = Schedule(Session("08:00", "18:00"));
        Academy.Trainings.Update(Academy.Trainings.GetById(id)!);
        Assert.Equal(10m, Academy.Mentors.PlannedHours(1));
        Assert.Single(Academy.Trainings.GetAll());
    }

    // Une seule tentative invalide peut rendre plusieurs motifs et doit laisser le dépôt intact.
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

    // Une séance doit désigner des éléments existants dans les catalogues.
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
