using Moq;
using Proyecto.Application.Abstractions;
using Proyecto.Application.DTOs;
using Proyecto.Application.Exceptions;
using Proyecto.Application.Models;
using Proyecto.Application.Services;

namespace Proyecto.Application.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IAuthRepository> _authRepository = new();
    private readonly Mock<IJwtTokenGenerator> _jwtTokenGenerator = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _sut = new AuthService(_authRepository.Object, _jwtTokenGenerator.Object);
    }

    [Theory]
    [InlineData("", "pass")]
    [InlineData("user", "")]
    [InlineData("   ", "pass")]
    public async Task LoginAsync_WithMissingUsernameOrPassword_ThrowsUnauthorizedException(
        string username,
        string password)
    {
        var request = new LoginRequest(username, password);

        var ex = await Assert.ThrowsAsync<UnauthorizedException>(() => _sut.LoginAsync(request));

        Assert.Equal("Usuario y contraseña son obligatorios.", ex.Message);
        _authRepository.Verify(
            r => r.GetUserForLoginAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenUserNotFound_ThrowsUnauthorizedException()
    {
        _authRepository
            .Setup(r => r.GetUserForLoginAsync("unknown", It.IsAny<CancellationToken>()))
            .ReturnsAsync((LoginUserRecord?)null);

        var ex = await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _sut.LoginAsync(new LoginRequest("unknown", "password")));

        Assert.Equal("Credenciales inválidas.", ex.Message);
        _jwtTokenGenerator.Verify(
            j => j.CreateToken(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordInvalid_ThrowsUnauthorizedException()
    {
        var hash = BCrypt.Net.BCrypt.HashPassword("correct");
        var user = new LoginUserRecord
        {
            Id = 1,
            Username = "user1",
            PasswordHash = hash,
            Rol = "Admin"
        };
        _authRepository
            .Setup(r => r.GetUserForLoginAsync("user1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _sut.LoginAsync(new LoginRequest("user1", "wrong-password")));

        _jwtTokenGenerator.Verify(
            j => j.CreateToken(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsLoginResponse()
    {
        const string plainPassword = "Secret1!";
        var hash = BCrypt.Net.BCrypt.HashPassword(plainPassword);
        var user = new LoginUserRecord
        {
            Id = 7,
            Username = "admin",
            PasswordHash = hash,
            Rol = "Admin"
        };
        _authRepository
            .Setup(r => r.GetUserForLoginAsync("admin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var expires = DateTime.UtcNow.AddHours(2);
        _jwtTokenGenerator
            .Setup(j => j.CreateToken(7, "admin", "Admin"))
            .Returns(new JwtTokenResult("jwt-token", expires));

        var result = await _sut.LoginAsync(new LoginRequest("admin", plainPassword));

        Assert.Equal("jwt-token", result.AccessToken);
        Assert.Equal(expires, result.ExpiresAtUtc);
        Assert.Equal("admin", result.Username);
        Assert.Equal("Admin", result.Role);
        _jwtTokenGenerator.Verify(j => j.CreateToken(7, "admin", "Admin"), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WhenRoleUnknown_ThrowsUnauthorizedException()
    {
        var hash = BCrypt.Net.BCrypt.HashPassword("x");
        var user = new LoginUserRecord
        {
            Id = 1,
            Username = "u",
            PasswordHash = hash,
            Rol = "RolDesconocido"
        };
        _authRepository
            .Setup(r => r.GetUserForLoginAsync("u", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _sut.LoginAsync(new LoginRequest("u", "x")));
    }
}
