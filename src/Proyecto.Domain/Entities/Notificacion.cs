namespace Proyecto.Domain.Entities;

public class Notificacion
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string? Mensaje { get; set; }
    public DateTime Fecha { get; set; }
    public bool Leido { get; set; }
}
