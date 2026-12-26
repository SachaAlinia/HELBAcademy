using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

// R11 concerne la classe du mentor et celle de la discipline, même après une modification.
public sealed class TrainingClassTests : AcademyTestBase
{
    [Fact]
    public void SchedulingRequiresTheMentorAndDisciplineToMatch()
    {
        Mentor mentor = GetMentor(2);
        mentor.HeroClass = HeroClass.Mage;
        Academy.Mentors.Update(mentor);

        AssertScheduleRejected(Session(mentor: mentor.Id), "R11:");
        Assert.Empty(Academy.Trainings.GetAll());
    }

    [Fact]
    public void EditingCannotSwapAnActiveSessionToAnIncompatibleMentor()
    {
        int id = Schedule(Session());
        Mentor mentor = GetMentor(2);
        mentor.HeroClass = HeroClass.Mage;
        Academy.Mentors.Update(mentor);
        Training edited = GetTraining(id);
        edited.MentorId = mentor.Id;

        try
        {
            Academy.Trainings.Update(edited);
            Assert.Fail("An incompatible mentor should be rejected.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R11:", error.Message);
        }
        Assert.Equal(1, GetTraining(id).MentorId);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CatalogClassChangesMayInvalidateCancelledButNotActiveSessions(bool changeMentor)
    {
        int id = Schedule(Session());
        try
        {
            ChangeClass(changeMentor);
            Assert.Fail("An active training session still needs this class.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R11:", error.Message);
        }
        Assert.Equal(HeroClass.Warrior, GetMentor(1).HeroClass);
        Assert.Equal(HeroClass.Warrior, GetDiscipline(1).HeroClass);

        // Le changement devient possible après annulation. Réactiver doit alors échouer.
        Academy.Trainings.Cancel(id, "Maintenance.");
        ChangeClass(changeMentor);
        try
        {
            Academy.Trainings.Reactivate(id);
            Assert.Fail("The session has become incompatible.");
        }
        catch (BusinessRuleException error)
        {
            Assert.Contains("R11:", error.Message);
        }
        Assert.True(GetTraining(id).IsCancelled);
    }

    private void ChangeClass(bool changeMentor)
    {
        if (changeMentor)
        {
            Mentor mentor = GetMentor(1);
            mentor.HeroClass = HeroClass.Mage;
            Academy.Mentors.Update(mentor);
        }
        else
        {
            Discipline discipline = GetDiscipline(1);
            discipline.HeroClass = HeroClass.Mage;
            Academy.Disciplines.Update(discipline);
        }
    }
}
