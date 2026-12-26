using System.Collections;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using HeroAcademy.Models;

namespace HeroAcademy.DataAccess;

// Les quatre dépôts héritent de cette classe. Seuls le type de liste
// et les champs obligatoires changent d'un fichier à l'autre.
public abstract class JsonRepository
{
    protected static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        WriteIndented = true,
        IgnoreReadOnlyProperties = true, // Les propriétés calculées restent en mémoire.
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Accents lisibles dans le fichier.
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    protected readonly string FilePath;
    private readonly Type _listType;
    private readonly string[] _requiredFields;
    private readonly object _gate = new object();

    protected JsonRepository(string filePath, Type listType, params string[] requiredFields)
    {
        FilePath = Path.GetFullPath(filePath);
        _listType = listType;
        _requiredFields = requiredFields;

        string? directory = Path.GetDirectoryName(FilePath);
        if (directory != null)
        {
            Directory.CreateDirectory(directory);
        }

        // Détecter un fichier abîmé dès l'ouverture de l'académie.
        Read();
    }

    // IList permet de parcourir les quatre sortes de listes avec le même code.
    // Chaque dépôt redonne ensuite le type précis, par exemple List<Mentor>.
    protected IList Read()
    {
        lock (_gate)
        {
            return ReadFile();
        }
    }

    private IList ReadFile()
    {
        if (!File.Exists(FilePath))
        {
            File.WriteAllText(FilePath, "[]");
        }

        try
        {
            // Le lecteur accepte la marque UTF-8 (BOM) et refuse les octets illisibles.
            // Un fichier présent mais vide doit aussi être signalé comme invalide.
            var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true, throwOnInvalidBytes: true);
            using var reader = new StreamReader(FilePath, utf8, detectEncodingFromByteOrderMarks: false);
            JsonArray rows = JsonFormat.ReadRows(reader.ReadToEnd(), _requiredFields);

            var items = rows.Deserialize(_listType, Options) as IList;
            if (items == null)
            {
                throw new JsonException("Expected a list.");
            }
            JsonFormat.CheckRecords(items);
            return items;
        }
        catch (Exception ex) when (ex is JsonException || ex is NotSupportedException ||
                                   ex is InvalidOperationException || ex is FormatException || ex is ArgumentException)
        {
            // Une erreur de contenu interrompt l'opération avant toute réécriture.
            string message = $"The data file '{FilePath}' is invalid. It has not been changed. {ex.Message}";
            throw new InvalidDataException(message, ex);
        }
    }

    private void Write(IList items)
    {
        string json = JsonSerializer.Serialize(items, _listType, Options);
        SafeFile.Write(FilePath, json, new UTF8Encoding(false));
    }

    protected void AddEntity(Entity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        // Le verrou garde la lecture, le choix du numéro et l'écriture ensemble.
        // Deux ajouts via ce dépôt ne peuvent donc pas prendre le même identifiant.
        lock (_gate)
        {
            IList items = ReadFile();
            int maximum = 0;
            foreach (Entity item in items)
            {
                if (item.Id > maximum)
                {
                    maximum = item.Id;
                }
            }

            // Après une suppression, le nombre d'éléments peut être inférieur au dernier Id.
            // checked empêche un numéro négatif si le plus grand entier possible est atteint.
            entity.Id = checked(maximum + 1);
            items.Add(entity);
            Write(items);
        }
    }

    protected void UpdateEntity(Entity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        lock (_gate)
        {
            IList items = ReadFile();
            int index = FindIndex(items, entity.Id);
            items[index] = entity;
            Write(items);
        }
    }

    protected void DeleteEntity(int id)
    {
        lock (_gate)
        {
            IList items = ReadFile();
            int index = FindIndex(items, id);
            items.RemoveAt(index);
            Write(items);
        }
    }

    // La position dans la liste peut changer. On retrouve la ligne grâce à son Id.
    private int FindIndex(IList items, int id)
    {
        int index = 0;
        foreach (Entity item in items)
        {
            if (item.Id == id)
            {
                return index;
            }
            index++;
        }
        throw new InvalidOperationException($"Record #{id} no longer exists in '{FilePath}'.");
    }
}
