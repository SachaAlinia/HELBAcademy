using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace HeroAcademy.DataAccess;

// L'import utilise des identifiants. Il a donc un format différent des feuilles de route.
public static class TrainingCsv
{
    public static string[] ReadLines(string path)
    {
        return File.ReadAllLines(path, new UTF8Encoding(false, true));
    }

    public static string[] Fields(string line, string separator)
    {
        // Le lecteur CSV fourni par .NET comprend les champs entre guillemets.
        // On lui donne une seule ligne pour qu'un guillemet oublié ne masque pas la suivante.
        using var parser = new TextFieldParser(new StringReader(line));
        parser.SetDelimiters(separator);
        try
        {
            return parser.ReadFields() ?? Array.Empty<string>();
        }
        catch (MalformedLineException ex)
        {
            throw new FormatException("Invalid CSV quoting.", ex);
        }
    }
}
