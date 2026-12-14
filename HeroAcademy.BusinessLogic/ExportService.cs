// BusinessLogic / ExportService.cs
// Prépare un horaire par mentor, puis confie les lignes de chaque feuille de route à CsvFile.

using System.Globalization;
using System.Text;
using HeroAcademy.DataAccess;
using HeroAcademy.Models;
namespace HeroAcademy.BusinessLogic;

public sealed class ExportService
{
    private const string RoadmapPrefix = "feuille_de_route_";
    private static readonly string[] FrenchDays = { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi" };
    private readonly DataStore _store;
    public ExportService(DataStore store) { _store = store; }

    public bool HasExistingRoadmaps(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        return CsvFile.ExistsMatching(folder, RoadmapPrefix + "*.csv");
    }

    public int ExportMentorSchedules(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        List<Discipline> disciplines = _store.Disciplines.GetAll();
        List<Venue> venues = _store.Venues.GetAll();
        var trainingService = new TrainingService(_store);
        List<Training> trainings = trainingService.GetAll();
        int count = 0;
        // La comparaison ignore la casse pour repérer les noms équivalents.
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (Mentor mentor in _store.Mentors.GetAll())
        {
            // Deux mentors peuvent produire le même nom de fichier après nettoyage.
            // L’identifiant permet de les distinguer.
            string baseName = RoadmapPrefix + SafeName(mentor.Name);
            string fileName = baseName + ".csv";
            if (!names.Add(fileName))
            {
                fileName = baseName + "_" + mentor.Id + ".csv";
                int suffix = 2;
                while (!names.Add(fileName)) fileName = baseName + "_" + mentor.Id + "_" + suffix++ + ".csv";
            }
            var selected = new List<Training>();
            foreach (Training training in trainings)
            {
                if (training.IsCancelled || training.MentorId != mentor.Id) continue;
                int index = 0;
                while (index < selected.Count && ComesBefore(selected[index], training)) index++;
                selected.Insert(index, training);
            }
            // L’en-tête est créé même pour un mentor sans séance planifiée.
            var rows = new List<string[]> { new[] { "Jour", "Début", "Fin", "Discipline", "Lieu" } };
            foreach (Training training in selected)
            {
                string disciplineName = $"[Missing discipline #{training.DisciplineId}]";
                string venueName = $"[Missing venue #{training.VenueId}]";
                foreach (Discipline discipline in disciplines) if (discipline.Id == training.DisciplineId) disciplineName = discipline.Name;
                foreach (Venue venue in venues) if (venue.Id == training.VenueId) venueName = venue.Name;
                rows.Add(new[] { FrenchDays[(int)training.WeekDay], training.StartTime.ToString("HH:mm", CultureInfo.InvariantCulture), training.EndTime.ToString("HH:mm", CultureInfo.InvariantCulture), disciplineName, venueName });
            }
            CsvFile.Write(Path.Combine(folder, fileName), rows);
            count++;
        }
        return count;
    }

    private static bool ComesBefore(Training first, Training second)
    {
        if (first.WeekDay != second.WeekDay) return first.WeekDay < second.WeekDay;
        if (first.StartTime != second.StartTime) return first.StartTime < second.StartTime;
        return first.Id < second.Id;
    }

    // Rend le nom du mentor utilisable dans un nom de fichier Windows.
    private static string SafeName(string name)
    {
        var output = new StringBuilder();
        foreach (char character in name)
        {
            // Use Windows rules even when exporting on another operating system.
            if (character < 32 || "<>:\"/\\|?*".Contains(character)) output.Append('_');
            else output.Append(character);
        }
        string result = output.ToString().Trim().TrimEnd('.');
        if (result.Length == 0) result = "mentor";
        if (result.Length > 100) result = result.Substring(0, 100).TrimEnd('.');
        return result;
    }
}
