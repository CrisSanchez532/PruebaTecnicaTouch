using Proyecto.Application.DTOs;

namespace Proyecto.Application.Services;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductDto>> FilterAsync(string? name, int? categoryId, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
    Task UpdateAsync(UpdateProductRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
