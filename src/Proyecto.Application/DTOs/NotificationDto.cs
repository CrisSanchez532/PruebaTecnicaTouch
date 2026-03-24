namespace Proyecto.Application.DTOs;

public record NotificationDto(
    int Id,
    int? ProductoId,
    string? Mensaje,
    DateTime Fecha,
    bool Leido);
