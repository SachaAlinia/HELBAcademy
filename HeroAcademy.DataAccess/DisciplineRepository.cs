using HeroAcademy.Models;
namespace HeroAcademy.DataAccess;

public sealed class DisciplineRepository : JsonRepository
{
    public DisciplineRepository(string filePath) : base(filePath) { GetAll(); }
    public List<Discipline> GetAll()
    {
        lock (Gate) { return (List<Discipline>)Read(typeof(List<Discipline>)); }
    }
    public Discipline? GetById(int id)
    {
        foreach (Discipline item in GetAll()) if (item.Id == id) return item;
        return null;
    }
    public void Add(Discipline entity) { ArgumentNullException.ThrowIfNull(entity); AddEntity(entity, typeof(List<Discipline>)); }
    public void Update(Discipline entity) { ArgumentNullException.ThrowIfNull(entity); UpdateEntity(entity, typeof(List<Discipline>)); }
    public void Delete(int id) { DeleteEntity(id, typeof(List<Discipline>)); }
}
