using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto.Application.Authorization;
using Proyecto.Application.DTOs;
using Proyecto.Application.Services;

namespace Proyecto.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NotificationDto>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await _notificationService.ListAsync(cancellationToken);
        return Ok(items);
    }
}
