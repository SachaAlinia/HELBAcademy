using HeroAcademy.BusinessLogic;
using Xunit;

namespace HeroAcademy.Tests;

public sealed class ImportTests : AcademyTestBase
{
    [Fact]
    public void ImportKeepsValidRowsAndReportsPhysicalLineNumbers()
    {
        string path = Path.Combine(DataDirectory, "sessions.csv");
        File.WriteAllLines(path, new[] { TrainingImport.Header,
            "1;1;1;Monday;08:00;09:00", "", "1;1;1;Monday;08:00;09:00",
            "\"broken", "1;1;1;Saturday;10:00;11:00", "1;1;1;Monday;09:00;10:00",
            "1;1;1;Monday;10:15;11:00", "1;999;1;Tuesday;09:00;10:00" });
        var report = TrainingImport.FromCsv(path, Academy.Trainings);
        Assert.Equal(2, report.Imported);
        Assert.Equal(5, report.Rejections.Count);
        Assert.StartsWith("Line 4:", report.Rejections[0]);
        Assert.Contains("R2", report.Rejections[0]);
        Assert.Contains("R1", report.Rejections[3]);
        Assert.Equal(2, new Academy(DataDirectory).Trainings.GetAll().Count);
    }

    [Fact]
    public void BadHeaderDoesNotScheduleAnything()
    {
        string path = Path.Combine(DataDirectory, "sessions.csv");
        File.WriteAllLines(path, new[] { "wrong", "1;1;1;Monday;08:00;09:00" });
        Assert.Throws<FormatException>(() => TrainingImport.FromCsv(path, Academy.Trainings));
        Assert.Empty(Academy.Trainings.GetAll());
    }

    [Fact]
    public void CommaDelimitedAndQuotedFieldsAreAccepted()
    {
        string path = Path.Combine(DataDirectory, "sessions.csv");
        File.WriteAllLines(path, new[] { TrainingImport.Header.Replace(';', ','), "1,1,1,\"Monday\",08:00,09:00" });
        Assert.Equal(1, TrainingImport.FromCsv(path, Academy.Trainings).Imported);
    }
}
