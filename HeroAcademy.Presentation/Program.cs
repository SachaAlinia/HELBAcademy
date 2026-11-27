using HeroAcademy.BusinessLogic;

namespace HeroAcademy.Presentation;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            var academy = new Academy(Path.Combine(AppContext.BaseDirectory, "Data"));
            Application.Run(new MainForm(academy));
        }
        catch (Exception exception)
        {
            Messages.Show(exception);
        }
    }
}
