using System.Text;
using System.Globalization;
using HeroAcademy.Models;
namespace HeroAcademy.DataAccess;

public sealed class RoadmapExporter
{
    private static readonly string[] FrenchDays = { "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi" };

    public List<string> Export(string folder, List<Mentor> mentors, List<Discipline> disciplines, List<Venue> venues, List<Training> trainings)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        Directory.CreateDirectory(folder);
        var paths = new List<string>();
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (Mentor mentor in mentors)
        {
            string baseName = "feuille_de_route_" + SafeName(mentor.Name);
            string fileName = baseName + ".csv";
            if (!names.Add(fileName))
            {
                fileName = baseName + "_" + mentor.Id + ".csv";
                int suffix = 2;
                while (!names.Add(fileName)) fileName = baseName + "_" + mentor.Id + "_" + suffix++ + ".csv";
            }
            string path = Path.Combine(folder, fileName);
            var selected = new List<Training>();
            foreach (Training training in trainings)
            {
                if (training.IsCancelled || training.MentorId != mentor.Id) continue;
                int index = 0;
                while (index < selected.Count && ComesBefore(selected[index], training)) index++;
                selected.Insert(index, training);
            }
            var output = new StringBuilder("Jour;Début;Fin;Discipline;Lieu\r\n");
            foreach (Training training in selected)
            {
                string disciplineName = $"[Missing discipline #{training.DisciplineId}]";
                string venueName = $"[Missing venue #{training.VenueId}]";
                foreach (Discipline discipline in disciplines) if (discipline.Id == training.DisciplineId) disciplineName = discipline.Name;
                foreach (Venue venue in venues) if (venue.Id == training.VenueId) venueName = venue.Name;
                output.Append(Cell(FrenchDays[(int)training.WeekDay])).Append(';').Append(training.StartTime.ToString("HH:mm", CultureInfo.InvariantCulture)).Append(';').Append(training.EndTime.ToString("HH:mm", CultureInfo.InvariantCulture)).Append(';').Append(Cell(disciplineName)).Append(';').Append(Cell(venueName)).Append("\r\n");
            }
            string temporaryPath = path + ".tmp";
            try
            {
                File.WriteAllText(temporaryPath, output.ToString(), new UTF8Encoding(true));
                File.Move(temporaryPath, path, true);
            }
            finally { if (File.Exists(temporaryPath)) File.Delete(temporaryPath); }
            paths.Add(Path.GetFullPath(path));
        }
        return paths;
    }
    private static bool ComesBefore(Training first, Training second)
    {
        if (first.WeekDay != second.WeekDay) return first.WeekDay < second.WeekDay;
        if (first.StartTime != second.StartTime) return first.StartTime < second.StartTime;
        return first.Id < second.Id;
    }
    private static string Cell(string value)
    {
        // Quote CSV metacharacters and neutralize spreadsheet formula prefixes,
        // including prefixes concealed by whitespace, tabs or line breaks.
        string trimmed = value.TrimStart();
        if (trimmed.Length > 0 && (trimmed[0] == '=' || trimmed[0] == '+' || trimmed[0] == '-' || trimmed[0] == '@')) value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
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
