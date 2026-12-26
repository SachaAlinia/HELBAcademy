using HeroAcademy.DataAccess;

namespace HeroAcademy.BusinessLogic;

// Point d'entrée métier. Toutes les fenêtres reçoivent la même académie.
public sealed class Academy
{
    // Par exemple, la fiche des mentors appelle academy.Mentors.Search pour filtrer sa grille.
    public MentorService Mentors { get; }
    public DisciplineService Disciplines { get; }
    public VenueService Venues { get; }
    public TrainingService Trainings { get; }
    public VenueAvailabilityService VenueAvailability { get; }
    public DashboardService Dashboard { get; }
    public ExportService Export { get; }

    public Academy(string dataDirectory)
    {
        // Un seul DataStore permet aux services de travailler sur les mêmes fichiers.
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
