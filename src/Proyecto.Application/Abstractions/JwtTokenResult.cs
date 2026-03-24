namespace Proyecto.Application.Abstractions;

public sealed record JwtTokenResult(string Token, DateTime ExpiresAtUtc);
