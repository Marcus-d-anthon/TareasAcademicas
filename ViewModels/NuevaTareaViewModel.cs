using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TareasAcademicas.Enums;
using TareasAcademicas.Models;
using TareasAcademicas.Services;

namespace TareasAcademicas.ViewModels;

public partial class NuevaTareaViewModel : BaseViewModel
{
    private readonly ITareasService _tareasService;
    private readonly INavigationService _navigation;
    private readonly IMessageService _alerts;

    [ObservableProperty]
    private string titulo = string.Empty;

    [ObservableProperty]
    private string descripcion = string.Empty;

    [ObservableProperty]
    private DateTime fechaEntrega = DateTime.Today.AddDays(7);

    public NuevaTareaViewModel(
        ITareasService tareasService,
        INavigationService navigation,
        IMessageService alerts)
    {
        _tareasService = tareasService;
        _navigation = navigation;
        _alerts = alerts;
        Title = "Nueva Tarea";
    }

    [RelayCommand]
    public async Task GuardarAsync()
    {
        if (IsBusy) return;

        // Validaciones
        if (string.IsNullOrWhiteSpace(Titulo))
        {
            await _alerts.ShowToastAsync("✏️ El título es obligatorio", MessageType.Warning);
            return;
        }

        if (Titulo.Trim().Length < 3)
        {
            await _alerts.ShowToastAsync("✏️ El título debe tener al menos 3 caracteres", MessageType.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(Descripcion))
        {
            await _alerts.ShowToastAsync("📄 La descripción es obligatoria", MessageType.Warning);
            return;
        }

        if (Descripcion.Trim().Length < 5)
        {
            await _alerts.ShowToastAsync("📄 La descripción debe tener al menos 5 caracteres", MessageType.Warning);
            return;
        }

        if (FechaEntrega < DateTime.Today)
        {
            await _alerts.ShowToastAsync("📅 La fecha de entrega no puede ser en el pasado", MessageType.Warning);
            return;
        }

        try
        {
            IsBusy = true;
            var nueva = new Tarea
            {
                Titulo = Titulo.Trim(),
                Descripcion = Descripcion.Trim(),
                FechaEntrega = FechaEntrega,
                FechaCreacion = DateTime.Now,
                Completada = false
            };
            await _tareasService.CreateAsync(nueva);
            await _alerts.ShowToastAsync("✅ Tarea guardada correctamente", MessageType.Success);
            await _navigation.GoBackAsync();
        }
        catch (Exception ex)
        {
            await _alerts.ShowAlertAsync("Error", ex.Message, "Cerrar");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task CancelarAsync()
    {
        await _navigation.GoBackAsync();
    }
}