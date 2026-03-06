using TareasAcademicas.ViewModels;

namespace TareasAcademicas.Views;

public partial class NuevaTareaPage : ContentPage
{
    public NuevaTareaPage(NuevaTareaViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}