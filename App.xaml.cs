namespace TareasAcademicas;

public partial class App : Application
{
    public IServiceProvider Services { get; }

    public App(IServiceProvider services)
    {
        InitializeComponent();
        Services = services;

        var nombre = Preferences.Get("nombre_estudiante", string.Empty);

        if (string.IsNullOrEmpty(nombre))
            MainPage = new Views.BienvenidaPage();
        else
            MainPage = services.GetRequiredService<AppShell>();
    }
}