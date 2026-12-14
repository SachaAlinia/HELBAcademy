using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

public sealed class TrainingClassTests : AcademyTestBase
{
    [Fact]
    public void SchedulingRequiresTheMentorAndDisciplineToMatch()
    {
        var mentor = Academy.Mentors.GetById(2)!;
        mentor.HeroClass = HeroClass.Mage;
        Academy.Mentors.Update(mentor);

        Assert.Contains("R11", Assert.Throws<BusinessRuleException>(ScheduleWithMage).Message);
        Assert.Empty(Academy.Trainings.GetAll());

        void ScheduleWithMage() { Academy.Trainings.Schedule(Session(mentor: mentor.Id)); }
    }

    [Fact]
    public void EditingCannotSwapAnActiveSessionToAnIncompatibleMentor()
    {
        int id = Schedule(Session());
        var mentor = Academy.Mentors.GetById(2)!;
        mentor.HeroClass = HeroClass.Mage;
        Academy.Mentors.Update(mentor);
        var edited = Academy.Trainings.GetById(id)!;
        edited.MentorId = mentor.Id;

        Assert.Contains("R11", Assert.Throws<BusinessRuleException>(UpdateSession).Message);
        Assert.Equal(1, Academy.Trainings.GetById(id)!.MentorId);

        void UpdateSession() { Academy.Trainings.Update(edited); }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CatalogClassChangesMayInvalidateCancelledButNotActiveSessions(bool changeMentor)
    {
        int id = Schedule(Session());
        Assert.Contains("R11", Assert.Throws<BusinessRuleException>(ChangeClass).Message);
        Assert.Equal(HeroClass.Warrior, Academy.Mentors.GetById(1)!.HeroClass);
        Assert.Equal(HeroClass.Warrior, Academy.Disciplines.GetById(1)!.HeroClass);

        Academy.Trainings.Cancel(id, "Maintenance.");
        ChangeClass();
        Assert.Contains("R11", Assert.Throws<BusinessRuleException>(ReactivateSession).Message);
        Assert.True(Academy.Trainings.GetById(id)!.IsCancelled);

        void ChangeClass()
        {
            if (changeMentor)
            {
                var mentor = Academy.Mentors.GetById(1)!;
                mentor.HeroClass = HeroClass.Mage;
                Academy.Mentors.Update(mentor);
            }
            else
            {
                var discipline = Academy.Disciplines.GetById(1)!;
                discipline.HeroClass = HeroClass.Mage;
                Academy.Disciplines.Update(discipline);
            }
        }

        void ReactivateSession() { Academy.Trainings.Reactivate(id); }
    }
}
