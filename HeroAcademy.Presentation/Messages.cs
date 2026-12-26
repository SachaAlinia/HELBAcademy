using HeroAcademy.BusinessLogic;

namespace HeroAcademy.Presentation;

internal static class Messages
{
    // Action représente une méthode sans paramètre, par exemple SaveCurrent.
    // Les fenêtres partagent ce try/catch et peuvent vérifier si l'opération a réussi.
    public static bool Run(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception exception)
        {
            Show(exception);
            return false;
        }
    }

    public static void Show(Exception exception)
    {
        // Un avertissement invite à corriger la fiche. Une erreur signale un problème technique.
        if (exception is BusinessRuleException)
        {
            MessageBox.Show(exception.Message, "Please review the academy rules",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else
        {
            MessageBox.Show(exception.Message, "Academy error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public static bool ConfirmDelete(string description)
    {
        DialogResult answer = MessageBox.Show("Delete " + description + "?", "Confirm deletion",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        return answer == DialogResult.Yes;
    }
}
