namespace HeroAcademy.BusinessLogic;

public sealed class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
    public BusinessRuleException(List<string> errors) : base(string.Join(Environment.NewLine, errors)) { }
}
