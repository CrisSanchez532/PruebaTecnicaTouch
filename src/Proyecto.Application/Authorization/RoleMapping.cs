namespace Proyecto.Application.Authorization;

public static class RoleMapping
{
    /// <summary>Mapea el nombre del rol en BD (p. ej. Empleado) al claim JWT (Employee).</summary>
    public static string ToJwtRole(string? rolNombre)
    {
        return rolNombre?.Trim() switch
        {
            "Admin" => Roles.Admin,
            "Empleado" => Roles.Employee,
            "Employee" => Roles.Employee,
            _ => throw new ArgumentException($"Rol no reconocido: '{rolNombre}'.", nameof(rolNombre))
        };
    }
}
