using HeroAcademy.Models;
namespace HeroAcademy.DataAccess;

public sealed class VenueRepository : JsonRepository
{
    public VenueRepository(string filePath) : base(filePath) { GetAll(); }
    public List<Venue> GetAll()
    {
        lock (Gate) { return (List<Venue>)Read(typeof(List<Venue>)); }
    }
    public Venue? GetById(int id)
    {
        foreach (Venue item in GetAll()) if (item.Id == id) return item;
        return null;
    }
    public void Add(Venue entity) { ArgumentNullException.ThrowIfNull(entity); AddEntity(entity, typeof(List<Venue>)); }
    public void Update(Venue entity) { ArgumentNullException.ThrowIfNull(entity); UpdateEntity(entity, typeof(List<Venue>)); }
    public void Delete(int id) { DeleteEntity(id, typeof(List<Venue>)); }
}
