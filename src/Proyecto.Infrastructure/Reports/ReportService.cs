using Proyecto.Application.Abstractions;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Proyecto.Infrastructure.Reports;

public class ReportService : IReportService
{
    private readonly IProductRepository _productRepository;

    public ReportService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<byte[]> GenerateLowStockPdfAsync(CancellationToken cancellationToken = default)
    {
        var items = await _productRepository.GetLowStockAsync(cancellationToken);

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(24);
                page.Header().Text("Productos con bajo stock").FontSize(18).SemiBold();
                page.Content().PaddingTop(12).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(1);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(HeaderCell).Text("Producto");
                        header.Cell().Element(HeaderCell).AlignRight().Text("Cantidad");
                    });

                    if (items.Count == 0)
                    {
                        table.Cell().ColumnSpan(2).Element(BodyCell).Text("No hay productos con bajo stock.");
                    }
                    else
                    {
                        foreach (var item in items)
                        {
                            table.Cell().Element(BodyCell).Text(item.Nombre);
                            table.Cell().Element(BodyCell).AlignRight().Text(item.Cantidad.ToString());
                        }
                    }
                });
                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Generado: ");
                    x.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm") + " UTC").SemiBold();
                });
            });
        }).GeneratePdf();
    }

    private static IContainer HeaderCell(IContainer container) =>
        container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(6).BorderBottom(1).BorderColor(Colors.Grey.Medium);

    private static IContainer BodyCell(IContainer container) =>
        container.PaddingVertical(4).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
}
