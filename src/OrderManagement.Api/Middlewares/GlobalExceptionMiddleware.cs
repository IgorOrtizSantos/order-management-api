using System.Net;
using System.Text.Json;
using OrderManagement.Api.Contracts;
using OrderManagement.Application.Common.Exceptions;
using OrderManagement.Domain.Common.Exceptions;

namespace OrderManagement.Api.Middlewares;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
            _logger.LogError(ex, "Unhandled exception");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = exception switch
        {
            ApplicationValidationException validationException =>
                ((int)HttpStatusCode.BadRequest, new ErrorResponse(validationException.Message, validationException.Errors)),
            NotFoundException notFoundException =>
                ((int)HttpStatusCode.NotFound, new ErrorResponse(notFoundException.Message, Array.Empty<string>())),
            DomainException domainException =>
                ((int)HttpStatusCode.BadRequest, new ErrorResponse(domainException.Message, Array.Empty<string>())),
            _ => ((int)HttpStatusCode.InternalServerError, new ErrorResponse("An unexpected error occurred", Array.Empty<string>()))
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}
