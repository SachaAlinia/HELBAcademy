using HeroAcademy.DataAccess;

namespace HeroAcademy.BusinessLogic;

public sealed class Academy
{
    public MentorService Mentors { get; }
    public DisciplineService Disciplines { get; }
    public VenueService Venues { get; }
    public TrainingService Trainings { get; }
    public StatisticsService Statistics { get; }
    public RoadmapService Roadmaps { get; }

    public Academy(string dataDirectory)
    {
        var store = new DataStore(dataDirectory);
        Mentors = new MentorService(store);
        Disciplines = new DisciplineService(store);
        Venues = new VenueService(store);
        Trainings = new TrainingService(store);
        Statistics = new StatisticsService(store);
        Roadmaps = new RoadmapService(store);
    }
}
