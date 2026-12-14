// DataAccess / TrainingRepository.cs
// Accède aux objets Training du fichier JSON associé. JsonRepository prend en charge les
// opérations communes sur disque.

using HeroAcademy.Models;
namespace HeroAcademy.DataAccess;

public sealed class TrainingRepository : JsonRepository
{
    // Le constructeur appelle GetAll pour vérifier que les données du fichier sont lisibles dès
    // le démarrage.
    public TrainingRepository(string filePath) : base(filePath) { GetAll(); }
    public List<Training> GetAll()
    {
        // Le verrou protège la lecture pendant que cette instance du dépôt accède au fichier.
        lock (Gate) { return (List<Training>)Read(typeof(List<Training>)); }
    }
    public Training? GetById(int id)
    {
        foreach (Training item in GetAll()) if (item.Id == id) return item;
        return null;
    }
    // Les opérations ci-dessous délèguent la modification de la liste à la classe de base.
    public void Add(Training entity) { ArgumentNullException.ThrowIfNull(entity); AddEntity(entity, typeof(List<Training>)); }
    public void Update(Training entity) { ArgumentNullException.ThrowIfNull(entity); UpdateEntity(entity, typeof(List<Training>)); }
    public void Delete(int id) { DeleteEntity(id, typeof(List<Training>)); }
}
