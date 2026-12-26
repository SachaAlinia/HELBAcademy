using HeroAcademy.Models;

namespace HeroAcademy.DataAccess;

// Le surnom est facultatif. Tous les autres champs du mentor sont obligatoires.
public sealed class MentorRepository : JsonRepository
{
    public MentorRepository(string filePath)
        : base(filePath, typeof(List<Mentor>),
            "Id", "Name", "HeroClass", "Level", "MaxEndurance")
    {
    }

    public List<Mentor> GetAll()
    {
        return (List<Mentor>)Read();
    }

    public Mentor? GetById(int id)
    {
        foreach (Mentor item in GetAll())
        {
            if (item.Id == id)
            {
                return item;
            }
        }
        return null;
    }

    // Les opérations ci-dessous délèguent la modification de la liste à la classe de base.
    public void Add(Mentor entity)
    {
        AddEntity(entity);
    }

    public void Update(Mentor entity)
    {
        UpdateEntity(entity);
    }

    public void Delete(int id)
    {
        DeleteEntity(id);
    }
}
