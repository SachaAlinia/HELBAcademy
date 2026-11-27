using HeroAcademy.Models;
namespace HeroAcademy.BusinessLogic;

public static class Timetable
{
    public static readonly TimeOnly Start = new TimeOnly(8, 0);
    public static readonly TimeOnly End = new TimeOnly(18, 0);
    public const int SlotMinutes = 30;
    public const decimal OpeningHoursPerWeek = 50m;

    public static List<TimeOnly> Hours()
    {
        var hours = new List<TimeOnly>();
        for (TimeOnly hour = Start; hour <= End; hour = hour.AddMinutes(SlotMinutes)) hours.Add(hour);
        return hours;
    }
    public static bool Overlap(TimeOnly start1, TimeOnly end1, TimeOnly start2, TimeOnly end2)
    {
        return start1 < end2 && start2 < end1;
    }
    public static bool Overlap(Training first, Training second)
    {
        return first.WeekDay == second.WeekDay && Overlap(first.StartTime, first.EndTime, second.StartTime, second.EndTime);
    }
    internal static bool IsSlot(TimeOnly hour) { return hour.Ticks % TimeSpan.FromMinutes(SlotMinutes).Ticks == 0; }
}
