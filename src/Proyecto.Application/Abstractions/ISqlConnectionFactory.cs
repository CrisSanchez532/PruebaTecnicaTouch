using System.Data;

namespace Proyecto.Application.Abstractions;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
