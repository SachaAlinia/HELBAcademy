using HeroAcademy.DataAccess;
using HeroAcademy.Models;
namespace HeroAcademy.BusinessLogic;

public sealed class Achievement
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public bool Unlocked { get; set; }
}
public sealed class MentorUsage
{
    public int MentorId { get; set; }
    public string Name { get; set; } = "";
    public HeroClass HeroClass { get; set; }
    public decimal Hours { get; set; }
    public decimal Maximum { get; set; }
    public decimal Percentage { get { return Maximum > 0 ? Hours / Maximum * 100 : 0; } }
}
public sealed class VenueUsage
{
    public int VenueId { get; set; }
    public string Name { get; set; } = "";
    public decimal Hours { get; set; }
    public decimal Maximum { get; set; } = Timetable.OpeningHoursPerWeek;
    public decimal Percentage { get { return Hours / Maximum * 100; } }
}
public sealed class DisciplineProgress
{
    public int DisciplineId { get; set; }
    public string Name { get; set; } = "";
    public HeroClass HeroClass { get; set; }
    public decimal Hours { get; set; }
    public decimal Maximum { get; set; }
    public decimal RemainingHours { get { return Math.Max(0, Maximum - Hours); } }
}
public sealed class GuildStatistics
{
    public decimal Prestige { get; set; }
    public decimal PlannedHours { get; set; }
    public int PlannedTrainings { get; set; }
    public int UnlockedAchievements { get; set; }
    public List<Achievement> Achievements { get; set; } = new List<Achievement>();
    public List<MentorUsage> Mentors { get; set; } = new List<MentorUsage>();
    public List<VenueUsage> Venues { get; set; } = new List<VenueUsage>();
    public List<DisciplineProgress> IncompleteDisciplines { get; set; } = new List<DisciplineProgress>();
}

public sealed class StatisticsService
{
    private readonly DataStore _store;
    public StatisticsService(DataStore store) { _store = store; }
    public GuildStatistics GetSnapshot()
    {
        var stats = new GuildStatistics();
        List<Training> trainings = _store.Trainings.GetAll();
        List<Discipline> disciplines = _store.Disciplines.GetAll();
        List<Venue> venues = _store.Venues.GetAll();
        foreach (Training training in trainings)
        {
            if (training.IsCancelled) continue;
            stats.PlannedTrainings++;
            stats.PlannedHours += training.DurationHours;
        }
        bool rested = true;
        foreach (Mentor mentor in _store.Mentors.GetAll())
        {
            decimal hours = 0;
            foreach (Training training in trainings) if (!training.IsCancelled && training.MentorId == mentor.Id) hours += training.DurationHours;
            stats.Mentors.Add(new MentorUsage { MentorId = mentor.Id, Name = mentor.Name, HeroClass = mentor.HeroClass, Hours = hours, Maximum = mentor.MaxEndurance });
            if (hours > mentor.MaxEndurance * 0.8m) rested = false;
        }
        // Empty catalogues do not unlock completion/usage achievements. Rested mentors
        // is deliberately true with no training, as specified for the initial prestige.
        bool allVenuesUsed = venues.Count > 0;
        foreach (Venue venue in venues)
        {
            decimal hours = 0;
            bool used = false;
            foreach (Training training in trainings)
            {
                if (training.IsCancelled || training.VenueId != venue.Id) continue;
                hours += training.DurationHours;
                used = true;
            }
            if (!used) allVenuesUsed = false;
            stats.Venues.Add(new VenueUsage { VenueId = venue.Id, Name = venue.Name, Hours = hours });
        }
        foreach (Discipline discipline in disciplines)
        {
            decimal hours = 0;
            foreach (Training training in trainings) if (!training.IsCancelled && training.DisciplineId == discipline.Id) hours += training.DurationHours;
            if (hours < discipline.HoursPerWeek) stats.IncompleteDisciplines.Add(new DisciplineProgress { DisciplineId = discipline.Id, Name = discipline.Name, HeroClass = discipline.HeroClass, Hours = hours, Maximum = discipline.HoursPerWeek });
        }
        stats.Achievements.Add(new Achievement { Title = "Complete grimoire", Description = "Fill every discipline's weekly training hours.", Unlocked = disciplines.Count > 0 && stats.IncompleteDisciplines.Count == 0 });
        stats.Achievements.Add(new Achievement { Title = "Rested mentors", Description = "Keep every mentor at 80% endurance or below.", Unlocked = rested });
        stats.Achievements.Add(new Achievement { Title = "Every venue serves", Description = "Plan at least one training session in every venue.", Unlocked = allVenuesUsed });
        stats.Achievements.Add(new Achievement { Title = "Thriving academy", Description = "Plan at least 25 training sessions.", Unlocked = stats.PlannedTrainings >= 25 });
        foreach (Achievement achievement in stats.Achievements) if (achievement.Unlocked) stats.UnlockedAchievements++;
        stats.Prestige = 10 * stats.PlannedHours + 250 * stats.UnlockedAchievements;
        return stats;
    }
}
