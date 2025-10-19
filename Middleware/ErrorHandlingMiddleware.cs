using System.Net;
using System.Text.Json;

namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Middleware for global error handling and consistent error responses
    /// </summary>
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger, IWebHostEnvironment environment)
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
                _logger.LogError(ex, "An unhandled exception occurred while processing the request");
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var response = context.Response;
            var correlationId = context.TraceIdentifier;
            
            // Set content type to JSON
            response.ContentType = "application/json";

            // Determine status code and error message based on exception type
            var (statusCode, errorMessage, errorDetails) = GetErrorDetails(exception);

            // Set response status code
            response.StatusCode = (int)statusCode;

            // Create error response object
            var errorResponse = new
            {
                error = errorMessage,
                statusCode = (int)statusCode,
                correlationId = correlationId,
                timestamp = DateTime.UtcNow,
                path = context.Request.Path,
                method = context.Request.Method,
                details = _environment.IsDevelopment() ? errorDetails : null
            };

            // Log the error with appropriate level
            var logLevel = (int)statusCode >= 500 ? LogLevel.Error : LogLevel.Warning;
            _logger.Log(
                logLevel,
                exception,
                "Error occurred: {StatusCode} {ErrorMessage} for {Method} {Path}",
                (int)statusCode,
                errorMessage,
                context.Request.Method,
                context.Request.Path
            );

            // Serialize and write error response
            var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            });

            await response.WriteAsync(jsonResponse);
        }

        private (HttpStatusCode statusCode, string errorMessage, string? errorDetails) GetErrorDetails(Exception exception)
        {
            return exception switch
            {
                ArgumentNullException ex => (
                    HttpStatusCode.BadRequest,
                    "Invalid request: Required parameter is missing.",
                    _environment.IsDevelopment() ? ex.Message : null
                ),
                ArgumentException ex => (
                    HttpStatusCode.BadRequest,
                    "Invalid request: " + ex.Message,
                    _environment.IsDevelopment() ? ex.StackTrace : null
                ),
                UnauthorizedAccessException ex => (
                    HttpStatusCode.Unauthorized,
                    "Access denied: You do not have permission to perform this action.",
                    _environment.IsDevelopment() ? ex.Message : null
                ),
                KeyNotFoundException ex => (
                    HttpStatusCode.NotFound,
                    "Resource not found: The requested resource could not be located.",
                    _environment.IsDevelopment() ? ex.Message : null
                ),
                InvalidOperationException ex => (
                    HttpStatusCode.Conflict,
                    "Operation failed: " + ex.Message,
                    _environment.IsDevelopment() ? ex.StackTrace : null
                ),
                TimeoutException ex => (
                    HttpStatusCode.RequestTimeout,
                    "Request timeout: The operation took too long to complete.",
                    _environment.IsDevelopment() ? ex.Message : null
                ),
                NotSupportedException ex => (
                    HttpStatusCode.MethodNotAllowed,
                    "Method not supported: The requested operation is not supported.",
                    _environment.IsDevelopment() ? ex.Message : null
                ),
                JsonException ex => (
                    HttpStatusCode.BadRequest,
                    "Invalid JSON: The request body contains invalid JSON format.",
                    _environment.IsDevelopment() ? ex.Message : null
                ),
                HttpRequestException ex => (
                    HttpStatusCode.BadGateway,
                    "External service error: Unable to communicate with external service.",
                    _environment.IsDevelopment() ? ex.Message : null
                ),
                _ => (
                    HttpStatusCode.InternalServerError,
                    "Internal server error: An unexpected error occurred while processing your request.",
                    _environment.IsDevelopment() ? exception.ToString() : null
                )
            };
        }
    }

    /// <summary>
    /// Extension method to register the ErrorHandlingMiddleware
    /// </summary>
    public static class ErrorHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ErrorHandlingMiddleware>();
        }
    }
}
