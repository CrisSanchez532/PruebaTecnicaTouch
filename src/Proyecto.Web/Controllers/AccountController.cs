using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Proyecto.Web.Infrastructure;
using Proyecto.Web.Models;
using Proyecto.Web.Models.Api;

namespace Proyecto.Web.Controllers;

public class AccountController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AccountController> _logger;

    public AccountController(IHttpClientFactory httpClientFactory, ILogger<AccountController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var client = _httpClientFactory.CreateClient("Api");
        var payload = JsonSerializer.Serialize(new { username = model.Username, password = model.Password });
        using var content = new StringContent(payload, Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        try
        {
            response = await client.PostAsync(ApiRoutes.AuthLogin, content, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "No se pudo conectar con la API.");
            ModelState.AddModelError(string.Empty, "No se pudo conectar con el servidor. Compruebe que la API esté en ejecución.");
            return View(model);
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
            return View(model);
        }

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, $"Error del servidor: {(int)response.StatusCode}");
            return View(model);
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var login = await JsonSerializer.DeserializeAsync<LoginApiResponse>(
            stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
            cancellationToken);

        if (login is null || string.IsNullOrEmpty(login.AccessToken))
        {
            ModelState.AddModelError(string.Empty, "Respuesta de login inválida.");
            return View(model);
        }

        HttpContext.Session.SetString(SessionKeys.JwtToken, login.AccessToken);
        HttpContext.Session.SetString(SessionKeys.Username, login.Username);
        HttpContext.Session.SetString(SessionKeys.Role, login.Role);

        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectByRole(login.Role);
    }

    private IActionResult RedirectByRole(string role)
    {
        if (string.Equals(role, AppRoles.Admin, StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction("Index", "Admin");
        }

        if (string.Equals(role, AppRoles.Employee, StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction("Index", "Products");
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
