namespace Proyecto.Web.Infrastructure;

/// <summary>Rutas relativas respecto a <see cref="Microsoft.Extensions.Http.HttpClient.BaseAddress"/> (API base URL).</summary>
public static class ApiRoutes
{
    /// <summary>POST — equivale a /api/auth/login en la API.</summary>
    public const string AuthLogin = "api/auth/login";
}
