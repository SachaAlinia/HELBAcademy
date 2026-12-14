// BusinessLogic / DashboardService.cs
// Transforme le planning en bilan de guilde : heures, occupation, hauts faits et prestige.

using HeroAcademy.DataAccess;
using HeroAcademy.Models;
namespace HeroAcademy.BusinessLogic;

public sealed class Achievement
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public bool Unlocked { get; set; }
}

public sealed class Measure
{
    public string Name { get; set; } = "";
    public decimal Value { get; set; }
    public decimal Maximum { get; set; }
}

public sealed class DashboardSnapshot
{
    public decimal Prestige { get; set; }
    public decimal PlannedHours { get; set; }
    public int PlannedTrainings { get; set; }
    public int UnlockedAchievements { get; set; }
    public List<Achievement> Achievements { get; set; } = new List<Achievement>();
    public List<Measure> Mentors { get; set; } = new List<Measure>();
    public List<Measure> Venues { get; set; } = new List<Measure>();
    public List<Measure> IncompleteDisciplines { get; set; } = new List<Measure>();
}

public sealed class DashboardService
{
    private readonly DataStore _store;
    public DashboardService(DataStore store) { _store = store; }

    // Compare les heures planifiées de chaque mentor à son endurance maximale.
    public List<Measure> MentorEndurance()
    {
        var measures = new List<Measure>();
        foreach (Mentor mentor in _store.Mentors.GetAll())
            measures.Add(new Measure { Name = mentor.Name, Value = CatalogRules.Hours(_store, mentor.Id, "mentor"), Maximum = mentor.MaxEndurance });
        return measures;
    }

    // Rapporte les heures réservées de chaque lieu aux cinquante heures d’ouverture
    // hebdomadaires.
    public List<Measure> VenueOccupancy()
    {
        var measures = new List<Measure>();
        foreach (Venue venue in _store.Venues.GetAll())
            measures.Add(new Measure { Name = venue.Name, Value = CatalogRules.Hours(_store, venue.Id, "venue"), Maximum = Timetable.OpeningHoursPerWeek });
        return measures;
    }

    // Retient les disciplines pour lesquelles il reste des heures à planifier.
    public List<Measure> IncompleteDisciplines()
    {
        var measures = new List<Measure>();
        foreach (Discipline discipline in _store.Disciplines.GetAll())
        {
            decimal hours = CatalogRules.Hours(_store, discipline.Id, "discipline");
            if (hours < discipline.HoursPerWeek)
                measures.Add(new Measure { Name = discipline.Name, Value = hours, Maximum = discipline.HoursPerWeek });
        }
        return measures;
    }

    public List<Achievement> Achievements()
    {
        List<Measure> mentors = MentorEndurance();
        List<Measure> venues = VenueOccupancy();
        return EvaluateAchievements(mentors, venues, IncompleteDisciplines(), PlannedTrainings());
    }

    public decimal Prestige()
    {
        decimal hours = 0;
        foreach (Training training in _store.Trainings.GetAll())
            if (!training.IsCancelled) hours += training.DurationHours;
        return CalculatePrestige(hours, Achievements());
    }

    // Rassemble les mesures et les hauts faits dans un seul objet pour la fenêtre de la guilde.
    public DashboardSnapshot GetSnapshot()
    {
        var stats = new DashboardSnapshot();
        foreach (Training training in _store.Trainings.GetAll())
        {
            if (training.IsCancelled) continue;
            stats.PlannedTrainings++;
            stats.PlannedHours += training.DurationHours;
        }
        stats.Mentors = MentorEndurance();
        stats.Venues = VenueOccupancy();
        stats.IncompleteDisciplines = IncompleteDisciplines();
        stats.Achievements = EvaluateAchievements(stats.Mentors, stats.Venues, stats.IncompleteDisciplines, stats.PlannedTrainings);
        foreach (Achievement achievement in stats.Achievements)
            if (achievement.Unlocked) stats.UnlockedAchievements++;
        stats.Prestige = CalculatePrestige(stats.PlannedHours, stats.Achievements);
        return stats;
    }

    private int PlannedTrainings()
    {
        int count = 0;
        foreach (Training training in _store.Trainings.GetAll())
            if (!training.IsCancelled) count++;
        return count;
    }

    // Vérifie les cinq objectifs de la guilde à partir des disciplines, de l’endurance, des
    // lieux et du nombre de séances.
    private List<Achievement> EvaluateAchievements(List<Measure> mentors, List<Measure> venues, List<Measure> incompleteDisciplines, int plannedTrainings)
    {
        // Empty catalogues do not unlock completion/usage achievements. Rested mentors
        // is deliberately true with no training, as specified for the initial prestige.
        bool rested = true;
        foreach (Measure mentor in mentors)
            if (mentor.Value > mentor.Maximum * 0.8m) rested = false;
        bool allVenuesUsed = venues.Count > 0;
        foreach (Measure venue in venues)
            if (venue.Value == 0) allVenuesUsed = false;
        List<Discipline> disciplines = _store.Disciplines.GetAll();
        decimal clericHours = 0;
        foreach (Discipline discipline in disciplines)
            if (discipline.HeroClass == HeroClass.Cleric)
                clericHours += CatalogRules.Hours(_store, discipline.Id, "discipline");
        return new List<Achievement>
        {
            new Achievement { Title = "Complete grimoire", Description = "Fill every discipline's weekly training hours.", Unlocked = disciplines.Count > 0 && incompleteDisciplines.Count == 0 },
            new Achievement { Title = "Rested mentors", Description = "Keep every mentor at 80% endurance or below.", Unlocked = rested },
            new Achievement { Title = "Every venue serves", Description = "Plan at least one training session in every venue.", Unlocked = allVenuesUsed },
            new Achievement { Title = "Thriving academy", Description = "Plan at least 25 training sessions.", Unlocked = plannedTrainings >= 25 },
            new Achievement { Title = "Master of the Sanctuary", Description = "Plan at least 10 hours across Cleric disciplines.", Unlocked = clericHours >= 10m }
        };
    }

    // Chaque heure planifiée vaut dix points et chaque haut fait obtenu en ajoute deux cent
    // cinquante.
    private static decimal CalculatePrestige(decimal hours, List<Achievement> achievements)
    {
        decimal prestige = 10 * hours;
        foreach (Achievement achievement in achievements)
            if (achievement.Unlocked) prestige += 250;
        return prestige;
    }
}
