namespace Proyecto.Application.Abstractions;

public interface IReportService
{
    Task<byte[]> GenerateLowStockPdfAsync(CancellationToken cancellationToken = default);
}
