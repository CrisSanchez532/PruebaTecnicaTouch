namespace Proyecto.Application.Authorization;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Employee = "Employee";

    /// <summary>Valor para [Authorize(Roles = ...)] con ambos roles.</summary>
    public const string AdminOrEmployee = "Admin,Employee";
}
