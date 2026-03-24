namespace Proyecto.Application.DTOs;

public record ProductDto(
    int Id,
    string Nombre,
    string? Descripcion,
    decimal Precio,
    int Cantidad,
    int CategoriaId,
    bool Activo,
    DateTime FechaCreacion,
    string? CategoriaNombre);
