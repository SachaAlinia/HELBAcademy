using System.Text;

namespace HeroAcademy.DataAccess;

internal static class SafeFile
{
    // Même précaution pour les données JSON et les feuilles de route CSV.
    // Tant que l'écriture du fichier temporaire n'a pas réussi, l'original reste intact.
    internal static void Write(string path, string contents, Encoding encoding)
    {
        string temporaryPath = path + ".tmp";
        try
        {
            File.WriteAllText(temporaryPath, contents, encoding);
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            // Si le remplacement a échoué, on retire seulement le fichier de travail.
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }
}
