using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

// R8. Un nom doit être unique dans son catalogue, même si on change les majuscules.
public sealed class CatalogTests : AcademyTestBase
{
    // Deux graphies qui ne diffèrent que par la casse désignent le même nom pour la règle R8.
    [Fact]
    public void MentorNamesAreUniqueIgnoringCase()
    {
        var duplicate = new Mentor { Name = "elara flint", Level = 1, MaxEndurance = 1m };
        try
        {
            Academy.Mentors.Add(duplicate);
            Assert.Fail("The mentor name already exists.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R8:", error.Message);
        }
    }

    // La règle d’unicité vaut aussi dans chacun des deux autres catalogues.
    [Fact]
    public void DisciplineAndVenueNamesAreUniqueIgnoringCase()
    {
        var discipline = new Discipline { Name = "copper blades", Apprentices = 1, HoursPerWeek = 1m };
        try
        {
            Academy.Disciplines.Add(discipline);
            Assert.Fail("The discipline name already exists.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R8:", error.Message);
        }

        var venue = new Venue { Name = "copper arena", Capacity = 1 };
        try
        {
            Academy.Venues.Add(venue);
            Assert.Fail("The venue name already exists.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R8:", error.Message);
        }
    }

    // Une fiche peut garder son nom, mais ne peut reprendre celui d’une autre.
    [Fact]
    public void UpdatingCatalogNameExcludesItselfButChecksOtherNames()
    {
        Mentor mentor = GetMentor(1);
        Academy.Mentors.Update(mentor);
        mentor.Name = "BRAM ASH";
        try
        {
            Academy.Mentors.Update(mentor);
            Assert.Fail("This name belongs to the second mentor.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R8:", error.Message);
        }
        Assert.Equal("Elara Flint", GetMentor(1).Name);
    }

    [Fact]
    public void AddingAfterADeletionUsesMaximumIdentifierPlusOne()
    {
        // Il reste le mentor 2. Le prochain doit recevoir 3 même s'il n'y a qu'une seule ligne.
        Academy.Mentors.Delete(1);
        Academy.Mentors.Add(new Mentor { Name = "Nora Reed", Level = 1, MaxEndurance = 1m });
        Assert.Equal(3, Academy.Mentors.GetAll()[1].Id);
    }

    // Une mise à jour doit signaler que l’identifiant demandé est introuvable.
    [Fact]
    public void UpdatingMissingEntityThrowsInvalidOperationException()
    {
        var missing = new Mentor { Id = 999, Name = "Missing", Level = 1, MaxEndurance = 1m };
        try
        {
            Academy.Mentors.Update(missing);
            Assert.Fail("The missing mentor should be rejected.");
        }
        catch (InvalidOperationException error)
        {
            Assert.Contains("no longer exists", error.Message);
        }
    }
}
