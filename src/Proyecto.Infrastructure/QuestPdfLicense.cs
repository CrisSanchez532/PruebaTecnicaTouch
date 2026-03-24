using QuestPDF.Infrastructure;

namespace Proyecto.Infrastructure;

public static class QuestPdfLicense
{
    public static void Configure() =>
        QuestPDF.Settings.License = LicenseType.Community;
}
