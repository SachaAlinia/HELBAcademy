// Tests / PersistenceTests.cs
// Exerce la lecture et l’écriture sur disque, notamment la préservation des données en cas de
// JSON invalide.

using System.Text;
using System.Text.Json;
using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using Xunit;

namespace HeroAcademy.Tests;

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

    // Le message doit identifier le fichier illisible et son contenu doit rester disponible pour
    // le diagnostic.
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
        var error = Assert.Throws<InvalidDataException>(() =>
        {
            var reopened = new Academy(DataDirectory);
            reopened.Mentors.GetAll();
        });
        Assert.Contains(path, error.Message);
        Assert.Equal(original, File.ReadAllBytes(path));
    }

    // Des octets invalides doivent interrompre la lecture avant toute réécriture.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InvalidUtf8InJsonStringCannotBeOverwritten(bool includeBom)
    {
        string path = Path.Combine(DataDirectory, "mentors.json");
        Mentor mentor = Academy.Mentors.GetById(1)!;
        mentor.Name = "UTF-8 byte marker!";
        Academy.Mentors.Update(mentor);
        File.WriteAllText(path, File.ReadAllText(path), new UTF8Encoding(includeBom));
        Assert.Equal(mentor.Name, Academy.Mentors.GetById(1)!.Name);

        byte[] corrupt = File.ReadAllBytes(path);
        corrupt[Array.IndexOf(corrupt, (byte)'!')] = 0xff;
        File.WriteAllBytes(path, corrupt);

        var error = Assert.Throws<InvalidDataException>(() => Academy.Mentors.Update(mentor));
        Assert.Contains(path, error.Message);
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
        var error = Assert.Throws<InvalidDataException>(() => ReadCatalog(new Academy(DataDirectory), filename));
        Assert.Contains(path, error.Message);
        Assert.Equal(contents, File.ReadAllText(path));
    }

    // Compare les valeurs avant et après un passage complet par le stockage JSON.
    [Fact]
    public void JsonRoundTripPreservesEnumsTimeDecimalsAndAccents()
    {
        var mentor = Academy.Mentors.GetById(1)!;
        mentor.Name = "Élara Flûte";
        mentor.MaxEndurance = 10.5m;
        Academy.Mentors.Update(mentor);
        int id = Schedule(Session("08:30", "10:00", day: WeekDay.Wednesday));
        var reopened = new Academy(DataDirectory);
        Assert.Equal("Élara Flûte", reopened.Mentors.GetById(1)!.Name);
        Assert.Equal(10.5m, reopened.Mentors.GetById(1)!.MaxEndurance);
        var training = reopened.Trainings.GetById(id)!;
        Assert.Equal(WeekDay.Wednesday, training.WeekDay);
        Assert.Equal(new TimeOnly(8, 30), training.StartTime);
        Assert.Equal(1.5m, training.DurationHours);
        string text = File.ReadAllText(Path.Combine(DataDirectory, "trainings.json"));
        Assert.Contains("Wednesday", text);
        Assert.DoesNotContain("DurationHours", text);
        Assert.DoesNotContain("IsCancelled", text);
        Assert.Empty(Directory.GetFiles(DataDirectory, "*.tmp"));
    }

    private static void ReadCatalog(Academy academy, string filename)
    {
        switch (filename)
        {
            case "mentors.json": academy.Mentors.GetAll(); break;
            case "disciplines.json": academy.Disciplines.GetAll(); break;
            case "venues.json": academy.Venues.GetAll(); break;
            case "trainings.json": academy.Trainings.GetAll(); break;
            default: throw new ArgumentException("Unknown catalog.", nameof(filename));
        }
    }
}
