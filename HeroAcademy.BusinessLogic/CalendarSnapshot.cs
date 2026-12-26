namespace HeroAcademy.BusinessLogic;

// Le résumé dépend du filtre choisi. Il décrit exactement les cartes que le calendrier va dessiner.
public sealed class CalendarSnapshot
{
    public List<TrainingView> Sessions { get; }
    public int PlannedCount { get; }
    public int CancelledCount { get; }
    public decimal PlannedHours { get; }

    internal CalendarSnapshot(List<TrainingView> sessions)
    {
        Sessions = sessions;
        foreach (TrainingView session in sessions)
        {
            // Les cartes grises restent visibles, mais ne consomment aucune heure.
            if (session.IsCancelled)
            {
                CancelledCount++;
            }
            else
            {
                PlannedCount++;
                PlannedHours += session.DurationHours;
            }
        }
    }
}
