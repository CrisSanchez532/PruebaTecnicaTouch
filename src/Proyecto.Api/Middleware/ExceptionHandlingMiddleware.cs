using System.Net;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Proyecto.Application.Exceptions;

namespace Proyecto.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (ex is not UnauthorizedException)
            {
                _logger.LogError(ex, "Error no controlado: {Message}", ex.Message);
            }
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, detail) = exception switch
        {
            NotFoundException notFound => (HttpStatusCode.NotFound, notFound.Message, (string?)null),
            UnauthorizedException unauthorized => (HttpStatusCode.Unauthorized, unauthorized.Message, (string?)null),
            ArgumentException arg => (HttpStatusCode.BadRequest, arg.Message, (string?)null),
            SqlException sql => MapSqlException(sql),
            _ => (HttpStatusCode.InternalServerError, "Ha ocurrido un error al procesar la solicitud.", exception.GetType().Name)
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var body = new ErrorResponse(message, exception is UnauthorizedException or NotFoundException or ArgumentException ? null : detail);
        var json = JsonSerializer.Serialize(body, JsonOptions);
        return context.Response.WriteAsync(json);
    }

    private sealed record ErrorResponse(string Message, string? Detail);

    private static (HttpStatusCode Status, string Message, string? Detail) MapSqlException(SqlException sql)
    {
        if (sql.Number >= 50000 && sql.Number <= 59999)
        {
            return (HttpStatusCode.BadRequest, sql.Message, null);
        }

        return (HttpStatusCode.InternalServerError, "Error al acceder a la base de datos.", sql.GetType().Name);
    }
}
