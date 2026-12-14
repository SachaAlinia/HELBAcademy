// DataAccess / CsvFile.cs
// Écrit les feuilles de route en CSV lisible par Excel et détecte les exports déjà présents.

using System.Text;
namespace HeroAcademy.DataAccess;

public static class CsvFile
{
    public static bool ExistsMatching(string folder, string searchPattern)
    {
        try
        {
            using IEnumerator<string> files = Directory.EnumerateFiles(folder, searchPattern).GetEnumerator();
            return files.MoveNext();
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
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        var output = new StringBuilder();
        foreach (string[] row in rows)
        {
            for (int column = 0; column < row.Length; column++)
            {
                if (column > 0) output.Append(';');
                output.Append(Cell(row[column]));
            }
            output.Append("\r\n");
        }
        // Écrire d’abord dans un fichier temporaire permet de remplacer la destination après une
        // écriture complète.
        string temporaryPath = fullPath + ".tmp";
        try
        {
            File.WriteAllText(temporaryPath, output.ToString(), new UTF8Encoding(true));
            File.Move(temporaryPath, fullPath, true);
        }
        finally { if (File.Exists(temporaryPath)) File.Delete(temporaryPath); }
    }

    private static string Cell(string value)
    {
        // Quote CSV metacharacters and neutralize spreadsheet formula prefixes,
        // including prefixes concealed by whitespace, tabs or line breaks.
        string trimmed = value.TrimStart();
        if (trimmed.Length > 0 && (trimmed[0] == '=' || trimmed[0] == '+' || trimmed[0] == '-' || trimmed[0] == '@')) value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
