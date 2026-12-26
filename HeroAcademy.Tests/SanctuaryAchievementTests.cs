using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

// Le haut fait du sanctuaire cumule plusieurs disciplines de Clerc.
public sealed class SanctuaryAchievementTests : AcademyTestBase
{
    [Fact]
    public void SanctuaryRequiresTenPlannedClericHoursAcrossDisciplines()
    {
        var mentor = new Mentor
        {
            Name = "Iris Dawn",
            HeroClass = HeroClass.Cleric,
            Level = 20,
            MaxEndurance = 20m
        };
        var venue = new Venue
        {
            Name = "Dawn Sanctuary",
            Type = VenueType.Sanctuary,
            Capacity = 20
        };
        var healing = new Discipline
        {
            Name = "Healing",
            HeroClass = HeroClass.Cleric,
            RequiredVenue = VenueType.Sanctuary,
            HoursPerWeek = 10m
        };
        var blessing = new Discipline
        {
            Name = "Blessing",
            HeroClass = HeroClass.Cleric,
            RequiredVenue = VenueType.Sanctuary,
            HoursPerWeek = 1m
        };
        Academy.Mentors.Add(mentor);
        Academy.Venues.Add(venue);
        Academy.Disciplines.Add(healing);
        Academy.Disciplines.Add(blessing);

        // La première séance est celle d'un Guerrier. Seules les 9,5 h de soins comptent ici.
        Schedule(Session());
        Schedule(Session("08:00", "17:30", mentor.Id, venue.Id, healing.Id, WeekDay.Tuesday));
        Assert.False(SanctuaryUnlocked(Academy.Dashboard.GetSnapshot()));

        int finalSession = Schedule(Session("08:00", "08:30", mentor.Id, venue.Id, blessing.Id, WeekDay.Friday));
        DashboardSnapshot unlocked = Academy.Dashboard.GetSnapshot();
        Assert.True(SanctuaryUnlocked(unlocked));
        Assert.Equal(unlocked.Prestige, Academy.Dashboard.Prestige());

        Academy.Trainings.Cancel(finalSession, "Mentor unavailable");
        DashboardSnapshot cancelled = Academy.Dashboard.GetSnapshot();
        Assert.False(SanctuaryUnlocked(cancelled));
        // L'annulation retire à la fois 5 points pour la demi-heure et 250 pour l'objectif.
        Assert.Equal(255m, unlocked.Prestige - cancelled.Prestige);
    }

    private static bool SanctuaryUnlocked(DashboardSnapshot snapshot)
    {
        foreach (Achievement achievement in snapshot.Achievements)
        {
            if (achievement.Title == "Master of the Sanctuary")
            {
                return achievement.Unlocked;
            }
        }
        throw new InvalidOperationException("The Sanctuary achievement is missing.");
    }
}
