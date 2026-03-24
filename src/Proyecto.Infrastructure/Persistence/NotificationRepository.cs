using Dapper;
using Microsoft.Data.SqlClient;
using Proyecto.Application.Abstractions;
using Proyecto.Application.DTOs;

namespace Proyecto.Infrastructure.Persistence;

public class NotificationRepository : INotificationRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public NotificationRepository(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<NotificationDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, ProductoId, Mensaje, Fecha, Leido
            FROM Notificacion
            ORDER BY Fecha DESC
            """;

        await using var connection = await OpenSqlConnectionAsync(cancellationToken);
        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        var rows = await connection.QueryAsync<NotificationDto>(command);
        return rows.ToList();
    }

    private async Task<SqlConnection> OpenSqlConnectionAsync(CancellationToken cancellationToken)
    {
        var connection = _connectionFactory.CreateConnection() as SqlConnection
            ?? throw new InvalidOperationException("Se esperaba SqlConnection.");
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
