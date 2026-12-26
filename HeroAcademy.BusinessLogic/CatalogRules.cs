using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

// R8 et R9 sont communes aux mentors, aux disciplines et aux lieux.
internal static class CatalogRules
{
    internal static bool Matches(string value, string query)
    {
        return value.Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    internal static bool SameName(string name, string otherName)
    {
        return string.Equals(name, otherName.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    internal static void CheckUnused(List<Training> sessions, CalendarScope scope, int id)
    {
        // R9 protège l'historique. Une séance annulée peut encore être réactivée.
        foreach (Training session in sessions)
        {
            if (Timetable.Matches(session, scope, id))
            {
                string kind = scope.ToString().ToLowerInvariant();
                throw new BusinessRuleException($"R9: This {kind} is referenced by training #{session.Id}, " +
                                                "including cancelled sessions, and cannot be deleted.");
            }
        }
    }
}
