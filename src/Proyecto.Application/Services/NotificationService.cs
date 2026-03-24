using Proyecto.Application.Abstractions;
using Proyecto.Application.DTOs;

namespace Proyecto.Application.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repository;

    public NotificationService(INotificationRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<NotificationDto>> ListAsync(CancellationToken cancellationToken = default) =>
        _repository.ListAsync(cancellationToken);
}
