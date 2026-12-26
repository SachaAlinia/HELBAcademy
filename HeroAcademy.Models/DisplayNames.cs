namespace HeroAcademy.Models;

// Les libellés anglais correspondent aux noms des énumérations.
// Pour traduire l'affichage, on peut modifier ces méthodes sans changer les JSON.
public static class DisplayNames
{
    public static string Of(HeroClass value)
    {
        return value.ToString();
    }

    public static string Of(VenueType value)
    {
        return value.ToString();
    }

    public static string Of(WeekDay value)
    {
        return value.ToString();
    }

    public static string Of(TrainingStatus value)
    {
        return value.ToString();
    }
}
