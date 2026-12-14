// DataAccess / DataStore.cs
// Relie chaque catalogue à son dépôt et à son fichier dans le dossier Data fourni par Academy.

namespace HeroAcademy.DataAccess;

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
        // Chaque dépôt reçoit le chemin du fichier où il lit et enregistre son type d’objet.
        Mentors = new MentorRepository(Path.Combine(directory, "mentors.json"));
        Disciplines = new DisciplineRepository(Path.Combine(directory, "disciplines.json"));
        Venues = new VenueRepository(Path.Combine(directory, "venues.json"));
        Trainings = new TrainingRepository(Path.Combine(directory, "trainings.json"));
    }
}
