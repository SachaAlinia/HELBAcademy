using HeroAcademy.DataAccess;

namespace HeroAcademy.BusinessLogic;

public sealed class Academy
{
    public MentorService Mentors { get; }
    public DisciplineService Disciplines { get; }
    public VenueService Venues { get; }
    public TrainingService Trainings { get; }
    public VenueAvailabilityService VenueAvailability { get; }
    public DashboardService Dashboard { get; }
    public ExportService Export { get; }

    public Academy(string dataDirectory)
    {
        var store = new DataStore(dataDirectory);
        Mentors = new MentorService(store);
        Disciplines = new DisciplineService(store);
        Venues = new VenueService(store);
        Trainings = new TrainingService(store);
        VenueAvailability = new VenueAvailabilityService(store);
        Dashboard = new DashboardService(store);
        Export = new ExportService(store);
    }
}
