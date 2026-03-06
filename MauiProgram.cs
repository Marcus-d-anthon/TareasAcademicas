using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using TareasAcademicas.Data;
using TareasAcademicas.Services;
using TareasAcademicas.ViewModels;
using TareasAcademicas.Views;

namespace TareasAcademicas;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // ── Base de datos SQLite ──
        builder.Services.AddSingleton<TareasDatabase>();

        // ── Servicios ──
        builder.Services.AddSingleton<ITareasService, TareasService>();
        builder.Services.AddSingleton<IFileExportService, FileExportService>();
        builder.Services.AddSingleton<INavigationService, ShellNavigationService>();
        builder.Services.AddSingleton<IMessageService, MessageService>();

        // ── Shell ──
        builder.Services.AddSingleton<AppShell>(sp => new AppShell(sp));

        // ── ViewModels ──
        builder.Services.AddTransient<BaseViewModel>();
        builder.Services.AddTransient<TareasListViewModel>();
        builder.Services.AddTransient<NuevaTareaViewModel>();
        builder.Services.AddTransient<TareaDetalleViewModel>();
        builder.Services.AddTransient<ExportarViewModel>();

        // ── Views ──
        builder.Services.AddTransient<TareasListPage>();
        builder.Services.AddTransient<NuevaTareaPage>();
        builder.Services.AddTransient<TareaDetallePage>();
        builder.Services.AddTransient<ExportarPage>();

        return builder.Build();
    }
}