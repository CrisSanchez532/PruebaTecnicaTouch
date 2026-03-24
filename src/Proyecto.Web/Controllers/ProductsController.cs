using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Proyecto.Web.Infrastructure;
using Proyecto.Web.Models;

namespace Proyecto.Web.Controllers;

public class ProductsController : Controller
{
    private static readonly JsonSerializerOptions JsonCamel = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IHttpClientFactory httpClientFactory, ILogger<ProductsController> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString(SessionKeys.JwtToken)))
        {
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Products") });
        }

        ViewBag.IsAdmin = IsAdmin();
        var products = await LoadProductsAsync(cancellationToken);
        if (products is null)
        {
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Index", "Products") });
        }

        return View(products);
    }

    /// <summary>Datos filtrados para AJAX (proxy hacia <c>api/products/filter</c>).</summary>
    [HttpGet]
    public async Task<IActionResult> FilterData([FromQuery] string? name, [FromQuery] int? categoryId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString(SessionKeys.JwtToken)))
        {
            return Unauthorized();
        }

        var client = _httpClientFactory.CreateClient("Api");
        var query = new Dictionary<string, string?>();
        if (!string.IsNullOrWhiteSpace(name))
        {
            query["name"] = name.Trim();
        }

        if (categoryId is > 0)
        {
            query["categoryId"] = categoryId.Value.ToString();
        }

        var path = query.Count == 0
            ? "api/products/filter"
            : QueryHelpers.AddQueryString("api/products/filter", query);

        HttpResponseMessage response;
        try
        {
            response = await client.GetAsync(path, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Error al filtrar productos.");
            return StatusCode(502, new { error = "No se pudo conectar con la API." });
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return Unauthorized();
        }

        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode, new { error = "Error al obtener productos filtrados." });
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var products = await JsonSerializer.DeserializeAsync<List<ProductViewModel>>(
            stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
            cancellationToken);

        return Json(products ?? new List<ProductViewModel>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            TempData["FormError"] = "Revise los datos del formulario.";
            return RedirectToAction(nameof(Index));
        }

        var client = _httpClientFactory.CreateClient("Api");
        var payload = new
        {
            nombre = model.Nombre.Trim(),
            descripcion = string.IsNullOrWhiteSpace(model.Descripcion) ? null : model.Descripcion.Trim(),
            precio = model.Precio,
            cantidad = model.Cantidad,
            categoriaId = model.CategoriaId
        };
        using var content = new StringContent(JsonSerializer.Serialize(payload, JsonCamel), Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        try
        {
            response = await client.PostAsync("api/products", content, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Error al crear producto.");
            TempData["Error"] = "No se pudo conectar con la API.";
            return RedirectToAction(nameof(Index));
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(Index)) });
        }

        if (!response.IsSuccessStatusCode)
        {
            var msg = await response.Content.ReadAsStringAsync(cancellationToken);
            TempData["Error"] = $"No se pudo crear el producto ({(int)response.StatusCode}). {msg}";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Producto creado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel model, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
        {
            return Forbid();
        }

        if (!model.Id.HasValue || model.Id.Value <= 0)
        {
            TempData["Error"] = "Id de producto no válido.";
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            TempData["FormError"] = "Revise los datos del formulario de edición.";
            return RedirectToAction(nameof(Index));
        }

        var client = _httpClientFactory.CreateClient("Api");
        var payload = new
        {
            id = model.Id.Value,
            nombre = model.Nombre.Trim(),
            descripcion = string.IsNullOrWhiteSpace(model.Descripcion) ? null : model.Descripcion.Trim(),
            precio = model.Precio,
            cantidad = model.Cantidad,
            categoriaId = model.CategoriaId
        };
        using var content = new StringContent(JsonSerializer.Serialize(payload, JsonCamel), Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        try
        {
            response = await client.PutAsync($"api/products/{model.Id.Value}", content, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Error al actualizar producto.");
            TempData["Error"] = "No se pudo conectar con la API.";
            return RedirectToAction(nameof(Index));
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(Index)) });
        }

        if (!response.IsSuccessStatusCode)
        {
            var msg = await response.Content.ReadAsStringAsync(cancellationToken);
            TempData["Error"] = $"No se pudo actualizar ({(int)response.StatusCode}). {msg}";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Producto actualizado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!IsAdmin())
        {
            return Forbid();
        }

        var client = _httpClientFactory.CreateClient("Api");
        HttpResponseMessage response;
        try
        {
            response = await client.DeleteAsync($"api/products/{id}", cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Error al eliminar producto.");
            TempData["Error"] = "No se pudo conectar con la API.";
            return RedirectToAction(nameof(Index));
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account", new { returnUrl = Url.Action(nameof(Index)) });
        }

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = $"No se pudo eliminar el producto ({(int)response.StatusCode}).";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "Producto desactivado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private bool IsAdmin() =>
        string.Equals(HttpContext.Session.GetString(SessionKeys.Role), AppRoles.Admin, StringComparison.OrdinalIgnoreCase);

    private async Task<List<ProductViewModel>?> LoadProductsAsync(CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("Api");
        try
        {
            var response = await client.GetAsync("api/products", cancellationToken);
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                HttpContext.Session.Clear();
                return null;
            }


            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = $"Error {(int)response.StatusCode}";
                return new List<ProductViewModel>();
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            var products = await JsonSerializer.DeserializeAsync<List<ProductViewModel>>(
                stream,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                cancellationToken);
            return products ?? new List<ProductViewModel>();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "Error al listar productos.");
            ViewBag.Error = "No se pudo conectar con la API.";
            return new List<ProductViewModel>();
        }
    }
}
