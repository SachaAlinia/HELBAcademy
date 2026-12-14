// DataAccess / DisciplineRepository.cs
// Accède aux objets Discipline du fichier JSON associé. JsonRepository prend en charge les
// opérations communes sur disque.

using HeroAcademy.Models;
namespace HeroAcademy.DataAccess;

public sealed class DisciplineRepository : JsonRepository
{
    // Le constructeur appelle GetAll pour vérifier que les données du fichier sont lisibles dès
    // le démarrage.
    public DisciplineRepository(string filePath) : base(filePath) { GetAll(); }
    public List<Discipline> GetAll()
    {
        // Le verrou protège la lecture pendant que cette instance du dépôt accède au fichier.
        lock (Gate) { return (List<Discipline>)Read(typeof(List<Discipline>)); }
    }
    public Discipline? GetById(int id)
    {
        foreach (Discipline item in GetAll()) if (item.Id == id) return item;
        return null;
    }
    // Les opérations ci-dessous délèguent la modification de la liste à la classe de base.
    public void Add(Discipline entity) { ArgumentNullException.ThrowIfNull(entity); AddEntity(entity, typeof(List<Discipline>)); }
    public void Update(Discipline entity) { ArgumentNullException.ThrowIfNull(entity); UpdateEntity(entity, typeof(List<Discipline>)); }
    public void Delete(int id) { DeleteEntity(id, typeof(List<Discipline>)); }
}
