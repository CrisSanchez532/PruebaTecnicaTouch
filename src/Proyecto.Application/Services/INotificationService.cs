using Proyecto.Application.DTOs;

namespace Proyecto.Application.Services;

public interface INotificationService
{
    Task<IReadOnlyList<NotificationDto>> ListAsync(CancellationToken cancellationToken = default);
}
