using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using TareasAcademicas.Enums;

namespace TareasAcademicas.Services;

public sealed class MessageService : IMessageService
{
    private CancellationTokenSource? _loadingCancellationTokenSource;

    private static Page? GetCurrentPage()
    {
        var windowPage = Application.Current?.Windows.FirstOrDefault()?.Page;
        if (windowPage is null) return null;

        Page currentPage = windowPage;

        if (currentPage is FlyoutPage flyoutPage)
            currentPage = flyoutPage.Detail;

        if (currentPage is NavigationPage navigationPage)
            currentPage = navigationPage.CurrentPage ?? currentPage;

        if (currentPage is Shell shell)
            currentPage = shell.CurrentPage ?? currentPage;

        var modalStack = currentPage.Navigation.ModalStack;
        if (modalStack.Count > 0)
            currentPage = modalStack[^1];

        return currentPage;
    }

    private static ToastDuration GetToastDuration(int seconds)
        => seconds <= 2 ? ToastDuration.Short : ToastDuration.Long;

    private static TimeSpan GetSnackbarDuration(int seconds)
        => TimeSpan.FromSeconds(Math.Max(1, seconds));

    private static SnackbarOptions GetSnackbarVisualOptions(MessageType messageType)
        => messageType switch
        {
            MessageType.Success => new SnackbarOptions
            {
                BackgroundColor = Colors.Green,
                TextColor = Colors.White,
                ActionButtonTextColor = Colors.White,
                CornerRadius = new CornerRadius(8)
            },
            MessageType.Warning => new SnackbarOptions
            {
                BackgroundColor = Colors.Orange,
                TextColor = Colors.White,
                ActionButtonTextColor = Colors.White,
                CornerRadius = new CornerRadius(8)
            },
            MessageType.Error => new SnackbarOptions
            {
                BackgroundColor = Colors.Red,
                TextColor = Colors.White,
                ActionButtonTextColor = Colors.White,
                CornerRadius = new CornerRadius(8)
            },
            _ => new SnackbarOptions
            {
                BackgroundColor = Colors.DodgerBlue,
                TextColor = Colors.White,
                ActionButtonTextColor = Colors.White,
                CornerRadius = new CornerRadius(8)
            }
        };

    public Task HideLoadingAsync()
    {
        _loadingCancellationTokenSource?.Cancel();
        _loadingCancellationTokenSource?.Dispose();
        _loadingCancellationTokenSource = null;
        return Task.CompletedTask;
    }

    public Task ShowAlertAsync(string title, string message, string acceptText = "OK")
        => MainThread.InvokeOnMainThreadAsync(async () =>
        {
            var page = GetCurrentPage();
            if (page is null) return;
            await page.DisplayAlertAsync(title, message, acceptText);
        });

    public Task<bool> ShowConfirmationAsync(string title, string message,
        string acceptText = "Aceptar", string cancelText = "Cancelar")
        => MainThread.InvokeOnMainThreadAsync(async () =>
        {
            var page = GetCurrentPage();
            if (page is null) return false;
            return await page.DisplayAlertAsync(title, message, acceptText, cancelText);
        });

    public Task ShowLoadingAsync(string message = "Cargando...")
        => MainThread.InvokeOnMainThreadAsync(async () =>
        {
            _loadingCancellationTokenSource?.Cancel();
            _loadingCancellationTokenSource?.Dispose();
            _loadingCancellationTokenSource = new CancellationTokenSource();

            var snackbar = Snackbar.Make(
                message,
                duration: TimeSpan.FromDays(1),
                visualOptions: new SnackbarOptions
                {
                    BackgroundColor = Colors.DarkBlue,
                    TextColor = Colors.White,
                    ActionButtonTextColor = Colors.White,
                    CornerRadius = new CornerRadius(8)
                });

            try
            {
                await snackbar.Show(_loadingCancellationTokenSource.Token);
            }
            catch (OperationCanceledException) { }
        });

    public Task ShowSnackbarAsync(string message,
        MessageType messageType = MessageType.Info, int durationSeconds = 5)
        => MainThread.InvokeOnMainThreadAsync(async () =>
        {
            var snackbar = Snackbar.Make(
                message,
                duration: GetSnackbarDuration(durationSeconds),
                visualOptions: GetSnackbarVisualOptions(messageType));
            await snackbar.Show();
        });

    public Task ShowToastAsync(string message,
        MessageType messageType = MessageType.Info, int durationSeconds = 3)
        => MainThread.InvokeOnMainThreadAsync(async () =>
        {
            var toast = Toast.Make(message, GetToastDuration(durationSeconds), textSize: 14);
            await toast.Show();
        });
}