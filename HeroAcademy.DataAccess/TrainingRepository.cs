using HeroAcademy.Models;
namespace HeroAcademy.DataAccess;

public sealed class TrainingRepository : JsonRepository
{
    public TrainingRepository(string filePath) : base(filePath) { GetAll(); }
    public List<Training> GetAll()
    {
        lock (Gate) { return (List<Training>)Read(typeof(List<Training>)); }
    }
    public Training? GetById(int id)
    {
        foreach (Training item in GetAll()) if (item.Id == id) return item;
        return null;
    }
    public void Add(Training entity) { ArgumentNullException.ThrowIfNull(entity); AddEntity(entity, typeof(List<Training>)); }
    public void Update(Training entity) { ArgumentNullException.ThrowIfNull(entity); UpdateEntity(entity, typeof(List<Training>)); }
    public void Delete(int id) { DeleteEntity(id, typeof(List<Training>)); }
}
