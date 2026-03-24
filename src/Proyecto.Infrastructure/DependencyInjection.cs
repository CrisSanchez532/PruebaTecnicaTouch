using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Proyecto.Application.Abstractions;
using Proyecto.Application.Configuration;
using Proyecto.Infrastructure.Auth;
using Proyecto.Infrastructure.Persistence;
using Proyecto.Infrastructure.Reports;

namespace Proyecto.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["ConnectionStrings:DefaultConnection"]
            ?? throw new InvalidOperationException("No se encontró 'ConnectionStrings:DefaultConnection' en la configuración.");

        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

        services.AddSingleton<ISqlConnectionFactory>(_ => new SqlConnectionFactory(connectionString));
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IReportService, ReportService>();

        return services;
    }
}
