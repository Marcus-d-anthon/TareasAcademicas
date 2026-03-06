using TareasAcademicas.Data;
using TareasAcademicas.Models;

namespace TareasAcademicas.Services;

public class TareasService : ITareasService
{
    private readonly TareasDatabase _database;

    public TareasService(TareasDatabase database)
    {
        _database = database;
    }

    public Task<List<Tarea>> GetAllAsync()
        => Task.FromResult(_database.GetAll());

    public Task<List<Tarea>> GetCompletadasAsync()
        => Task.FromResult(_database.GetCompletadas());

    public Task<Tarea?> GetByIdAsync(int id)
        => Task.FromResult(_database.GetById(id));

    public Task<int> CreateAsync(Tarea tarea)
        => Task.FromResult(_database.Create(tarea));

    public Task<int> UpdateAsync(Tarea tarea)
        => Task.FromResult(_database.Update(tarea));

    public Task<int> DeleteAsync(Tarea tarea)
        => Task.FromResult(_database.Delete(tarea));

    public async Task<int> ToggleCompletadaAsync(Tarea tarea)
    {
        var fresca = _database.GetById(tarea.Id);
        if (fresca is null) return 0;
        fresca.Completada = !fresca.Completada;
        return _database.Update(fresca);
    }
}