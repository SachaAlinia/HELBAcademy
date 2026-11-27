using HeroAcademy.DataAccess;
using HeroAcademy.Models;
namespace HeroAcademy.BusinessLogic;

public sealed class RoadmapService
{
    private readonly DataStore _store;
    public RoadmapService(DataStore store) { _store = store; }
    public List<string> Export(string folder)
    {
        var exporter = new RoadmapExporter();
        var trainingService = new TrainingService(_store);
        return exporter.Export(folder, _store.Mentors.GetAll(), _store.Disciplines.GetAll(), _store.Venues.GetAll(), trainingService.GetAll());
    }
}
