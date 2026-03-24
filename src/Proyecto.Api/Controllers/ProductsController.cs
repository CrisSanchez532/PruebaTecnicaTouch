using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto.Application.Authorization;
using Proyecto.Application.DTOs;
using Proyecto.Application.Services;

namespace Proyecto.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [Authorize(Roles = Roles.AdminOrEmployee)]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await _productService.ListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("filter")]
    [Authorize(Roles = Roles.AdminOrEmployee)]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> Filter(
        [FromQuery] string? name,
        [FromQuery] int? categoryId,
        CancellationToken cancellationToken)
    {
        var items = await _productService.FilterAsync(name, categoryId, cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<int>> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
    {
        var id = await _productService.CreateAsync(request, cancellationToken);
        return Created($"{Request.Scheme}://{Request.Host}/api/products/{id}", id);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return BadRequest("El Id de la ruta no coincide con el cuerpo.");
        }

        await _productService.UpdateAsync(request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _productService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
