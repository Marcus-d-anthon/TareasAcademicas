using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TareasAcademicas.Enums;
using TareasAcademicas.Models;
using TareasAcademicas.Services;

namespace TareasAcademicas.ViewModels;

[QueryProperty(nameof(TareaId), "TareaId")]
public partial class TareaDetalleViewModel : BaseViewModel
{
    private readonly ITareasService _tareasService;
    private readonly INavigationService _navigation;
    private readonly IMessageService _alerts;

    [ObservableProperty]
    private Tarea tarea = new();

    private int _tareaId;
    public int TareaId
    {
        get => _tareaId;
        set
        {
            _tareaId = value;
            _ = CargarTareaAsync(value);
        }
    }

    public TareaDetalleViewModel(
        ITareasService tareasService,
        INavigationService navigation,
        IMessageService alerts)
    {
        _tareasService = tareasService;
        _navigation = navigation;
        _alerts = alerts;
        Title = "Detalle de Tarea";
    }

    private async Task CargarTareaAsync(int id)
    {
        var t = await _tareasService.GetByIdAsync(id);
        if (t is not null)
            Tarea = t;
    }

    [RelayCommand]
    public async Task GuardarAsync()
    {
        if (IsBusy) return;

        // Validaciones
        if (string.IsNullOrWhiteSpace(Tarea.Titulo))
        {
            await _alerts.ShowToastAsync("✏️ El título es obligatorio", MessageType.Warning);
            return;
        }

        if (Tarea.Titulo.Trim().Length < 3)
        {
            await _alerts.ShowToastAsync("✏️ El título debe tener al menos 3 caracteres", MessageType.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(Tarea.Descripcion))
        {
            await _alerts.ShowToastAsync("📄 La descripción es obligatoria", MessageType.Warning);
            return;
        }

        if (Tarea.Descripcion.Trim().Length < 5)
        {
            await _alerts.ShowToastAsync("📄 La descripción debe tener al menos 5 caracteres", MessageType.Warning);
            return;
        }

        if (Tarea.FechaEntrega < DateTime.Today)
        {
            await _alerts.ShowToastAsync("📅 La fecha de entrega no puede ser en el pasado", MessageType.Warning);
            return;
        }

        try
        {
            IsBusy = true;
            await _tareasService.UpdateAsync(Tarea);
            await _alerts.ShowToastAsync("✅ Tarea actualizada correctamente", MessageType.Success);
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
    public async Task ToggleCompletadaAsync()
    {
        try
        {
            IsBusy = true;

            // Cargamos fresco desde BD antes de cambiar
            var fresca = await _tareasService.GetByIdAsync(Tarea.Id);
            if (fresca is null) return;

            // Cambiamos el valor directamente
            fresca.Completada = !fresca.Completada;

            // Guardamos en BD
            await _tareasService.UpdateAsync(fresca);

            // Recargamos desde BD para confirmar el cambio
            var confirmada = await _tareasService.GetByIdAsync(Tarea.Id);
            if (confirmada is not null)
                Tarea = confirmada;

            var msg = Tarea.Completada
                ? "✅ Marcada como completada"
                : "⏳ Marcada como pendiente";
            await _alerts.ShowToastAsync(msg, MessageType.Success);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task EliminarAsync()
    {
        var confirmar = await _alerts.ShowConfirmationAsync(
            "Eliminar tarea",
            $"¿Deseas eliminar \"{Tarea.Titulo}\"?",
            "Eliminar", "Cancelar");

        if (!confirmar) return;

        await _tareasService.DeleteAsync(Tarea);
        await _alerts.ShowToastAsync("Tarea eliminada", MessageType.Warning);
        await _navigation.GoBackAsync();
    }

    public async Task SyncTareaAsync()
    {
        var actualizada = await _tareasService.GetByIdAsync(Tarea.Id);
        if (actualizada is not null)
            Tarea = actualizada;
    }
}