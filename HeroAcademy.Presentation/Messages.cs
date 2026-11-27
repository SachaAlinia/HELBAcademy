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
        bool rule = exception is BusinessRuleException;
        MessageBox.Show(exception.Message, rule ? "Please review the academy rules" : "Academy error",
        MessageBoxButtons.OK, rule ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
    }

    public static bool ConfirmDelete(string description)
    {
        return MessageBox.Show("Delete " + description + "?", "Confirm deletion",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
