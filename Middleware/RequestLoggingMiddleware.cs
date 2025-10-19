using System.Diagnostics;

namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Middleware for logging HTTP requests and responses
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var requestId = Guid.NewGuid().ToString("N")[..8];
            
            // Log incoming request
            LogRequest(context, requestId);
            
            // Capture response details
            var originalResponseBodyStream = context.Response.Body;
            using var responseBodyStream = new MemoryStream();
            context.Response.Body = responseBodyStream;

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();
                
                // Log outgoing response
                LogResponse(context, requestId, stopwatch.ElapsedMilliseconds);
                
                // Restore response body
                await responseBodyStream.CopyToAsync(originalResponseBodyStream);
                context.Response.Body = originalResponseBodyStream;
            }
        }

        private void LogRequest(HttpContext context, string requestId)
        {
            var request = context.Request;
            var correlationId = context.TraceIdentifier;
            
            _logger.LogInformation(
                "[{RequestId}] [{CorrelationId}] Incoming Request: {Method} {Path} " +
                "from {RemoteIpAddress} User-Agent: {UserAgent}",
                requestId,
                correlationId,
                request.Method,
                request.Path,
                context.Connection.RemoteIpAddress,
                request.Headers.UserAgent.ToString()
            );

            // Log request headers for debugging (in development only)
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug(
                    "[{RequestId}] Request Headers: {Headers}",
                    requestId,
                    string.Join(", ", request.Headers.Select(h => $"{h.Key}: {h.Value}"))
                );
            }
        }

        private void LogResponse(HttpContext context, string requestId, long elapsedMilliseconds)
        {
            var response = context.Response;
            var correlationId = context.TraceIdentifier;
            
            var logLevel = GetLogLevel(response.StatusCode);
            
            _logger.Log(
                logLevel,
                "[{RequestId}] [{CorrelationId}] Outgoing Response: {StatusCode} {ReasonPhrase} " +
                "in {ElapsedMs}ms Content-Type: {ContentType}",
                requestId,
                correlationId,
                response.StatusCode,
                response.HttpContext.Response.StatusCode.ToString(),
                elapsedMilliseconds,
                response.ContentType ?? "unknown"
            );

            // Log response size if available
            if (response.ContentLength.HasValue)
            {
                _logger.LogInformation(
                    "[{RequestId}] Response Size: {ContentLength} bytes",
                    requestId,
                    response.ContentLength.Value
                );
            }

            // Log performance warnings for slow requests
            if (elapsedMilliseconds > 1000)
            {
                _logger.LogWarning(
                    "[{RequestId}] Slow Request Detected: {ElapsedMs}ms for {Method} {Path}",
                    requestId,
                    elapsedMilliseconds,
                    context.Request.Method,
                    context.Request.Path
                );
            }
        }

        private static LogLevel GetLogLevel(int statusCode)
        {
            return statusCode switch
            {
                >= 200 and < 300 => LogLevel.Information,
                >= 300 and < 400 => LogLevel.Information,
                >= 400 and < 500 => LogLevel.Warning,
                >= 500 => LogLevel.Error,
                _ => LogLevel.Information
            };
        }
    }

    /// <summary>
    /// Extension method to register the RequestLoggingMiddleware
    /// </summary>
    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestLoggingMiddleware>();
        }
    }
}
