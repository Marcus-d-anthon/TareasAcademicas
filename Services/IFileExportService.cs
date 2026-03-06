namespace TareasAcademicas.Services;

public interface IFileExportService
{
    Task<string> ExportarCompletadasAsync();
    Task<string> LeerArchivoExportadoAsync();
    string GetRutaArchivo();
}