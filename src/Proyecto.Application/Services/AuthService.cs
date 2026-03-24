using Proyecto.Application.Abstractions;
using Proyecto.Application.Authorization;
using Proyecto.Application.DTOs;
using Proyecto.Application.Exceptions;

namespace Proyecto.Application.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(IAuthRepository authRepository, IJwtTokenGenerator jwtTokenGenerator)
    {
        _authRepository = authRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new UnauthorizedException("Usuario y contraseña son obligatorios.");
        }

        var user = await _authRepository.GetUserForLoginAsync(request.Username.Trim(), cancellationToken);
        if (user is null)
        {
            throw new UnauthorizedException("Credenciales inválidas.");
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Credenciales inválidas.");
        }

        string jwtRole;
        try
        {
            jwtRole = RoleMapping.ToJwtRole(user.Rol);
        }
        catch (ArgumentException)
        {
            throw new UnauthorizedException("Credenciales inválidas.");
        }

        var jwt = _jwtTokenGenerator.CreateToken(user.Id, user.Username, jwtRole);
        return new LoginResponse(jwt.Token, jwt.ExpiresAtUtc, user.Username, jwtRole);
    }
}
