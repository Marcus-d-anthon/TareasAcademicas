using SQLite;
using TareasAcademicas.Models;

namespace TareasAcademicas.Data;

public class TareasDatabase
{
    private readonly string _dbPath;

    public TareasDatabase()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "tareas.db3");
        using var db = new SQLiteConnection(_dbPath);
        db.CreateTable<Tarea>();
    }

    public List<Tarea> GetAll()
    {
        using var db = new SQLiteConnection(_dbPath);
        return db.Table<Tarea>().ToList();
    }

    public List<Tarea> GetCompletadas()
    {
        using var db = new SQLiteConnection(_dbPath);
        return db.Table<Tarea>().Where(t => t.Completada).ToList();
    }

    public Tarea? GetById(int id)
    {
        using var db = new SQLiteConnection(_dbPath);
        return db.Table<Tarea>().Where(t => t.Id == id).FirstOrDefault();
    }

    public int Create(Tarea tarea)
    {
        using var db = new SQLiteConnection(_dbPath);
        return db.Insert(tarea);
    }

    public int Update(Tarea tarea)
    {
        using var db = new SQLiteConnection(_dbPath);
        return db.Update(tarea);
    }

    public int Delete(Tarea tarea)
    {
        using var db = new SQLiteConnection(_dbPath);
        return db.Delete(tarea);
    }
}