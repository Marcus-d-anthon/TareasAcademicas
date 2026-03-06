using TareasAcademicas.ViewModels;

namespace TareasAcademicas.Views;

public partial class ExportarPage : ContentPage
{
    public ExportarPage(ExportarViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ExportarViewModel vm)
            await vm.InicializarAsync();
    }
}