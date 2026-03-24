namespace Proyecto.Application.Abstractions;

public interface IJwtTokenGenerator
{
    JwtTokenResult CreateToken(int userId, string username, string role);
}
