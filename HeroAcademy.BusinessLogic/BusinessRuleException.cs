// BusinessLogic / BusinessRuleException.cs
// Transporte les motifs d’un refus métier du service vers la fenêtre qui affiche le message.

namespace HeroAcademy.BusinessLogic;

public sealed class BusinessRuleException : Exception
{
    // Ce constructeur transmet un seul motif à la classe de base Exception.
    public BusinessRuleException(string message) : base(message) { }

    // Les motifs accumulés par la validation apparaîtront chacun sur une ligne du message.
    public BusinessRuleException(List<string> errors) : base(string.Join(Environment.NewLine, errors)) { }
}
