using System.Globalization;
using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

public sealed class ImportReport
{
    public int Imported { get; internal set; }
    public List<string> Rejections { get; } = new List<string>();

    public string Summary
    {
        get { return $"{Imported} imported, {Rejections.Count} rejected."; }
    }
}

public static class TrainingImport
{
    public const string Header = "DisciplineId;MentorId;VenueId;WeekDay;StartTime;EndTime";

    public static ImportReport FromCsv(string path, TrainingService trainings)
    {
        string[] lines = TrainingCsv.ReadLines(path);
        string separator = ReadHeader(lines);
        var report = new ImportReport();

        // L'indice 0 contient l'en-tête. Le numéro affiché commence à 1 et compte aussi les lignes vides.
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            try
            {
                // Une ligne acceptée est enregistrée immédiatement. La suivante
                // peut donc entrer en conflit avec celle qu'on vient d'ajouter.
                Training session = ReadSession(lines[i], separator);
                trainings.Schedule(session);
                report.Imported++;
            }
            catch (Exception ex) when (ex is BusinessRuleException || ex is FormatException)
            {
                report.Rejections.Add($"Line {i + 1}: {ex.Message}");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is InvalidDataException)
            {
                // Si le stockage est indisponible, poursuivre risquerait de perdre des séances.
                throw new IOException($"Import stopped on line {i + 1}. {report.Summary} {ex.Message}", ex);
            }
        }
        return report;
    }

    private static string ReadHeader(string[] lines)
    {
        if (lines.Length == 0)
        {
            throw new FormatException("Expected CSV header: " + Header);
        }

        string separator = lines[0].Contains(',') ? "," : ";";
        string[] columns = TrainingCsv.Fields(lines[0], separator);
        string header = string.Join(";", columns);
        if (!header.Equals(Header, StringComparison.OrdinalIgnoreCase))
        {
            throw new FormatException("Expected CSV header: " + Header);
        }
        return separator;
    }

    private static Training ReadSession(string line, string separator)
    {
        string[] fields = TrainingCsv.Fields(line, separator);
        if (fields.Length != 6)
        {
            throw new FormatException("Expected six columns.");
        }

        // On attend le nom anglais du jour. Un numéro tel que 0 doit être refusé.
        WeekDay day = ReadDay(fields[3]);
        return new Training
        {
            DisciplineId = ReadId(fields[0], "Discipline"),
            MentorId = ReadId(fields[1], "Mentor"),
            VenueId = ReadId(fields[2], "Venue"),
            WeekDay = day,
            StartTime = ReadTime(fields[4]),
            EndTime = ReadTime(fields[5])
        };
    }

    private static WeekDay ReadDay(string value)
    {
        foreach (WeekDay day in Enum.GetValues(typeof(WeekDay)))
        {
            if (value.Equals(day.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return day;
            }
        }
        throw new FormatException("Expected Monday to Friday.");
    }

    private static int ReadId(string value, string column)
    {
        if (int.TryParse(value, out int id) && id > 0)
        {
            return id;
        }
        throw new FormatException(column + " ID must be a positive integer.");
    }

    private static TimeOnly ReadTime(string value)
    {
        bool valid = TimeOnly.TryParseExact(value, "HH:mm", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out TimeOnly time);
        if (valid)
        {
            return time;
        }
        throw new FormatException("Expected time in HH:mm format.");
    }
}
