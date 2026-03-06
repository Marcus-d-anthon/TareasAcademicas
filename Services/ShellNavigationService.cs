namespace TareasAcademicas.Services;

public class ShellNavigationService : INavigationService
{
    public Task GoToAsync(string route, IDictionary<string, object>? parameters = null)
    {
        return parameters is null
            ? Shell.Current.GoToAsync(route)
            : Shell.Current.GoToAsync(route, parameters);
    }

    public async Task GoToAsync(ShellNavigationState estado, bool animado, IDictionary<string, object> parametros)
    {
        await Shell.Current.GoToAsync(estado, animado, parametros);
    }

    public Task SetRootAsync(string route)
    {
        return Shell.Current.GoToAsync(route);
    }

    public Task GoBackAsync()
    {
        return Shell.Current.GoToAsync("..");
    }
}