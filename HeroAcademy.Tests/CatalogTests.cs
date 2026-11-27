using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

public sealed class CatalogTests : AcademyTestBase
{
    [Fact]
    public void MentorNamesAreUniqueIgnoringCase()
    {
        var error = Assert.Throws<BusinessRuleException>(() => Academy.Mentors.Add(new Mentor { Name = "elara flint", Level = 1, MaxEndurance = 1m }));
        Assert.Contains("R8", error.Message);
    }

    [Fact]
    public void DisciplineAndVenueNamesAreUniqueIgnoringCase()
    {
        Assert.Contains("R8", Assert.Throws<BusinessRuleException>(() => Academy.Disciplines.Add(new Discipline { Name = "copper blades", Apprentices = 1, HoursPerWeek = 1m })).Message);
        Assert.Contains("R8", Assert.Throws<BusinessRuleException>(() => Academy.Venues.Add(new Venue { Name = "copper arena", Capacity = 1 })).Message);
    }

    [Fact]
    public void UpdatingCatalogNameExcludesItselfButChecksOtherNames()
    {
        var mentor = Academy.Mentors.GetById(1)!;
        Academy.Mentors.Update(mentor);
        mentor.Name = "BRAM ASH";
        Assert.Contains("R8", Assert.Throws<BusinessRuleException>(() => Academy.Mentors.Update(mentor)).Message);
        Assert.Equal("Elara Flint", Academy.Mentors.GetById(1)!.Name);
    }

    [Fact]
    public void AddingAfterADeletionUsesMaximumIdentifierPlusOne()
    {
        Academy.Mentors.Delete(1);
        Academy.Mentors.Add(new Mentor { Name = "Nora Reed", Level = 1, MaxEndurance = 1m });
        Assert.Equal(3, Academy.Mentors.GetAll()[1].Id);
    }

    [Fact]
    public void UpdatingMissingEntityThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => Academy.Mentors.Update(new Mentor { Id = 999, Name = "Missing", Level = 1, MaxEndurance = 1m }));
    }
}
