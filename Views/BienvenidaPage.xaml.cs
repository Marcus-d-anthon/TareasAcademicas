namespace TareasAcademicas.Views;

public partial class BienvenidaPage : ContentPage
{
    public BienvenidaPage()
    {
        InitializeComponent();
    }

    private async void OnContinuarClicked(object sender, EventArgs e)
    {
        var nombre = NombreEntry.Text?.Trim();
        if (string.IsNullOrEmpty(nombre))
        {
            await DisplayAlert("Campo requerido", "Por favor ingresa tu nombre para continuar.", "OK");
            return;
        }

        // Guardamos el nombre
        Preferences.Set("nombre_estudiante", nombre);

        // Navegamos al shell principal
        Application.Current!.MainPage = new AppShell(
            Handler!.MauiContext!.Services);
    }
}