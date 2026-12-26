using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

// F6. Les statistiques sont recalculées à partir des séances actuelles.
public sealed class DashboardService
{
    private readonly DataStore _store;

    public DashboardService(DataStore store)
    {
        _store = store;
    }

    public decimal Prestige()
    {
        return GetSnapshot().Prestige;
    }

    public List<Achievement> Achievements()
    {
        return GetSnapshot().Achievements;
    }

    public DashboardSnapshot GetSnapshot()
    {
        // On lit les séances une seule fois pour que toutes les jauges décrivent la même semaine.
        List<Training> sessions = _store.Trainings.GetAll();
        List<Discipline> disciplines = _store.Disciplines.GetAll();
        var stats = new DashboardSnapshot();

        foreach (Training session in sessions)
        {
            if (!session.IsCancelled)
            {
                stats.PlannedTrainings++;
                stats.PlannedHours += session.DurationHours;
            }
        }

        stats.Mentors = MentorEndurance(sessions);
        stats.Venues = VenueOccupancy(sessions);
        stats.IncompleteDisciplines = IncompleteDisciplines(disciplines, sessions);
        AddAchievements(stats, disciplines, sessions);

        // Exemple des données fournies. 45 heures et 2 hauts faits donnent 950 points.
        stats.Prestige = 10 * stats.PlannedHours + 250 * stats.UnlockedAchievements;
        return stats;
    }

    // Compare les heures planifiées de chaque mentor à son endurance maximale.
    public List<Measure> MentorEndurance()
    {
        return MentorEndurance(_store.Trainings.GetAll());
    }

    private List<Measure> MentorEndurance(List<Training> sessions)
    {
        var measures = new List<Measure>();
        foreach (Mentor mentor in _store.Mentors.GetAll())
        {
            measures.Add(new Measure
            {
                Name = mentor.Name,
                Value = Timetable.PlannedHours(sessions, CalendarScope.Mentor, mentor.Id),
                Maximum = mentor.MaxEndurance
            });
        }
        return measures;
    }

    // Rapporte les heures réservées de chaque lieu aux cinquante heures d’ouverture hebdomadaires.
    public List<Measure> VenueOccupancy()
    {
        return VenueOccupancy(_store.Trainings.GetAll());
    }

    private List<Measure> VenueOccupancy(List<Training> sessions)
    {
        var measures = new List<Measure>();
        foreach (Venue venue in _store.Venues.GetAll())
        {
            measures.Add(new Measure
            {
                Name = venue.Name,
                Value = Timetable.PlannedHours(sessions, CalendarScope.Venue, venue.Id),
                Maximum = Timetable.OpeningHoursPerWeek
            });
        }
        return measures;
    }

    // Retient les disciplines pour lesquelles il reste des heures à planifier.
    public List<Measure> IncompleteDisciplines()
    {
        return IncompleteDisciplines(_store.Disciplines.GetAll(), _store.Trainings.GetAll());
    }

    private static List<Measure> IncompleteDisciplines(List<Discipline> disciplines, List<Training> sessions)
    {
        var measures = new List<Measure>();
        foreach (Discipline discipline in disciplines)
        {
            decimal hours = Timetable.PlannedHours(sessions, CalendarScope.Discipline, discipline.Id);
            if (hours < discipline.HoursPerWeek)
            {
                measures.Add(new Measure
                {
                    Name = discipline.Name,
                    Value = hours,
                    Maximum = discipline.HoursPerWeek
                });
            }
        }
        return measures;
    }

    private static void AddAchievements(DashboardSnapshot stats, List<Discipline> disciplines, List<Training> sessions)
    {
        // Sans séance, les mentors sont reposés. La limite de 80 % est incluse.
        bool rested = true;
        foreach (Measure mentor in stats.Mentors)
        {
            if (mentor.Value > mentor.Maximum * 0.8m)
            {
                rested = false;
                break;
            }
        }

        // Il faut au moins un lieu et une discipline pour leurs objectifs respectifs.
        bool allVenuesUsed = stats.Venues.Count > 0;
        foreach (Measure venue in stats.Venues)
        {
            if (venue.Value == 0)
            {
                allVenuesUsed = false;
                break;
            }
        }
        bool grimoireComplete = disciplines.Count > 0 && stats.IncompleteDisciplines.Count == 0;

        // Le bonus additionne les heures de toutes les disciplines de Clerc.
        decimal clericHours = 0;
        foreach (Discipline discipline in disciplines)
        {
            if (discipline.HeroClass == HeroClass.Cleric)
            {
                clericHours += Timetable.PlannedHours(sessions, CalendarScope.Discipline, discipline.Id);
            }
        }

        AddAchievement(stats, "Complete grimoire",
            "Fill every discipline's weekly training hours.", grimoireComplete);
        AddAchievement(stats, "Rested mentors",
            "Keep every mentor at 80% endurance or below.", rested);
        AddAchievement(stats, "Every venue serves",
            "Plan at least one training session in every venue.", allVenuesUsed);
        AddAchievement(stats, "Thriving academy",
            "Plan at least 25 training sessions.", stats.PlannedTrainings >= 25);
        AddAchievement(stats, "Master of the Sanctuary",
            "Plan at least 10 hours across Cleric disciplines.", clericHours >= 10m);
    }

    private static void AddAchievement(DashboardSnapshot stats, string title, string description, bool unlocked)
    {
        stats.Achievements.Add(new Achievement
        {
            Title = title,
            Description = description,
            Unlocked = unlocked
        });
        if (unlocked)
        {
            stats.UnlockedAchievements++;
        }
    }
}
