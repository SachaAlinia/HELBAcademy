using HeroAcademy.Models;
namespace HeroAcademy.DataAccess;

public sealed class MentorRepository : JsonRepository
{
    public MentorRepository(string filePath) : base(filePath) { GetAll(); }
    public List<Mentor> GetAll()
    {
        lock (Gate) { return (List<Mentor>)Read(typeof(List<Mentor>)); }
    }
    public Mentor? GetById(int id)
    {
        foreach (Mentor item in GetAll()) if (item.Id == id) return item;
        return null;
    }
    public void Add(Mentor entity) { ArgumentNullException.ThrowIfNull(entity); AddEntity(entity, typeof(List<Mentor>)); }
    public void Update(Mentor entity) { ArgumentNullException.ThrowIfNull(entity); UpdateEntity(entity, typeof(List<Mentor>)); }
    public void Delete(int id) { DeleteEntity(id, typeof(List<Mentor>)); }
}
