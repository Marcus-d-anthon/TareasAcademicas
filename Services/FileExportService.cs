namespace TareasAcademicas.Services;

public class FileExportService : IFileExportService
{
    private const string NombreArchivo = "tareas_completadas.txt";
    private readonly ITareasService _tareasService;

    public FileExportService(ITareasService tareasService)
    {
        _tareasService = tareasService;
    }

    public string GetRutaArchivo()
        => Path.Combine(FileSystem.AppDataDirectory, NombreArchivo);

    public async Task<string> ExportarCompletadasAsync()
    {
        var completadas = await _tareasService.GetCompletadasAsync();
        var ruta = GetRutaArchivo();

        using var writer = new StreamWriter(ruta, append: false);

        await writer.WriteLineAsync("================================================");
        await writer.WriteLineAsync("       TAREAS ACADÉMICAS COMPLETADAS");
        await writer.WriteLineAsync($"       Exportado: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        await writer.WriteLineAsync("================================================");
        await writer.WriteLineAsync();

        if (completadas.Count == 0)
        {
            await writer.WriteLineAsync("(No hay tareas completadas)");
        }
        else
        {
            int num = 1;
            foreach (var tarea in completadas)
            {
                await writer.WriteLineAsync($"Tarea #{num++}");
                await writer.WriteLineAsync($"  Título      : {tarea.Titulo}");
                await writer.WriteLineAsync($"  Descripción : {tarea.Descripcion}");
                await writer.WriteLineAsync($"  Entrega     : {tarea.FechaEntregaFormateada}");
                await writer.WriteLineAsync($"  Estado      : {tarea.EstadoTexto}");
                await writer.WriteLineAsync("------------------------------------------------");
            }
        }

        await writer.WriteLineAsync();
        await writer.WriteLineAsync($"Total completadas: {completadas.Count}");

        return ruta;
    }

    public async Task<string> LeerArchivoExportadoAsync()
    {
        var ruta = GetRutaArchivo();
        if (!File.Exists(ruta))
            return "(El archivo no existe aún. Primero exporta las tareas completadas.)";

        return await File.ReadAllTextAsync(ruta);
    }
}