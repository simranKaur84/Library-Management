using System.Net;
using System.Text.Json;
using LibraryManagementApiEF.Exceptions;

namespace LibraryManagementApiEF.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (BookNotFoundException ex)
        {
            _logger.LogWarning(ex, "Book not found: {Message}", ex.Message);

            await WriteErrorResponse(
                context,
                statusCode: (int)HttpStatusCode.NotFound,
                error: "Book Not Found",
                message: ex.Message,
                suggestion: "Please check the book ID or title and try again."
            );
        }
        catch (UnauthorizedLibraryAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access attempt: {Message}", ex.Message);

            await WriteErrorResponse(
                context,
                statusCode: (int)HttpStatusCode.Forbidden,
                error: "Access Denied",
                message: ex.Message,
                suggestion: "Please contact the library admin if you believe this is a mistake."
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);

            await WriteErrorResponse(
                context,
                statusCode: (int)HttpStatusCode.InternalServerError,
                error: "Internal Server Error",
                message: "An unexpected error occurred in the Library Management System.",
                suggestion: "Please try again later or contact support."
            );
        }
    }

    private static async Task WriteErrorResponse(
        HttpContext context,
        int statusCode,
        string error,
        string message,
        string suggestion)
    {
        context.Response.StatusCode  = statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            status     = statusCode,
            error      = error,
            message    = message,
            suggestion = suggestion,
            timestamp  = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
            system     = "Library Management System"
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}