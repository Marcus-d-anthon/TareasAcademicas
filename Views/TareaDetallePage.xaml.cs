using TareasAcademicas.ViewModels;

namespace TareasAcademicas.Views;

public partial class TareaDetallePage : ContentPage
{
    public TareaDetallePage(TareaDetalleViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        // Notificamos al ViewModel que guarde el estado actual antes de salir
        if (BindingContext is TareaDetalleViewModel vm)
            await vm.SyncTareaAsync();
    }
}