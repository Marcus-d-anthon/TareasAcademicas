using TareasAcademicas.ViewModels;

namespace TareasAcademicas.Views;

public partial class TareasListPage : ContentPage
{
    public TareasListPage(TareasListViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is TareasListViewModel vm)
            await vm.LoadAsync();
    }
}