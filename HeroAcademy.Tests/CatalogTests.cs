// Tests / CatalogTests.cs
// Exerce les règles de nom unique et le comportement des identifiants après ajout, modification
// ou suppression.

using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

public sealed class CatalogTests : AcademyTestBase
{
    // Deux graphies qui ne diffèrent que par la casse désignent le même nom pour la règle R8.
    [Fact]
    public void MentorNamesAreUniqueIgnoringCase()
    {
        var error = Assert.Throws<BusinessRuleException>(() => Academy.Mentors.Add(new Mentor { Name = "elara flint", Level = 1, MaxEndurance = 1m }));
        Assert.Contains("R8", error.Message);
    }

    // La règle d’unicité vaut aussi dans chacun des deux autres catalogues.
    [Fact]
    public void DisciplineAndVenueNamesAreUniqueIgnoringCase()
    {
        Assert.Contains("R8", Assert.Throws<BusinessRuleException>(() => Academy.Disciplines.Add(new Discipline { Name = "copper blades", Apprentices = 1, HoursPerWeek = 1m })).Message);
        Assert.Contains("R8", Assert.Throws<BusinessRuleException>(() => Academy.Venues.Add(new Venue { Name = "copper arena", Capacity = 1 })).Message);
    }

    // Une fiche peut garder son nom, mais ne peut reprendre celui d’une autre.
    [Fact]
    public void UpdatingCatalogNameExcludesItselfButChecksOtherNames()
    {
        var mentor = Academy.Mentors.GetById(1)!;
        Academy.Mentors.Update(mentor);
        mentor.Name = "BRAM ASH";
        Assert.Contains("R8", Assert.Throws<BusinessRuleException>(() => Academy.Mentors.Update(mentor)).Message);
        Assert.Equal("Elara Flint", Academy.Mentors.GetById(1)!.Name);
    }

    // Après une suppression, le prochain identifiant est calculé à partir du maximum encore
    // présent.
    [Fact]
    public void AddingAfterADeletionUsesMaximumIdentifierPlusOne()
    {
        Academy.Mentors.Delete(1);
        Academy.Mentors.Add(new Mentor { Name = "Nora Reed", Level = 1, MaxEndurance = 1m });
        Assert.Equal(3, Academy.Mentors.GetAll()[1].Id);
    }

    // Une mise à jour doit signaler que l’identifiant demandé est introuvable.
    [Fact]
    public void UpdatingMissingEntityThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => Academy.Mentors.Update(new Mentor { Id = 999, Name = "Missing", Level = 1, MaxEndurance = 1m }));
    }
}
