// Presentation / Program.cs
// Point d’entrée appelé au lancement de l’exécutable WinForms depuis Visual Studio.

using HeroAcademy.BusinessLogic;

namespace HeroAcademy.Presentation;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // WinForms configure l’application avant la construction de la première fenêtre.
        ApplicationConfiguration.Initialize();
        try
        {
            // Le chemin part du dossier de l’exécutable : c’est la copie de Data utilisée
            // pendant cette exécution.
            var academy = new Academy(Path.Combine(AppContext.BaseDirectory, "Data"));
            // Le formulaire reçoit l’académie créée juste avant. La boucle WinForms traite
            // ensuite les événements.
            Application.Run(new MainForm(academy));
        }
        catch (Exception exception)
        {
            Messages.Show(exception);
        }
    }
}
