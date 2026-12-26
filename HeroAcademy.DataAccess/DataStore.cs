namespace HeroAcademy.DataAccess;

// Seul ce constructeur associe les quatre dépôts à leurs fichiers.
// Les services demandent des objets sans connaître le chemin des JSON.
public sealed class DataStore
{
    public MentorRepository Mentors { get; }
    public DisciplineRepository Disciplines { get; }
    public VenueRepository Venues { get; }
    public TrainingRepository Trainings { get; }

    public DataStore(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        Directory.CreateDirectory(directory);

        Mentors = new MentorRepository(Path.Combine(directory, "mentors.json"));
        Disciplines = new DisciplineRepository(Path.Combine(directory, "disciplines.json"));
        Venues = new VenueRepository(Path.Combine(directory, "venues.json"));
        Trainings = new TrainingRepository(Path.Combine(directory, "trainings.json"));
    }
}
