namespace HeroAcademy.Models;

public enum HeroClass { Warrior, Mage, Ranger, Cleric }
public enum VenueType { Arena, Library, Forest, Forge, Sanctuary }
public enum WeekDay { Monday, Tuesday, Wednesday, Thursday, Friday }
public enum TrainingStatus { Planned, Cancelled }

public abstract class Entity
{
    public int Id { get; set; }
}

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

public sealed class Venue : Entity
{
    public string Name { get; set; } = "";
    public VenueType Type { get; set; }
    public int Capacity { get; set; } = 1;
    public string TypeText { get { return DisplayNames.Of(Type); } }
    public override string ToString() { return Name; }
}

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
    public decimal DurationHours { get { return (EndTime.Ticks - StartTime.Ticks) / (decimal)TimeSpan.TicksPerHour; } }
    public bool IsCancelled { get { return Status == TrainingStatus.Cancelled; } }
}

public static class DisplayNames
{
    public static string Of(HeroClass value) { return value.ToString(); }
    public static string Of(VenueType value) { return value.ToString(); }
    public static string Of(WeekDay value) { return value.ToString(); }
    public static string Of(TrainingStatus value) { return value.ToString(); }
}
