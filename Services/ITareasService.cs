using TareasAcademicas.Models;

namespace TareasAcademicas.Services;

public interface ITareasService
{
    Task<List<Tarea>> GetAllAsync();
    Task<List<Tarea>> GetCompletadasAsync();
    Task<Tarea?> GetByIdAsync(int id);
    Task<int> CreateAsync(Tarea tarea);
    Task<int> UpdateAsync(Tarea tarea);
    Task<int> DeleteAsync(Tarea tarea);
    Task<int> ToggleCompletadaAsync(Tarea tarea);
}