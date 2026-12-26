using System.Text;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

// F7. On vérifie les fichiers qu'Excel recevra, y compris les accents et le tri chronologique.
public sealed class RoadmapTests : AcademyTestBase
{
    // Seuls les fichiers dont le nom correspond à une feuille de route déclenchent la détection.
    [Fact]
    public void HasExistingRoadmapsDetectsExportsAlongsideUnrelatedFiles()
    {
        string folder = Path.Combine(DataDirectory, "Exports");
        Assert.False(Academy.Export.HasExistingRoadmaps(folder));

        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "attendance.csv"), "Name");
        File.WriteAllText(Path.Combine(folder, "feuille_de_route_draft.csv.tmp"), "Draft");
        Assert.False(Academy.Export.HasExistingRoadmaps(folder));

        Academy.Export.ExportMentorSchedules(folder);
        Assert.True(Academy.Export.HasExistingRoadmaps(folder));
    }

    // On vérifie l'encodage du CSV, les guillemets et l'ordre des séances.
    [Fact]
    public void ExportWritesOneBomEncodedCsvPerMentorWithEscapedSortedPlannedSessions()
    {
        var discipline = GetDiscipline(1);
        discipline.Name = "Copper; \"Blades\"";
        Academy.Disciplines.Update(discipline);
        var venue = GetVenue(1);
        venue.Name = "Arena \"North\"; East";
        Academy.Venues.Update(venue);
        // On saisit le vendredi avant le lundi pour détecter un export non trié.
        Schedule(Session("10:00", "11:00", day: WeekDay.Friday));
        Schedule(Session("08:00", "09:00", day: WeekDay.Monday));
        int cancelled = Schedule(Session("10:00", "11:00", day: WeekDay.Tuesday));
        Academy.Trainings.Cancel(cancelled, "Archive closed.");
        string folder = Path.Combine(DataDirectory, "Exports");

        int count = Academy.Export.ExportMentorSchedules(folder);
        string[] paths = Directory.GetFiles(folder, "*.csv");

        Assert.Equal(2, count);
        Assert.Equal(count, paths.Length);
        string mentorPath = "";
        foreach (string path in paths)
        {
            byte[] bytes = File.ReadAllBytes(path);
            Assert.True(bytes.Length >= 3);
            // EF BB BF sont les trois premiers octets d'un fichier UTF-8 avec BOM.
            Assert.Equal(0xEF, bytes[0]);
            Assert.Equal(0xBB, bytes[1]);
            Assert.Equal(0xBF, bytes[2]);
            if (Path.GetFileName(path).Contains("Elara", StringComparison.Ordinal))
            {
                mentorPath = path;
            }
        }
        Assert.NotEqual("", mentorPath);
        string[] rows = File.ReadAllLines(mentorPath, Encoding.UTF8);
        Assert.Equal(3, rows.Length);
        Assert.Equal("\"Jour\";\"Début\";\"Fin\";\"Discipline\";\"Lieu\"", rows[0]);
        Assert.Equal("\"Lundi\";\"08:00\";\"09:00\";\"Copper; \"\"Blades\"\"\";\"Arena \"\"North\"\"; East\"", rows[1]);
        Assert.StartsWith("\"Vendredi\";\"10:00\";\"11:00\";", rows[2]);
    }
}
