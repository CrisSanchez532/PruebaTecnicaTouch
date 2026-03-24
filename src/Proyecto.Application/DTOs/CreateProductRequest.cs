namespace Proyecto.Application.DTOs;

public record CreateProductRequest(
    string Nombre,
    string? Descripcion,
    decimal Precio,
    int Cantidad,
    int CategoriaId);
