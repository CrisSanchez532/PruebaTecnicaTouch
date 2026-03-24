using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Proyecto.Application.Abstractions;
using Proyecto.Application.DTOs;

namespace Proyecto.Infrastructure.Persistence;

public class ProductRepository : IProductRepository
{
    private readonly ISqlConnectionFactory _connectionFactory;

    public ProductRepository(ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenSqlConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            "SP_Producto_List",
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);
        var rows = await connection.QueryAsync<ProductoConCategoriaRow>(command);
        return rows.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<LowStockProductItem>> GetLowStockAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenSqlConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            "SP_Producto_BajoStock",
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);
        var rows = await connection.QueryAsync<ProductoBajoStockRow>(command);
        return rows.Select(r => new LowStockProductItem(r.Nombre, r.Cantidad)).ToList();
    }

    public async Task<IReadOnlyList<ProductDto>> FilterAsync(string? nombre, int? categoriaId, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenSqlConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            "SP_Producto_Filtro",
            new { Nombre = nombre, CategoriaId = categoriaId },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);
        var rows = await connection.QueryAsync<ProductoConCategoriaRow>(command);
        return rows.Select(Map).ToList();
    }

    public async Task<int> InsertAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenSqlConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            "SP_Producto_Insert",
            new
            {
                request.Nombre,
                request.Descripcion,
                request.Precio,
                request.Cantidad,
                request.CategoriaId
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
        var idCommand = new CommandDefinition(
            "SELECT CAST(IDENT_CURRENT('Producto') AS int);",
            cancellationToken: cancellationToken);
        return await connection.ExecuteScalarAsync<int>(idCommand);
    }

    public async Task UpdateAsync(UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenSqlConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            "SP_Producto_Update",
            new
            {
                request.Id,
                request.Nombre,
                request.Descripcion,
                request.Precio,
                request.Cantidad,
                request.CategoriaId
            },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenSqlConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            "SP_Producto_Delete",
            new { Id = id },
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);
    }

    private static ProductDto Map(ProductoConCategoriaRow r) =>
        new(r.Id, r.Nombre, r.Descripcion, r.Precio, r.Cantidad, r.CategoriaId, r.Activo, r.FechaCreacion, r.Categoria);

    private async Task<SqlConnection> OpenSqlConnectionAsync(CancellationToken cancellationToken)
    {
        var connection = _connectionFactory.CreateConnection() as SqlConnection
            ?? throw new InvalidOperationException("Se esperaba SqlConnection.");
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    private sealed class ProductoBajoStockRow
    {
        public string Nombre { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }

    private sealed class ProductoConCategoriaRow
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
        public int CategoriaId { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string? Categoria { get; set; }
    }
}
