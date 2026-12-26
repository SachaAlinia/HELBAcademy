using System.Globalization;
using System.Text;
using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

// F7. Le service prépare un tableau par mentor. CsvFile réalise l'écriture sur disque.
public sealed class ExportService
{
    private const string RoadmapPrefix = "feuille_de_route_";
    private static readonly string[] FrenchDays = { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi" };
    private readonly DataStore _store;

    public ExportService(DataStore store)
    {
        _store = store;
    }

    public bool HasExistingRoadmaps(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        return CsvFile.ExistsMatching(folder, RoadmapPrefix + "*.csv");
    }

    public int ExportMentorSchedules(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        List<Mentor> mentors = _store.Mentors.GetAll();
        List<Discipline> disciplines = _store.Disciplines.GetAll();
        List<Venue> venues = _store.Venues.GetAll();
        var planned = new List<TrainingView>();

        // Le même objet d'affichage fournit les noms au calendrier et à Excel.
        foreach (Training session in _store.Trainings.GetAll())
        {
            if (!session.IsCancelled)
            {
                var view = new TrainingView(session, mentors, disciplines, venues);
                view.InsertInOrder(planned, sortByEndTime: false);
            }
        }

        // Même sans séance, un mentor reçoit une feuille qui contient l'en-tête.
        // La comparaison ignore la casse pour repérer les noms équivalents sous Windows.
        var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (Mentor mentor in mentors)
        {
            string fileName = UniqueFileName(mentor, usedNames);
            List<string[]> rows = RowsForMentor(mentor.Id, planned);
            CsvFile.Write(Path.Combine(folder, fileName), rows);
        }
        return mentors.Count;
    }

    private static List<string[]> RowsForMentor(int mentorId, List<TrainingView> sessions)
    {
        var rows = new List<string[]>();
        rows.Add(new[] { "Jour", "Début", "Fin", "Discipline", "Lieu" });

        foreach (TrainingView session in sessions)
        {
            if (session.MentorId != mentorId)
            {
                continue;
            }

            rows.Add(new[]
            {
                FrenchDays[(int)session.WeekDay],
                session.StartTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                session.EndTime.ToString("HH:mm", CultureInfo.InvariantCulture),
                session.DisciplineName,
                session.VenueName
            });
        }
        return rows;
    }

    private static string UniqueFileName(Mentor mentor, HashSet<string> usedNames)
    {
        // Par exemple, A/B et A:B deviennent tous les deux A_B.
        // On ajoute l'identifiant au second nom pour préserver les deux fichiers.
        string baseName = RoadmapPrefix + SafeName(mentor.Name);
        string fileName = baseName + ".csv";
        if (usedNames.Contains(fileName))
        {
            baseName += "_" + mentor.Id;
            fileName = baseName + ".csv";
            int suffix = 2;
            while (usedNames.Contains(fileName))
            {
                fileName = baseName + "_" + suffix + ".csv";
                suffix++;
            }
        }

        usedNames.Add(fileName);
        return fileName;
    }

    private static string SafeName(string name)
    {
        // Les caractères interdits dans un nom de fichier Windows sont remplacés
        // même si le test s'exécute sur un autre système.
        var output = new StringBuilder();
        foreach (char character in name)
        {
            if (character < 32 || "<>:\"/\\|?*".Contains(character))
            {
                output.Append('_');
            }
            else
            {
                output.Append(character);
            }
        }

        string result = output.ToString().Trim().TrimEnd('.');
        if (result.Length == 0)
        {
            return "mentor";
        }
        if (result.Length > 100)
        {
            return result.Substring(0, 100).TrimEnd('.');
        }
        return result;
    }
}
