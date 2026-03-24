using Proyecto.Application.DTOs;

namespace Proyecto.Application.Abstractions;

public interface IProductRepository
{
    Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LowStockProductItem>> GetLowStockAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductDto>> FilterAsync(string? nombre, int? categoriaId, CancellationToken cancellationToken = default);
    Task<int> InsertAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
    Task UpdateAsync(UpdateProductRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
