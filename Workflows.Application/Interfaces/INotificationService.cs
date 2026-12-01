namespace Workflows.Application.Interfaces;

using Workflows.Application.Dtos;

/// <summary>
/// Contrato de servicio de aplicación para la emisión, consulta y control de lectura
/// de notificaciones personales y globales dentro de la plataforma.
/// </summary>
public interface INotificationService
{
    IReadOnlyList<NotificationDto> GetUserNotifications(Guid userId, bool onlyUnread = false);
    Task<IReadOnlyList<NotificationDto>> GetUserNotificationsAsync(Guid userId, bool onlyUnread = false, CancellationToken cancellationToken = default);

    IQueryable<NotificationDto> QueryNotifications();

    Task<NotificationDto> SendPersonalNotificationAsync(
        Guid userId,
        string title,
        string message,
        string? referenceUrl = null,
        CancellationToken cancellationToken = default
    );

    Task<NotificationDto> SendGlobalNotificationAsync(
        string title,
        string message,
        string? reference = null,
        CancellationToken cancellationToken = default
    );

    Task MarkAsReadAsync(Guid notificationId, CancellationToken cancellationToken = default);
    Task MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default);
}
