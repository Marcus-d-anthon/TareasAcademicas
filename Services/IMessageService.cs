using TareasAcademicas.Enums;

namespace TareasAcademicas.Services;

public interface IMessageService
{
    Task ShowToastAsync(string message, MessageType messageType = MessageType.Info, int durationSeconds = 3);
    Task ShowSnackbarAsync(string message, MessageType messageType = MessageType.Info, int durationSeconds = 5);
    Task<bool> ShowConfirmationAsync(string title, string message, string acceptText = "Aceptar", string cancelText = "Cancelar");
    Task ShowAlertAsync(string title, string message, string acceptText = "OK");
    Task ShowLoadingAsync(string message = "Cargando...");
    Task HideLoadingAsync();
}