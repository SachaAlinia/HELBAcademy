// DataAccess / JsonRepository.cs
// Partage entre les quatre dépôts la lecture, la vérification du format JSON et les mises à jour
// sur disque.

using System.Collections;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using HeroAcademy.Models;

namespace HeroAcademy.DataAccess;

public abstract class JsonRepository
{
    private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true);

    protected static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        WriteIndented = true,
        IgnoreReadOnlyProperties = true,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };
    protected readonly string FilePath;
    protected readonly object Gate = new object();

    protected JsonRepository(string filePath)
    {
        FilePath = Path.GetFullPath(filePath);
        string? directory = Path.GetDirectoryName(FilePath);
        if (directory != null) Directory.CreateDirectory(directory);
        if (!File.Exists(FilePath)) File.WriteAllText(FilePath, "[]");
    }

    protected IList Read(Type listType)
    {
        try
        {
            // Accept the French property names used in the assignment's JSON example,
            // while all new writes use a single, English schema.
            if (!File.Exists(FilePath)) File.WriteAllText(FilePath, "[]");
            using var reader = new StreamReader(FilePath, StrictUtf8, detectEncodingFromByteOrderMarks: false);
            // La lecture en arbre permet de normaliser les anciennes clés avant la
            // désérialisation.
            JsonNode? document = JsonNode.Parse(reader.ReadToEnd());
            if (document is not JsonArray rows) throw new JsonException("Expected an array.");
            foreach (JsonNode? node in rows)
            {
                if (node is not JsonObject row) throw new JsonException("Expected an object for each record.");
                Rename(row, "Jour", "WeekDay");
                Rename(row, "Statut", "Status");
                NormalizeEnum(row, "WeekDay");
                NormalizeEnum(row, "Status");
                NormalizeEnum(row, "HeroClass");
                NormalizeEnum(row, "Type");
                NormalizeEnum(row, "RequiredVenue");
                ValidateShape(row, listType);
            }
            IList? result = JsonSerializer.Deserialize(document.ToJsonString(), listType, Options) as IList;
            if (result == null) throw new JsonException("Expected a list.");
            // Détecter les doublons empêche qu’une recherche par identifiant corresponde à deux
            // objets.
            var ids = new HashSet<int>();
            foreach (Entity entity in result)
            {
                if (entity.Id < 1 || !ids.Add(entity.Id)) throw new JsonException("Identifiers must be positive and unique.");
                if (entity is Mentor mentor && (mentor.Name == null || mentor.Nickname == null || !Enum.IsDefined(mentor.HeroClass))) throw new JsonException("Mentor text or hero class is invalid.");
                if (entity is Discipline discipline && (discipline.Name == null || !Enum.IsDefined(discipline.HeroClass) || !Enum.IsDefined(discipline.RequiredVenue))) throw new JsonException("Discipline name or enum is invalid.");
                if (entity is Venue venue && (venue.Name == null || !Enum.IsDefined(venue.Type))) throw new JsonException("Venue name or type is invalid.");
                if (entity is Training training && (training.CancellationReason == null || !Enum.IsDefined(training.WeekDay) || !Enum.IsDefined(training.Status))) throw new JsonException("Training reason or enum is invalid.");
            }
            return result;
        }
        catch (Exception ex) when (ex is JsonException || ex is NotSupportedException || ex is InvalidOperationException || ex is FormatException || ex is ArgumentException)
        {
            throw new InvalidDataException($"The data file '{FilePath}' is invalid. It has not been changed. {ex.Message}", ex);
        }
    }

    protected void Write(IList items, Type listType)
    {
        // Écrire d’abord dans un fichier temporaire permet de remplacer la destination après une
        // écriture complète.
        string temporaryPath = FilePath + ".tmp";
        try
        {
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(items, listType, Options));
            File.Move(temporaryPath, FilePath, true);
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }
    }

    // Relit la liste sous verrou, calcule le prochain identifiant, puis enregistre la liste
    // complétée.
    protected void AddEntity(Entity entity, Type listType)
    {
        lock (Gate)
        {
            IList rows = Read(listType);
            int maximum = 0;
            foreach (Entity item in rows) if (item.Id > maximum) maximum = item.Id;
            entity.Id = checked(maximum + 1);
            rows.Add(entity);
            Write(rows, listType);
        }
    }

    // Retrouve la ligne par identifiant avant de la remplacer et d’écrire la nouvelle liste.
    protected void UpdateEntity(Entity entity, Type listType)
    {
        lock (Gate)
        {
            IList rows = Read(listType);
            for (int i = 0; i < rows.Count; i++)
            {
                if (((Entity)rows[i]!).Id != entity.Id) continue;
                rows[i] = entity;
                Write(rows, listType);
                return;
            }
            throw new InvalidOperationException($"Record #{entity.Id} no longer exists in '{FilePath}'.");
        }
    }

    // Supprime uniquement la ligne correspondant à l’identifiant demandé.
    protected void DeleteEntity(int id, Type listType)
    {
        lock (Gate)
        {
            IList rows = Read(listType);
            for (int i = 0; i < rows.Count; i++)
            {
                if (((Entity)rows[i]!).Id != id) continue;
                rows.RemoveAt(i);
                Write(rows, listType);
                return;
            }
            throw new InvalidOperationException($"Record #{id} no longer exists in '{FilePath}'.");
        }
    }

    // Contrôle les clés en double et les champs obligatoires avant la conversion du JSON en
    // objets C#.
    private static void ValidateShape(JsonObject row, Type listType)
    {
        // La comparaison ignore la casse pour repérer les noms équivalents.
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (KeyValuePair<string, JsonNode?> property in row)
            if (!names.Add(property.Key)) throw new JsonException($"Duplicate field '{property.Key}'.");
        string[] fields;
        if (listType == typeof(List<Mentor>)) fields = new[] { "Id", "Name", "HeroClass", "Level", "MaxEndurance" };
        else if (listType == typeof(List<Discipline>)) fields = new[] { "Id", "Name", "HeroClass", "Apprentices", "RequiredVenue", "HoursPerWeek" };
        else if (listType == typeof(List<Venue>)) fields = new[] { "Id", "Name", "Type", "Capacity" };
        else fields = new[] { "Id", "DisciplineId", "MentorId", "VenueId", "WeekDay", "StartTime", "EndTime", "Status" };
        foreach (string field in fields)
        {
            string? key = Key(row, field);
            if (key == null || row[key] == null) throw new JsonException($"Required field '{field}' is missing or null.");
        }
    }

    private static string? Key(JsonObject row, string name)
    {
        foreach (KeyValuePair<string, JsonNode?> property in row)
            if (string.Equals(property.Key, name, StringComparison.OrdinalIgnoreCase)) return property.Key;
        return null;
    }

    private static void Rename(JsonObject row, string oldName, string newName)
    {
        string? key = Key(row, oldName);
        if (key == null) return;
        if (Key(row, newName) != null) throw new JsonException($"Both '{oldName}' and '{newName}' are present.");
        JsonNode? value = row[key];
        row.Remove(key);
        row[newName] = value;
    }

    // Convertit les libellés historiques français vers les valeurs reconnues par les
    // énumérations.
    private static void NormalizeEnum(JsonObject row, string name)
    {
        string? key = Key(row, name);
        if (key == null) return;
        string? value = row[key]?.GetValue<string>();
        if (value == null) throw new JsonException($"'{name}' must be an enum name.");
        string normalized = value.ToLowerInvariant();
        string english = normalized switch
        {
            "lundi" => "Monday", "mardi" => "Tuesday", "mercredi" => "Wednesday", "jeudi" => "Thursday", "vendredi" => "Friday",
            "planifie" or "planifié" => "Planned", "annule" or "annulé" => "Cancelled",
            "guerrier" => "Warrior", "rodeur" or "rôdeur" => "Ranger", "clerc" => "Cleric",
            "arene" or "arène" => "Arena", "bibliotheque" or "bibliothèque" => "Library", "foret" or "forêt" => "Forest", "sanctuaire" => "Sanctuary",
            _ => value
        };
        row[key] = english;
    }
}
