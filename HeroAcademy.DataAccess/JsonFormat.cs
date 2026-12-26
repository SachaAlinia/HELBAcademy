using System.Collections;
using System.Text.Json;
using System.Text.Json.Nodes;
using HeroAcademy.Models;

namespace HeroAcademy.DataAccess;

// Ces contrôles portent sur le format du fichier. Les conflits d'horaire
// et les autres règles de l'académie restent dans BusinessLogic.
internal static class JsonFormat
{
    internal static JsonArray ReadRows(string text, string[] requiredFields)
    {
        // Les clés sont comparées sans tenir compte des majuscules. Le lecteur
        // refuse aussi les doublons tels que « Id » et « id » dans un même objet.
        var options = new JsonNodeOptions { PropertyNameCaseInsensitive = true };
        var rows = JsonNode.Parse(text, options) as JsonArray;
        if (rows == null)
        {
            throw new JsonException("Expected an array.");
        }

        foreach (JsonNode? node in rows)
        {
            var row = node as JsonObject;
            if (row == null)
            {
                throw new JsonException("Expected an object for each record.");
            }

            // L'exemple de l'énoncé utilise Jour et Statut. On traduit en mémoire
            // pour pouvoir aussi lire les fichiers qui utilisent WeekDay et Status.
            Rename(row, "Jour", "WeekDay");
            Rename(row, "Statut", "Status");
            Translate(row, "WeekDay");
            Translate(row, "Status");
            Translate(row, "HeroClass");
            Translate(row, "Type");
            Translate(row, "RequiredVenue");

            // Sans cette vérification, les valeurs par défaut du modèle pourraient
            // masquer un champ oublié, par exemple StartTime qui vaut 8 h par défaut.
            foreach (string field in requiredFields)
            {
                if (row[field] == null)
                {
                    throw new JsonException($"Required field '{field}' is missing or null.");
                }
            }
        }
        return rows;
    }

    private static void Rename(JsonObject row, string oldName, string newName)
    {
        if (!row.ContainsKey(oldName))
        {
            return;
        }
        if (row.ContainsKey(newName))
        {
            throw new JsonException($"Both '{oldName}' and '{newName}' are present.");
        }

        JsonNode? value = row[oldName];
        row.Remove(oldName);
        row[newName] = value;
    }

    private static void Translate(JsonObject row, string field)
    {
        if (!row.ContainsKey(field))
        {
            return;
        }

        string? value = row[field]?.GetValue<string>();
        if (value == null)
        {
            throw new JsonException($"'{field}' must be an enum name.");
        }
        row[field] = EnglishName(value);
    }

    private static string EnglishName(string value)
    {
        switch (value.ToLowerInvariant())
        {
            case "lundi": return "Monday";
            case "mardi": return "Tuesday";
            case "mercredi": return "Wednesday";
            case "jeudi": return "Thursday";
            case "vendredi": return "Friday";
            case "planifie":
            case "planifié": return "Planned";
            case "annule":
            case "annulé": return "Cancelled";
            case "guerrier": return "Warrior";
            case "rodeur":
            case "rôdeur": return "Ranger";
            case "clerc": return "Cleric";
            case "arene":
            case "arène": return "Arena";
            case "bibliotheque":
            case "bibliothèque": return "Library";
            case "foret":
            case "forêt": return "Forest";
            case "sanctuaire": return "Sanctuary";
            default: return value;
        }
    }

    internal static void CheckRecords(IList records)
    {
        // Un identifiant en double rendrait les liens entre les fichiers ambigus.
        var ids = new HashSet<int>();
        foreach (Entity record in records)
        {
            if (record.Id < 1 || ids.Contains(record.Id))
            {
                throw new JsonException("Identifiers must be positive and unique.");
            }
            ids.Add(record.Id);
            CheckValues(record);
        }
    }

    // Après désérialisation, vérifier aussi les textes facultatifs et les énumérations.
    private static void CheckValues(Entity record)
    {
        if (record is Mentor mentor)
        {
            if (mentor.Name == null || mentor.Nickname == null || !Enum.IsDefined(mentor.HeroClass))
            {
                throw new JsonException("Mentor text or hero class is invalid.");
            }
        }
        else if (record is Discipline discipline)
        {
            bool validClass = Enum.IsDefined(discipline.HeroClass);
            bool validType = Enum.IsDefined(discipline.RequiredVenue);
            if (discipline.Name == null || !validClass || !validType)
            {
                throw new JsonException("Discipline name or enum is invalid.");
            }
        }
        else if (record is Venue venue)
        {
            if (venue.Name == null || !Enum.IsDefined(venue.Type))
            {
                throw new JsonException("Venue name or type is invalid.");
            }
        }
        else if (record is Training training)
        {
            bool validDay = Enum.IsDefined(training.WeekDay);
            bool validStatus = Enum.IsDefined(training.Status);
            if (training.CancellationReason == null || !validDay || !validStatus)
            {
                throw new JsonException("Training reason or enum is invalid.");
            }
        }
    }
}
