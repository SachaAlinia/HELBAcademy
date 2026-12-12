using System.Globalization;
using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

public sealed class ImportReport
{
    public int Imported { get; internal set; }
    public List<string> Rejections { get; } = new();
    public string Summary => $"{Imported} imported, {Rejections.Count} rejected.";
}

public static class TrainingImport
{
    public const string Header = "DisciplineId;MentorId;VenueId;WeekDay;StartTime;EndTime";

    public static ImportReport FromCsv(string path, TrainingService trainings)
    {
        string[] lines = TrainingCsv.ReadLines(path);
        string separator = lines.Length > 0 && lines[0].Contains(',') ? "," : ";";
        if (lines.Length == 0 || !string.Equals(string.Join(";", TrainingCsv.Fields(lines[0], separator)),
                Header, StringComparison.OrdinalIgnoreCase))
            throw new FormatException("Expected CSV header: " + Header);

        var report = new ImportReport();
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;
            try
            {
                string[] fields = TrainingCsv.Fields(lines[i], separator);
                if (fields.Length != 6) throw new FormatException("Expected six columns.");
                if (!Enum.TryParse(fields[3], true, out WeekDay day) ||
                    !string.Equals(day.ToString(), fields[3], StringComparison.OrdinalIgnoreCase) || !Enum.IsDefined(day) || !char.IsLetter(fields[3][0]))
                    throw new FormatException("Expected Monday to Friday.");
                trainings.Schedule(new Training
                {
                    DisciplineId = Id(fields[0], "Discipline"), MentorId = Id(fields[1], "Mentor"),
                    VenueId = Id(fields[2], "Venue"), WeekDay = day,
                    StartTime = Time(fields[4]), EndTime = Time(fields[5]), Status = TrainingStatus.Planned
                });
                report.Imported++;
            }
            catch (Exception ex) when (ex is BusinessRuleException or FormatException)
            {
                report.Rejections.Add($"Line {i + 1}: {ex.Message}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                throw new IOException($"Import stopped on line {i + 1}. {report.Summary} {ex.Message}", ex);
            }
        }
        return report;
    }

    private static int Id(string value, string column)
    {
        if (int.TryParse(value, out int id) && id > 0) return id;
        throw new FormatException(column + " ID must be a positive integer.");
    }

    private static TimeOnly Time(string value)
    {
        if (TimeOnly.TryParseExact(value, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly time))
            return time;
        throw new FormatException("Expected time in HH:mm format.");
    }
}
