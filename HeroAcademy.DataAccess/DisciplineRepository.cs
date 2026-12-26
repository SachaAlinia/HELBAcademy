using HeroAcademy.Models;

namespace HeroAcademy.DataAccess;

// Les champs de la discipline décrivent le groupe et le lieu à prévoir.
public sealed class DisciplineRepository : JsonRepository
{
    public DisciplineRepository(string filePath)
        : base(filePath, typeof(List<Discipline>),
            "Id", "Name", "HeroClass", "Apprentices", "RequiredVenue", "HoursPerWeek")
    {
    }

    public List<Discipline> GetAll()
    {
        return (List<Discipline>)Read();
    }

    public Discipline? GetById(int id)
    {
        foreach (Discipline item in GetAll())
        {
            if (item.Id == id)
            {
                return item;
            }
        }
        return null;
    }

    // Les opérations ci-dessous délèguent la modification de la liste à la classe de base.
    public void Add(Discipline entity)
    {
        AddEntity(entity);
    }

    public void Update(Discipline entity)
    {
        UpdateEntity(entity);
    }

    public void Delete(int id)
    {
        DeleteEntity(id);
    }
}
