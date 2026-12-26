using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

// Le filtre de la fiche écarte les lieux trop petits, incompatibles ou occupés.
public sealed class VenueAvailabilityTests : AcademyTestBase
{
    [Fact]
    public void FindsCompatibleVenuesWhenTheTimeRangeIsIncomplete()
    {
        Academy.Venues.Add(new Venue { Name = "Practice Ring", Type = VenueType.Arena, Capacity = 19 });
        Discipline discipline = GetDiscipline(1);

        // Tant que la fin n'est pas choisie, seules la capacité et la catégorie comptent.
        var venues = Academy.VenueAvailability.GetAvailable(discipline, WeekDay.Monday, new TimeOnly(10, 0), null);

        Assert.Equal(2, venues.Count);
        Assert.Equal(1, venues[0].Id);
        Assert.Equal(2, venues[1].Id);
    }

    [Fact]
    public void ExcludesOverlappingBookingsButAllowsAdjacentSlotsAndOtherDays()
    {
        Schedule(Session());
        Discipline discipline = GetDiscipline(1);

        var service = Academy.VenueAvailability;
        TimeOnly start = new TimeOnly(11, 0);
        TimeOnly end = new TimeOnly(13, 0);

        Venue freeVenue = Assert.Single(service.GetAvailable(discipline, WeekDay.Monday, start, end));
        Assert.Equal(2, freeVenue.Id);

        var adjacent = service.GetAvailable(discipline, WeekDay.Monday, new TimeOnly(12, 0), end);
        var nextDay = service.GetAvailable(discipline, WeekDay.Tuesday, start, end);
        Assert.Equal(2, adjacent.Count);
        Assert.Equal(2, nextDay.Count);
    }

    [Fact]
    public void KeepsTheEditedVenueAndIgnoresCancelledBookings()
    {
        int editingId = Schedule(Session());
        int cancelledId = Schedule(Session(mentor: 2, venue: 2));
        Academy.Trainings.Cancel(cancelledId, "No longer needed.");
        Discipline discipline = GetDiscipline(1);

        List<Venue> venues = Academy.VenueAvailability.GetAvailable(discipline, WeekDay.Monday,
            new TimeOnly(10, 0), new TimeOnly(12, 0), editingId);

        Assert.Equal(2, venues.Count);
        Assert.Equal(1, venues[0].Id);
        Assert.Equal(2, venues[1].Id);
    }
}
