// Presentation / Messages.cs
// Centralise les boîtes de dialogue et le traitement des exceptions déclenchées par les actions
// des fenêtres.

using HeroAcademy.BusinessLogic;

namespace HeroAcademy.Presentation;

internal static class Messages
{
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
        // Le type d’exception détermine le titre et l’icône du message présenté à l’utilisateur.
        bool rule = exception is BusinessRuleException;
        MessageBox.Show(exception.Message, rule ? "Please review the academy rules" : "Academy error",
        MessageBoxButtons.OK, rule ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
    }

    // Renvoie vrai uniquement après la confirmation explicite dans la boîte de dialogue.
    public static bool ConfirmDelete(string description)
    {
        return MessageBox.Show("Delete " + description + "?", "Confirm deletion",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
