using System.Data;
using Microsoft.Data.SqlClient;
using Proyecto.Application.Abstractions;

namespace Proyecto.Infrastructure.Persistence;

public sealed class SqlConnectionFactory : ISqlConnectionFactory
{
    private readonly string _connectionString;

    public SqlConnectionFactory(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }

    public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
}
