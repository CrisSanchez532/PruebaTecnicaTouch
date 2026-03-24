using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Proyecto.Application.Abstractions;
using Proyecto.Application.Models;

namespace Proyecto.Infrastructure.Persistence;

public class AuthRepository : IAuthRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public AuthRepository(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<LoginUserRecord?> GetUserForLoginAsync(string username, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenSqlConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            "SP_Login",
            new { Username = username },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<LoginUserRecord>(command);
    }

    private async Task<SqlConnection> OpenSqlConnectionAsync(CancellationToken cancellationToken)
    {
        var connection = _connectionFactory.CreateConnection() as SqlConnection
            ?? throw new InvalidOperationException("Se esperaba SqlConnection.");
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
