using Proyecto.Application.DTOs;

namespace Proyecto.Application.Abstractions;

public interface INotificationRepository
{
    Task<IReadOnlyList<NotificationDto>> ListAsync(CancellationToken cancellationToken = default);
}
