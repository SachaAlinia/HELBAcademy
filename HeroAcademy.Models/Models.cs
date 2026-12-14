// Models / Models.cs
// Définit les objets manipulés par les fenêtres, les services et les dépôts. Les identifiants
// relient les séances aux catalogues.

namespace HeroAcademy.Models;

// Ces énumérations limitent les choix possibles pour les propriétés des modèles.
public enum HeroClass { Warrior, Mage, Ranger, Cleric }
public enum VenueType { Arena, Library, Forest, Forge, Sanctuary }
public enum WeekDay { Monday, Tuesday, Wednesday, Thursday, Friday }
public enum TrainingStatus { Planned, Cancelled }

// Un identifiant commun permet de retrouver un objet, même après modification de son nom.
public abstract class Entity
{
    public int Id { get; set; }
}

// L’endurance maximale sert de plafond aux heures d’enseignement du mentor.
public sealed class Mentor : Entity
{
    public string Name { get; set; } = "";
    public string Nickname { get; set; } = "";
    public HeroClass HeroClass { get; set; }
    public int Level { get; set; } = 1;
    public decimal MaxEndurance { get; set; } = 10;
    public string ClassText { get { return DisplayNames.Of(HeroClass); } }
    public override string ToString() { return Name; }
}

// Le nombre d’apprentis et le type de lieu requis contraignent le choix du lieu de séance.
public sealed class Discipline : Entity
{
    public string Name { get; set; } = "";
    public HeroClass HeroClass { get; set; }
    public int Apprentices { get; set; } = 1;
    public VenueType RequiredVenue { get; set; }
    public decimal HoursPerWeek { get; set; } = 1;
    public string ClassText { get { return DisplayNames.Of(HeroClass); } }
    public string RequiredVenueText { get { return DisplayNames.Of(RequiredVenue); } }
    public override string ToString() { return Name; }
}

// La capacité du lieu est comparée à l’effectif de la discipline lors de la planification.
public sealed class Venue : Entity
{
    public string Name { get; set; } = "";
    public VenueType Type { get; set; }
    public int Capacity { get; set; } = 1;
    public string TypeText { get { return DisplayNames.Of(Type); } }
    public override string ToString() { return Name; }
}

// Les trois identifiants référencent des éléments des catalogues. Le jour et les heures placent
// la séance dans la semaine.
public sealed class Training : Entity
{
    public int DisciplineId { get; set; }
    public int MentorId { get; set; }
    public int VenueId { get; set; }
    public WeekDay WeekDay { get; set; }
    public TimeOnly StartTime { get; set; } = new TimeOnly(8, 0);
    public TimeOnly EndTime { get; set; } = new TimeOnly(9, 0);
    public TrainingStatus Status { get; set; }
    public string CancellationReason { get; set; } = "";
    // La durée est calculée à partir des heures de début et de fin. Elle alimente notamment les
    // totaux hebdomadaires.
    public decimal DurationHours { get { return (EndTime.Ticks - StartTime.Ticks) / (decimal)TimeSpan.TicksPerHour; } }
    public bool IsCancelled { get { return Status == TrainingStatus.Cancelled; } }
}

// Les écrans passent par ces méthodes pour obtenir le texte associé à une valeur d’énumération.
public static class DisplayNames
{
    public static string Of(HeroClass value) { return value.ToString(); }
    public static string Of(VenueType value) { return value.ToString(); }
    public static string Of(WeekDay value) { return value.ToString(); }
    public static string Of(TrainingStatus value) { return value.ToString(); }
}
