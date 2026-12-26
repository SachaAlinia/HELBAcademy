using System.Text;

namespace HeroAcademy.DataAccess;

// F7. Le service fournit les lignes dans l'ordre voulu. Le dépôt s'occupe du format Excel.
public static class CsvFile
{
    public static bool ExistsMatching(string folder, string searchPattern)
    {
        try
        {
            return Directory.GetFiles(folder, searchPattern).Length > 0;
        }
        catch (DirectoryNotFoundException)
        {
            return false;
        }
    }

    public static void Write(string path, List<string[]> rows)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(rows);
        string fullPath = Path.GetFullPath(path);
        string? directory = Path.GetDirectoryName(fullPath);
        if (directory != null)
        {
            Directory.CreateDirectory(directory);
        }

        var output = new StringBuilder();
        foreach (string[] row in rows)
        {
            var cells = new List<string>();
            foreach (string value in row)
            {
                cells.Add(Cell(value));
            }
            output.Append(string.Join(";", cells));
            output.Append("\r\n");
        }

        // La marque BOM permet à Excel de reconnaître l'UTF-8 et d'afficher les accents.
        var utf8WithBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        SafeFile.Write(fullPath, output.ToString(), utf8WithBom);
    }

    private static string Cell(string value)
    {
        // Un nom qui commence par =, +, - ou @ pourrait être interprété comme une formule.
        string trimmed = value.TrimStart();
        if (trimmed.Length > 0 && "=+-@".Contains(trimmed[0]))
        {
            value = "'" + value;
        }

        // Les guillemets protègent les points-virgules du texte. Un guillemet
        // à l'intérieur d'une cellule doit lui-même être doublé.
        string escaped = value.Replace("\"", "\"\"");
        return "\"" + escaped + "\"";
    }
}
