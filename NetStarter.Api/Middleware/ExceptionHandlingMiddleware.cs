using System.Text.Json;
using NetStarter.Application.DTOs.Common;
using NetStarter.Domain.Exceptions;

namespace NetStarter.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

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
        catch (AppException ex)
        {
            await HandleAppExceptionAsync(context, ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Beklenmeyen bir hata oluştu.");
            await HandleUnknownExceptionAsync(context);
        }
    }

    private static async Task HandleAppExceptionAsync(HttpContext context, AppException exception)
    {
        ApiResponse response;

        if (exception.ValidationErrors is not null)
            response = ApiResponse.Fail(exception.StatusCode, exception.ValidationErrors);
        else if (exception.Errors is not null)
            response = ApiResponse.Fail(exception.StatusCode, exception.Errors);
        else
            response = ApiResponse.Fail(exception.StatusCode, exception.Message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = response.StatusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }

    private static async Task HandleUnknownExceptionAsync(HttpContext context)
    {
        var response = ApiResponse.Fail(500, "Sunucu hatası oluştu.");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = response.StatusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }
}
