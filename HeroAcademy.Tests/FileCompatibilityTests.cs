using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

// Ces exemples fixent les formats déjà acceptés avant la simplification du code.
public sealed class FileCompatibilityTests : AcademyTestBase
{
    [Fact]
    public void ReadsFrenchTrainingFieldsAndWritesEnglishFields()
    {
        string path = Path.Combine(DataDirectory, "trainings.json");
        string contents = """
            [{
              "Id": 10, "DisciplineId": 1, "MentorId": 1, "VenueId": 1,
              "jOuR": "Mercredi", "StartTime": "10:00:00", "EndTime": "11:00:00",
              "Statut": "Planifié"
            }]
            """;
        File.WriteAllText(path, contents);

        var session = Assert.Single(Academy.Trainings.GetAll());
        Assert.Equal(WeekDay.Wednesday, session.WeekDay);
        Assert.Equal(TrainingStatus.Planned, session.Status);
        Assert.Equal(contents, File.ReadAllText(path));

        Academy.Trainings.Cancel(session.Id, "Maintenance");
        string saved = File.ReadAllText(path);
        Assert.Contains("\"WeekDay\": \"Wednesday\"", saved);
        Assert.Contains("\"Status\": \"Cancelled\"", saved);
    }

    [Theory]
    [InlineData("\"Id\": 1, \"id\": 2")]
    [InlineData("\"Id\": 0")]
    [InlineData("\"Id\": 1, \"Nickname\": null")]
    [InlineData("\"Id\": 1, \"Name\": \"Duplicate\"")]
    public void InvalidRecordIsNotReplaced(string fields)
    {
        string path = Path.Combine(DataDirectory, "mentors.json");
        string contents = "[{" + fields +
            ", \"Name\":\"Ada\", \"HeroClass\":\"Mage\", \"Level\":1, \"MaxEndurance\":5}]";
        File.WriteAllText(path, contents);

        try
        {
            Academy.Mentors.GetAll();
            Assert.Fail("An invalid record should be rejected.");
        }
        catch (InvalidDataException error)
        {
            Assert.Contains(path, error.Message);
        }
        Assert.Equal(contents, File.ReadAllText(path));
    }

    [Fact]
    public void ExportKeepsSimilarNamesSeparateAndEscapesSpreadsheetFormulas()
    {
        // Les deux noms donnent le même nom de fichier après remplacement des caractères interdits.
        var first = GetMentor(1);
        var second = GetMentor(2);
        first.Name = "A/B";
        second.Name = "A:B";
        Academy.Mentors.Update(first);
        Academy.Mentors.Update(second);

        var venue = GetVenue(1);
        venue.Name = "=2+2";
        Academy.Venues.Update(venue);
        Schedule(Session());
        Academy.Export.ExportMentorSchedules(DataDirectory);

        string[] planned = File.ReadAllLines(Path.Combine(DataDirectory, "feuille_de_route_A_B.csv"));
        string[] empty = File.ReadAllLines(Path.Combine(DataDirectory, "feuille_de_route_A_B_2.csv"));
        Assert.Contains("\"'=2+2\"", planned[1]);
        Assert.Single(empty);
        Assert.Equal(planned[0], empty[0]);
    }

    [Fact]
    public void ImportExpectsADayNameAndAcceptsMixedCase()
    {
        string path = Path.Combine(DataDirectory, "training.csv");
        File.WriteAllLines(path, new[]
        {
            TrainingImport.Header,
            "1;1;1;0;08:00;09:00",
            "1;1;1;mOnDay;08:00;09:00"
        });

        var result = TrainingImport.FromCsv(path, Academy.Trainings);
        Assert.Equal(1, result.Imported);
        Assert.Equal("Line 2: Expected Monday to Friday.", Assert.Single(result.Rejections));
    }
}
