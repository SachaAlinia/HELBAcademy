using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

// Une ligne de grille reprend les données et les calculs de Training.
// Elle ajoute les noms utiles à l'affichage, sans les enregistrer dans trainings.json.
public sealed class TrainingView : Training
{
    public string DisciplineName { get; set; } = "";
    public string MentorName { get; set; } = "";
    public string VenueName { get; set; } = "";
    public HeroClass HeroClass { get; set; }

    public string DayText
    {
        get { return DisplayNames.Of(WeekDay); }
    }

    public string StatusText
    {
        get { return DisplayNames.Of(Status); }
    }

    public string StartText
    {
        get { return StartTime.ToString("HH:mm"); }
    }

    public string EndText
    {
        get { return EndTime.ToString("HH:mm"); }
    }

    // Une ligne d'affichage vide n'a pas encore d'horaire.
    public TrainingView()
    {
        StartTime = TimeOnly.MinValue;
        EndTime = TimeOnly.MinValue;
    }

    internal TrainingView(Training session, List<Mentor> mentors, List<Discipline> disciplines, List<Venue> venues)
    {
        Id = session.Id;
        DisciplineId = session.DisciplineId;
        MentorId = session.MentorId;
        VenueId = session.VenueId;
        WeekDay = session.WeekDay;
        StartTime = session.StartTime;
        EndTime = session.EndTime;
        Status = session.Status;
        CancellationReason = session.CancellationReason;

        // Un fichier de catalogue absent est recréé vide. Ces libellés permettent
        // encore de reconnaître les séances qui utilisaient les éléments manquants.
        MentorName = $"[Missing mentor #{MentorId}]";
        DisciplineName = $"[Missing discipline #{DisciplineId}]";
        VenueName = $"[Missing venue #{VenueId}]";

        foreach (Mentor mentor in mentors)
        {
            if (mentor.Id == MentorId)
            {
                MentorName = mentor.Name;
                break;
            }
        }
        foreach (Discipline discipline in disciplines)
        {
            if (discipline.Id == DisciplineId)
            {
                DisciplineName = discipline.Name;
                HeroClass = discipline.HeroClass;
                break;
            }
        }
        foreach (Venue venue in venues)
        {
            if (venue.Id == VenueId)
            {
                VenueName = venue.Name;
                break;
            }
        }
    }

    // Tri par insertion. On avance tant que les lignes précédentes passent avant nous.
    internal void InsertInOrder(List<TrainingView> views, bool sortByEndTime = true)
    {
        int position = 0;
        while (position < views.Count && views[position].ComesBefore(this, sortByEndTime))
        {
            position++;
        }
        views.Insert(position, this);
    }

    private bool ComesBefore(TrainingView other, bool sortByEndTime)
    {
        if (WeekDay != other.WeekDay)
        {
            return WeekDay < other.WeekDay;
        }
        if (StartTime != other.StartTime)
        {
            return StartTime < other.StartTime;
        }
        // À début égal, le calendrier place la plus courte en premier.
        // L'export départage directement par l'identifiant.
        if (sortByEndTime && EndTime != other.EndTime)
        {
            return EndTime < other.EndTime;
        }
        return Id < other.Id;
    }
}
