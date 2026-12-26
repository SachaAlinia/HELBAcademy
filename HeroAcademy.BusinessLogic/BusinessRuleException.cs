namespace HeroAcademy.BusinessLogic;

// Une règle refusée est un problème que l'utilisateur peut corriger dans la fiche.
public sealed class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }

    // Les motifs accumulés par la validation apparaîtront chacun sur une ligne du message.
    public BusinessRuleException(List<string> errors) : base(string.Join(Environment.NewLine, errors))
    {
    }

    // On vérifie tout ce qui peut l'être, puis on présente les erreurs en une seule fois.
    internal static void ThrowIfAny(List<string> errors)
    {
        if (errors.Count > 0)
        {
            throw new BusinessRuleException(errors);
        }
    }
}
