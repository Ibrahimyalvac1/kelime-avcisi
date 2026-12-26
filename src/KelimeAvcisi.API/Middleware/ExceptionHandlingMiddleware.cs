using System.Net;
using System.Text.Json;
using KelimeAvcisi.Business.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace KelimeAvcisi.API.Middleware;

/// <summary>
/// Uygulama genelindeki istisnaları RFC 7807 ProblemDetails formatında standart HTTP yanıtlarına dönüştürür.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title) = exception switch
        {
            BusinessValidationException => (HttpStatusCode.BadRequest, "Doğrulama Hatası"),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Kimlik Doğrulama Hatası"),
            ForbiddenException => (HttpStatusCode.Forbidden, "Yetkisiz Erişim"),
            NotFoundException => (HttpStatusCode.NotFound, "Kayıt Bulunamadı"),
            ConflictException => (HttpStatusCode.Conflict, "Çakışma Hatası"),
            _ => (HttpStatusCode.InternalServerError, "Sunucu Hatası")
        };

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Beklenmeyen bir hata oluştu: {Message}", exception.Message);
        }
        else
        {
            _logger.LogWarning("İş kuralı/istemci hatası ({StatusCode}): {Message}", (int)statusCode, exception.Message);
        }

        var detail = statusCode == HttpStatusCode.InternalServerError && !_environment.IsDevelopment()
            ? "İşlem sırasında beklenmeyen bir sunucu hatası oluştu."
            : exception.Message;

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(problemDetails);
        await context.Response.WriteAsync(json);
    }
}
