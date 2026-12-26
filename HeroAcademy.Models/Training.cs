namespace HeroAcademy.Models;

// Une séance garde les identifiants. Renommer un mentor ne nécessite donc
// aucune modification des séances qui lui sont déjà associées.
public class Training : Entity
{
    public int DisciplineId { get; set; }
    public int MentorId { get; set; }
    public int VenueId { get; set; }
    public WeekDay WeekDay { get; set; }
    public TimeOnly StartTime { get; set; } = new TimeOnly(8, 0);
    public TimeOnly EndTime { get; set; } = new TimeOnly(9, 0);
    public TrainingStatus Status { get; set; } = TrainingStatus.Planned;
    public string CancellationReason { get; set; } = "";

    // Ces deux valeurs se recalculent à chaque lecture. Le JSON ne les enregistre pas.
    public decimal DurationHours
    {
        get
        {
            // Les ticks mesurent le temps depuis minuit. Leur différence garde son
            // signe si la fin précède le début, sans passer au jour suivant.
            long duration = EndTime.Ticks - StartTime.Ticks;
            return duration / (decimal)TimeSpan.TicksPerHour;
        }
    }

    public bool IsCancelled
    {
        get { return Status == TrainingStatus.Cancelled; }
    }
}
