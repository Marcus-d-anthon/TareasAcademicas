namespace TareasAcademicas.Services;

public interface INavigationService
{
    Task GoToAsync(string route, IDictionary<string, object>? parameters = null);
    Task GoToAsync(ShellNavigationState state, bool animate, IDictionary<string, object> parameters);
    Task SetRootAsync(string route);
    Task GoBackAsync();
}