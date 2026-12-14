using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace HeroAcademy.DataAccess;

public static class TrainingCsv
{
    public static string[] ReadLines(string path)
    {
        return File.ReadAllLines(path, new UTF8Encoding(false, true));
    }

    // One session per physical line so a broken quote cannot consume the next session.
    public static string[] Fields(string line, string separator)
    {
        using var parser = new TextFieldParser(new StringReader(line));
        parser.SetDelimiters(separator);
        try { return parser.ReadFields() ?? Array.Empty<string>(); }
        catch (MalformedLineException ex) { throw new FormatException("Invalid CSV quoting.", ex); }
    }
}
