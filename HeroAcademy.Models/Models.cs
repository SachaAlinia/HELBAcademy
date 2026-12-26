namespace HeroAcademy.Models;

// Les valeurs restent dans cet ordre. Les listes déroulantes utilisent leur position
// et la première colonne du calendrier correspond à Monday (indice 0).
public enum HeroClass { Warrior, Mage, Ranger, Cleric }
public enum VenueType { Arena, Library, Forest, Forge, Sanctuary }
public enum WeekDay { Monday, Tuesday, Wednesday, Thursday, Friday }
public enum TrainingStatus { Planned, Cancelled }

// Avant le premier enregistrement, Id vaut 0. Le dépôt lui donne un identifiant positif.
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

    // La grille lit ClassText. Une liste déroulante appelle ToString() sur le mentor.
    public string ClassText
    {
        get { return DisplayNames.Of(HeroClass); }
    }

    public override string ToString()
    {
        return Name;
    }
}

// Le nombre d’apprentis et le type de lieu requis contraignent le choix du lieu de séance.
public sealed class Discipline : Entity
{
    public string Name { get; set; } = "";
    public HeroClass HeroClass { get; set; }
    public int Apprentices { get; set; } = 1;
    public VenueType RequiredVenue { get; set; }
    public decimal HoursPerWeek { get; set; } = 1;

    public string ClassText
    {
        get { return DisplayNames.Of(HeroClass); }
    }

    public string RequiredVenueText
    {
        get { return DisplayNames.Of(RequiredVenue); }
    }

    public override string ToString()
    {
        return Name;
    }
}

// La capacité du lieu est comparée à l’effectif de la discipline lors de la planification.
public sealed class Venue : Entity
{
    public string Name { get; set; } = "";
    public VenueType Type { get; set; }
    public int Capacity { get; set; } = 1;

    public string TypeText
    {
        get { return DisplayNames.Of(Type); }
    }

    public override string ToString()
    {
        return Name;
    }
}
