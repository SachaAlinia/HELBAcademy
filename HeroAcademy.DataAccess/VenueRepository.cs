// DataAccess / VenueRepository.cs
// Accède aux objets Venue du fichier JSON associé. JsonRepository prend en charge les opérations
// communes sur disque.

using HeroAcademy.Models;
namespace HeroAcademy.DataAccess;

public sealed class VenueRepository : JsonRepository
{
    // Le constructeur appelle GetAll pour vérifier que les données du fichier sont lisibles dès
    // le démarrage.
    public VenueRepository(string filePath) : base(filePath) { GetAll(); }
    public List<Venue> GetAll()
    {
        // Le verrou protège la lecture pendant que cette instance du dépôt accède au fichier.
        lock (Gate) { return (List<Venue>)Read(typeof(List<Venue>)); }
    }
    public Venue? GetById(int id)
    {
        foreach (Venue item in GetAll()) if (item.Id == id) return item;
        return null;
    }
    // Les opérations ci-dessous délèguent la modification de la liste à la classe de base.
    public void Add(Venue entity) { ArgumentNullException.ThrowIfNull(entity); AddEntity(entity, typeof(List<Venue>)); }
    public void Update(Venue entity) { ArgumentNullException.ThrowIfNull(entity); UpdateEntity(entity, typeof(List<Venue>)); }
    public void Delete(int id) { DeleteEntity(id, typeof(List<Venue>)); }
}
