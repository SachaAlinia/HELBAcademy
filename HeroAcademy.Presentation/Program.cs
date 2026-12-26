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
            // Le dossier Data est à côté de l'exécutable, quel que soit le dossier de lancement.
            // Le menu transmet ensuite cette unique académie aux autres fenêtres.
            string dataDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
            var academy = new Academy(dataDirectory);
            // La boucle WinForms traite les événements jusqu'à la fermeture du menu.
            Application.Run(new MainForm(academy));
        }
        catch (Exception exception)
        {
            // Par exemple, un JSON invalide peut empêcher l'ouverture du menu.
            Messages.Show(exception);
        }
    }
}
