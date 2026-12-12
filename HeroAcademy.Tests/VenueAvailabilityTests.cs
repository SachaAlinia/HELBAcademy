using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

public sealed class VenueAvailabilityTests : AcademyTestBase
{
    private VenueAvailabilityService Availability => new(Academy.Venues, Academy.Trainings);

    [Fact]
    public void FindsCompatibleVenuesWhenTheTimeRangeIsIncomplete()
    {
        Academy.Venues.Add(new Venue { Name = "Practice Ring", Type = VenueType.Arena, Capacity = 19 });
        Discipline? discipline = Academy.Disciplines.GetById(1);

        List<Venue> venues = Availability.GetAvailable(discipline, WeekDay.Monday, new TimeOnly(10, 0), null);

        Assert.Equal(2, venues.Count);
        Assert.Equal(1, venues[0].Id);
        Assert.Equal(2, venues[1].Id);
    }

    [Fact]
    public void ExcludesOverlappingBookingsButAllowsAdjacentSlotsAndOtherDays()
    {
        Schedule(Session());
        Discipline? discipline = Academy.Disciplines.GetById(1);

        Venue freeVenue = Assert.Single(Availability.GetAvailable(discipline, WeekDay.Monday,
            new TimeOnly(11, 0), new TimeOnly(13, 0)));
        Assert.Equal(2, freeVenue.Id);
        Assert.Equal(2, Availability.GetAvailable(discipline, WeekDay.Monday,
            new TimeOnly(12, 0), new TimeOnly(13, 0)).Count);
        Assert.Equal(2, Availability.GetAvailable(discipline, WeekDay.Tuesday,
            new TimeOnly(11, 0), new TimeOnly(13, 0)).Count);
    }

    [Fact]
    public void KeepsTheEditedVenueAndIgnoresCancelledBookings()
    {
        int editingId = Schedule(Session());
        int cancelledId = Schedule(Session(mentor: 2, venue: 2));
        Academy.Trainings.Cancel(cancelledId, "No longer needed.");
        Discipline? discipline = Academy.Disciplines.GetById(1);

        List<Venue> venues = Availability.GetAvailable(discipline, WeekDay.Monday,
            new TimeOnly(10, 0), new TimeOnly(12, 0), editingId);

        Assert.Equal(2, venues.Count);
        Assert.Equal(1, venues[0].Id);
        Assert.Equal(2, venues[1].Id);
    }
}
