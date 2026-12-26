using HeroAcademy.Models;

namespace HeroAcademy.DataAccess;

// Le dépôt lit les lieux. Le nombre d’heures réservées dépend des séances.
public sealed class VenueRepository : JsonRepository
{
    public VenueRepository(string filePath)
        : base(filePath, typeof(List<Venue>),
            "Id", "Name", "Type", "Capacity")
    {
    }

    public List<Venue> GetAll()
    {
        return (List<Venue>)Read();
    }

    public Venue? GetById(int id)
    {
        foreach (Venue item in GetAll())
        {
            if (item.Id == id)
            {
                return item;
            }
        }
        return null;
    }

    // Les opérations ci-dessous délèguent la modification de la liste à la classe de base.
    public void Add(Venue entity)
    {
        AddEntity(entity);
    }

    public void Update(Venue entity)
    {
        UpdateEntity(entity);
    }

    public void Delete(int id)
    {
        DeleteEntity(id);
    }
}
