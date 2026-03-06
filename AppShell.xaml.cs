using TareasAcademicas.Views;

namespace TareasAcademicas;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(NuevaTareaPage), typeof(NuevaTareaPage));
        Routing.RegisterRoute(nameof(TareaDetallePage), typeof(TareaDetallePage));
        Routing.RegisterRoute(nameof(ExportarPage), typeof(ExportarPage));
    }
}