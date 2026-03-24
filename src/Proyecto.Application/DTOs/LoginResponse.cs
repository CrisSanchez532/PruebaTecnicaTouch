namespace Proyecto.Application.DTOs;

public record LoginResponse(string AccessToken, DateTime ExpiresAtUtc, string Username, string Role);
