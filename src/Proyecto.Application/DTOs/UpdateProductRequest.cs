namespace Proyecto.Application.DTOs;

public record UpdateProductRequest(
    int Id,
    string Nombre,
    string? Descripcion,
    decimal Precio,
    int Cantidad,
    int CategoriaId);
