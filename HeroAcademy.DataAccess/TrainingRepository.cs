using HeroAcademy.Models;

namespace HeroAcademy.DataAccess;

// Le motif peut manquer dans un ancien fichier. La règle R10 le vérifie à l'annulation.
public sealed class TrainingRepository : JsonRepository
{
    public TrainingRepository(string filePath)
        : base(filePath, typeof(List<Training>),
            "Id", "DisciplineId", "MentorId", "VenueId", "WeekDay", "StartTime", "EndTime", "Status")
    {
    }

    public List<Training> GetAll()
    {
        return (List<Training>)Read();
    }

    public Training? GetById(int id)
    {
        foreach (Training item in GetAll())
        {
            if (item.Id == id)
            {
                return item;
            }
        }
        return null;
    }

    // Les opérations ci-dessous délèguent la modification de la liste à la classe de base.
    public void Add(Training entity)
    {
        AddEntity(entity);
    }

    public void Update(Training entity)
    {
        UpdateEntity(entity);
    }

    public void Delete(int id)
    {
        DeleteEntity(id);
    }
}
