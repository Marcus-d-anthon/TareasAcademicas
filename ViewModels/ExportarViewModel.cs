using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TareasAcademicas.Enums;
using TareasAcademicas.Services;

namespace TareasAcademicas.ViewModels;

public partial class ExportarViewModel : BaseViewModel
{
    private readonly IFileExportService _exportService;
    private readonly IMessageService _alerts;

    [ObservableProperty]
    private string rutaDirectorio = string.Empty;

    [ObservableProperty]
    private string rutaArchivo = string.Empty;

    [ObservableProperty]
    private string contenidoArchivo = string.Empty;

    [ObservableProperty]
    private bool archivoExiste = false;

    public ExportarViewModel(IFileExportService exportService, IMessageService alerts)
    {
        _exportService = exportService;
        _alerts = alerts;
        Title = "Exportar Tareas";
    }

    // Se llama desde OnAppearing de la página
    public async Task InicializarAsync()
    {
        RutaDirectorio = FileSystem.AppDataDirectory;
        RutaArchivo = _exportService.GetRutaArchivo();
        ArchivoExiste = File.Exists(RutaArchivo);

        if (ArchivoExiste)
            ContenidoArchivo = await _exportService.LeerArchivoExportadoAsync();
        else
            ContenidoArchivo = "(Aún no se ha generado el archivo. Pulsa Exportar.)";
    }

    [RelayCommand]
    public async Task ExportarAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            await _exportService.ExportarCompletadasAsync();
            ArchivoExiste = true;
            RutaArchivo = _exportService.GetRutaArchivo();
            ContenidoArchivo = await _exportService.LeerArchivoExportadoAsync();
            await _alerts.ShowToastAsync("✅ Archivo exportado correctamente", MessageType.Success);
        }
        catch (Exception ex)
        {
            await _alerts.ShowAlertAsync("Error al exportar", ex.Message, "Cerrar");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task LeerArchivoAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            ArchivoExiste = File.Exists(_exportService.GetRutaArchivo());
            ContenidoArchivo = await _exportService.LeerArchivoExportadoAsync();
        }
        catch (Exception ex)
        {
            await _alerts.ShowAlertAsync("Error al leer", ex.Message, "Cerrar");
        }
        finally
        {
            IsBusy = false;
        }
    }
}