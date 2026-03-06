using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TareasAcademicas.Enums;
using TareasAcademicas.Models;
using TareasAcademicas.Services;

namespace TareasAcademicas.ViewModels;

public partial class TareasListViewModel : BaseViewModel
{
    private readonly ITareasService _tareasService;
    private readonly INavigationService _navigation;
    private readonly IMessageService _alerts;

    private bool _isLoading = false;

    public ObservableCollection<Tarea> Items { get; } = new();

    [ObservableProperty]
    private bool mostrarSoloPendientes = false;

    [ObservableProperty]
    private int totalPendientes = 0;

    [ObservableProperty]
    private int totalCompletadas = 0;

    [ObservableProperty]
    private double progresoGeneral = 0;

    [ObservableProperty]
    private string progresoTexto = "Sin tareas aún";

    public TareasListViewModel(
        ITareasService tareasService,
        INavigationService navigation,
        IMessageService alerts)
    {
        _tareasService = tareasService;
        _navigation = navigation;
        _alerts = alerts;
        var nombre = Preferences.Get("nombre_estudiante", "Estudiante");
        Title = $"👋 Hola, {nombre}";
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        if (_isLoading) return;
        try
        {
            _isLoading = true;
            IsBusy = true;

            var lista = await _tareasService.GetAllAsync();

            var ordenadas = (MostrarSoloPendientes
                ? lista.Where(t => !t.Completada)
                : lista.AsEnumerable())
                .OrderBy(t => t.OrdenSeccion)
                .ThenBy(t => t.FechaEntrega)
                .ToList();

            // Marcar primero de cada sección
            string seccionActual = string.Empty;
            foreach (var t in ordenadas)
            {
                t.EsPrimeroDeSeccion = t.Seccion != seccionActual;
                if (t.EsPrimeroDeSeccion) seccionActual = t.Seccion;
            }

            int pendientes = lista.Count(t => !t.Completada);
            int completadas = lista.Count(t => t.Completada);
            int total = lista.Count;
            double progreso = total > 0 ? (double)completadas / total : 0;
            string texto = total > 0 ? $"{(int)(progreso * 100)}% completado" : "Sin tareas aún";

            MainThread.BeginInvokeOnMainThread(() =>
            {
                TotalPendientes = pendientes;
                TotalCompletadas = completadas;
                ProgresoGeneral = progreso;
                ProgresoTexto = texto;

                Items.Clear();
                foreach (var t in ordenadas)
                    Items.Add(t);
            });
        }
        finally
        {
            _isLoading = false;
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task NuevaTareaAsync()
    {
        await _navigation.GoToAsync(nameof(Views.NuevaTareaPage));
    }

    [RelayCommand]
    public async Task AbrirDetalleAsync(Tarea? tarea)
    {
        if (tarea is null) return;
        await _navigation.GoToAsync(
            nameof(Views.TareaDetallePage),
            new Dictionary<string, object> { ["TareaId"] = tarea.Id });
    }

    [RelayCommand]
    public async Task ToggleCompletadaAsync(Tarea? tarea)
    {
        if (tarea is null) return;
        tarea.Completada = !tarea.Completada;
        await _tareasService.UpdateAsync(tarea);
        await LoadAsync();
        var msg = tarea.Completada
            ? "✅ Marcada como completada"
            : "⏳ Marcada como pendiente";
        await _alerts.ShowToastAsync(msg, MessageType.Success);
    }

    [RelayCommand]
    public async Task EliminarAsync(Tarea? tarea)
    {
        if (tarea is null) return;

        var confirmar = await _alerts.ShowConfirmationAsync(
            "Eliminar tarea",
            $"¿Deseas eliminar \"{tarea.Titulo}\"?",
            "Eliminar", "Cancelar");

        if (!confirmar) return;

        await _tareasService.DeleteAsync(tarea);
        await LoadAsync();
        await _alerts.ShowToastAsync("Tarea eliminada", MessageType.Warning);
    }

    [RelayCommand]
    public async Task ExportarAsync()
    {
        await _navigation.GoToAsync(nameof(Views.ExportarPage));
    }

    partial void OnMostrarSoloPendientesChanged(bool value)
    {
        _ = LoadAsync();
    }
}