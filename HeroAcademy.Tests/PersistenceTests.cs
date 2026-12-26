using System.Text;
using System.Text.Json;
using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

// Les tests modifient seulement les quatre fichiers du dossier temporaire de l'académie.
public sealed class PersistenceTests : AcademyTestBase
{
    // Simule la disparition du fichier et vérifie que le dépôt recrée un tableau JSON vide.
    [Theory]
    [InlineData("mentors.json")]
    [InlineData("disciplines.json")]
    [InlineData("venues.json")]
    [InlineData("trainings.json")]
    public void MissingFileIsRecreatedAsAnEmptyArray(string filename)
    {
        string path = Path.Combine(DataDirectory, filename);
        File.Delete(path);
        var reopened = new Academy(DataDirectory);
        ReadCatalog(reopened, filename);
        using var json = JsonDocument.Parse(File.ReadAllText(path));
        Assert.Equal(JsonValueKind.Array, json.RootElement.ValueKind);
        Assert.Equal(0, json.RootElement.GetArrayLength());
    }

    // Le message indique le fichier à corriger. Son contenu doit rester intact.
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("[")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("[{\"Id\":\"one\"}]")]
    public void CorruptJsonRaisesPathBearingErrorAndPreservesOriginal(string contents)
    {
        string path = Path.Combine(DataDirectory, "mentors.json");
        File.WriteAllText(path, contents);
        byte[] original = File.ReadAllBytes(path);
        AssertReopeningFails("mentors.json");
        Assert.Equal(original, File.ReadAllBytes(path));
    }

    // Des octets invalides doivent interrompre la lecture avant toute réécriture.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InvalidUtf8InJsonStringCannotBeOverwritten(bool includeBom)
    {
        string path = Path.Combine(DataDirectory, "mentors.json");
        Mentor mentor = GetMentor(1);
        mentor.Name = "UTF-8 byte marker!";
        Academy.Mentors.Update(mentor);
        File.WriteAllText(path, File.ReadAllText(path), new UTF8Encoding(includeBom));
        Assert.Equal(mentor.Name, GetMentor(1).Name);

        // Remplacer le « ! » par un octet qui ne peut jamais apparaître seul en UTF-8.
        byte[] corrupt = File.ReadAllBytes(path);
        corrupt[Array.IndexOf(corrupt, (byte)'!')] = 0xff;
        File.WriteAllBytes(path, corrupt);

        try
        {
            Academy.Mentors.Update(mentor);
            Assert.Fail("Invalid UTF-8 should prevent writing the file.");
        }
        catch (InvalidDataException error)
        {
            Assert.Contains(path, error.Message);
        }
        Assert.Equal(corrupt, File.ReadAllBytes(path));
    }

    // Soumet les différents dépôts au même cas de fichier endommagé.
    [Theory]
    [InlineData("disciplines.json")]
    [InlineData("venues.json")]
    [InlineData("trainings.json")]
    public void CorruptionIsDetectedInEveryRepositoryWithoutOverwriting(string filename)
    {
        string path = Path.Combine(DataDirectory, filename);
        const string contents = "[{ invalid json";
        File.WriteAllText(path, contents);
        AssertReopeningFails(filename);
        Assert.Equal(contents, File.ReadAllText(path));
    }

    // Compare les valeurs avant et après un passage complet par le stockage JSON.
    [Fact]
    public void JsonRoundTripPreservesEnumsTimeDecimalsAndAccents()
    {
        var mentor = GetMentor(1);
        mentor.Name = "Élara Flûte";
        mentor.MaxEndurance = 10.5m;
        Academy.Mentors.Update(mentor);
        int id = Schedule(Session("08:30", "10:00", day: WeekDay.Wednesday));
        var reopened = new Academy(DataDirectory);
        // Relire avec une autre instance vérifie que les valeurs sont vraiment sur le disque.
        var savedMentor = reopened.Mentors.GetById(1);
        Assert.NotNull(savedMentor);
        Assert.Equal("Élara Flûte", savedMentor.Name);
        Assert.Equal(10.5m, savedMentor.MaxEndurance);
        var training = reopened.Trainings.GetById(id);
        Assert.NotNull(training);
        Assert.Equal(WeekDay.Wednesday, training.WeekDay);
        Assert.Equal(new TimeOnly(8, 30), training.StartTime);
        Assert.Equal(1.5m, training.DurationHours);
        string text = File.ReadAllText(Path.Combine(DataDirectory, "trainings.json"));
        Assert.Contains("Wednesday", text);
        Assert.DoesNotContain("DurationHours", text);
        Assert.DoesNotContain("IsCancelled", text);
        Assert.Empty(Directory.GetFiles(DataDirectory, "*.tmp"));
    }

    private void AssertReopeningFails(string filename)
    {
        try
        {
            var reopened = new Academy(DataDirectory);
            ReadCatalog(reopened, filename);
            Assert.Fail("The damaged file should have been rejected.");
        }
        catch (InvalidDataException error)
        {
            Assert.Contains(Path.Combine(DataDirectory, filename), error.Message);
        }
    }

    private static void ReadCatalog(Academy academy, string filename)
    {
        switch (filename)
        {
            case "mentors.json":
                academy.Mentors.GetAll();
                break;
            case "disciplines.json":
                academy.Disciplines.GetAll();
                break;
            case "venues.json":
                academy.Venues.GetAll();
                break;
            case "trainings.json":
                academy.Trainings.GetAll();
                break;
            default:
                throw new ArgumentException("Unknown catalog.", nameof(filename));
        }
    }
}
