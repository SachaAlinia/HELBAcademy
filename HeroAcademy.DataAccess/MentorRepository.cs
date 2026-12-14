// DataAccess / MentorRepository.cs
// Accède aux objets Mentor du fichier JSON associé. JsonRepository prend en charge les
// opérations communes sur disque.

using HeroAcademy.Models;
namespace HeroAcademy.DataAccess;

public sealed class MentorRepository : JsonRepository
{
    // Le constructeur appelle GetAll pour vérifier que les données du fichier sont lisibles dès
    // le démarrage.
    public MentorRepository(string filePath) : base(filePath) { GetAll(); }
    public List<Mentor> GetAll()
    {
        // Le verrou protège la lecture pendant que cette instance du dépôt accède au fichier.
        lock (Gate) { return (List<Mentor>)Read(typeof(List<Mentor>)); }
    }
    public Mentor? GetById(int id)
    {
        foreach (Mentor item in GetAll()) if (item.Id == id) return item;
        return null;
    }
    // Les opérations ci-dessous délèguent la modification de la liste à la classe de base.
    public void Add(Mentor entity) { ArgumentNullException.ThrowIfNull(entity); AddEntity(entity, typeof(List<Mentor>)); }
    public void Update(Mentor entity) { ArgumentNullException.ThrowIfNull(entity); UpdateEntity(entity, typeof(List<Mentor>)); }
    public void Delete(int id) { DeleteEntity(id, typeof(List<Mentor>)); }
}
