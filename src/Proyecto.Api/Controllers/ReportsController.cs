using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Proyecto.Application.Abstractions;
using Proyecto.Application.Authorization;

namespace Proyecto.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStockPdf(CancellationToken cancellationToken)
    {
        var pdf = await _reportService.GenerateLowStockPdfAsync(cancellationToken);
        var fileName = $"bajo-stock-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
        return File(pdf, "application/pdf", fileName);
    }
}
