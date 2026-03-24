using Proyecto.Application.Models;

namespace Proyecto.Application.Abstractions;

public interface IAuthRepository
{
    Task<LoginUserRecord?> GetUserForLoginAsync(string username, CancellationToken cancellationToken = default);
}
