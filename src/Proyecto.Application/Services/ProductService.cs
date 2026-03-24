using Proyecto.Application.Abstractions;
using Proyecto.Application.DTOs;

namespace Proyecto.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<ProductDto>> ListAsync(CancellationToken cancellationToken = default) =>
        _repository.ListAsync(cancellationToken);

    public Task<IReadOnlyList<ProductDto>> FilterAsync(string? name, int? categoryId, CancellationToken cancellationToken = default)
    {
        var nombre = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
        return _repository.FilterAsync(nombre, categoryId, cancellationToken);
    }

    public async Task<int> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        ValidateProduct(request.Nombre, request.Precio, request.Cantidad, request.CategoriaId);
        return await _repository.InsertAsync(request, cancellationToken);
    }

    public async Task UpdateAsync(UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        ValidateProduct(request.Nombre, request.Precio, request.Cantidad, request.CategoriaId);
        await _repository.UpdateAsync(request, cancellationToken);
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        _repository.DeleteAsync(id, cancellationToken);

    private static void ValidateProduct(string nombre, decimal precio, int cantidad, int categoriaId)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));
        }

        if (precio < 0)
        {
            throw new ArgumentException("El precio no puede ser negativo.", nameof(precio));
        }

        if (cantidad < 0)
        {
            throw new ArgumentException("La cantidad no puede ser negativa.", nameof(cantidad));
        }

        if (categoriaId <= 0)
        {
            throw new ArgumentException("Categoría no válida.", nameof(categoriaId));
        }
    }
}
