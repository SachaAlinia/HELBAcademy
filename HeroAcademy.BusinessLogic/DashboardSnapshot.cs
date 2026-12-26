namespace HeroAcademy.BusinessLogic;

// Une carte annonce l'objectif et indique si la guilde l'a atteint.
public sealed class Achievement
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public bool Unlocked { get; set; }
}

// Une jauge montre Value heures sur Maximum, par exemple 6 h sur 10 h d'endurance.
public sealed class Measure
{
    public string Name { get; set; } = "";
    public decimal Value { get; set; }
    public decimal Maximum { get; set; }
}

// Le menu et la fenêtre de guilde utilisent le même bilan de la semaine.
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
