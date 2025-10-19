using System.Security.Claims;
using System.Text.Json;

namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Middleware for token-based authentication
    /// </summary>
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthenticationMiddleware> _logger;
        private readonly IConfiguration _configuration;

        public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger, IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Skip authentication for certain paths
            if (ShouldSkipAuthentication(context.Request.Path))
            {
                await _next(context);
                return;
            }

            try
            {
                var token = ExtractTokenFromRequest(context.Request);
                
                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogWarning("Authentication failed: No token provided for {Method} {Path}", 
                        context.Request.Method, context.Request.Path);
                    await WriteUnauthorizedResponse(context, "Authentication token is required");
                    return;
                }

                var validationResult = await ValidateTokenAsync(token);
                
                if (!validationResult.IsValid)
                {
                    _logger.LogWarning("Authentication failed: Invalid token for {Method} {Path}. Reason: {Reason}", 
                        context.Request.Method, context.Request.Path, validationResult.ErrorMessage);
                    await WriteUnauthorizedResponse(context, validationResult.ErrorMessage);
                    return;
                }

                // Set user context
                context.User = validationResult.User;
                
                _logger.LogInformation("Authentication successful for user {UserId} on {Method} {Path}", 
                    validationResult.User?.FindFirst("userId")?.Value, context.Request.Method, context.Request.Path);

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Authentication error occurred for {Method} {Path}", 
                    context.Request.Method, context.Request.Path);
                await WriteUnauthorizedResponse(context, "Authentication service error");
            }
        }

        private static bool ShouldSkipAuthentication(PathString path)
        {
            // Skip authentication for health checks, Swagger, and authentication endpoints
            var skipPaths = new[]
            {
                "/health",
                "/swagger",
                "/api/auth/login",
                "/api/auth/register",
                "/"
            };

            return skipPaths.Any(skipPath => path.StartsWithSegments(skipPath, StringComparison.OrdinalIgnoreCase));
        }

        private static string? ExtractTokenFromRequest(HttpRequest request)
        {
            // Try to get token from Authorization header (Bearer token)
            var authHeader = request.Headers.Authorization.FirstOrDefault();
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return authHeader.Substring("Bearer ".Length).Trim();
            }

            // Try to get token from query parameter (for development/testing)
            var queryToken = request.Query["token"].FirstOrDefault();
            if (!string.IsNullOrEmpty(queryToken))
            {
                return queryToken;
            }

            return null;
        }

        private Task<TokenValidationResult> ValidateTokenAsync(string token)
        {
            try
            {
                // For this demo, we'll implement a simple token validation
                // In a real application, you would validate against a proper JWT or OAuth service
                
                if (string.IsNullOrEmpty(token))
                {
                    return Task.FromResult(new TokenValidationResult { IsValid = false, ErrorMessage = "Token is empty" });
                }

                // Check if token is the demo token
                var validTokens = _configuration.GetSection("ValidTokens").Get<string[]>() ?? 
                    new[] { "demo-token-123", "admin-token-456", "user-token-789" };

                if (!validTokens.Contains(token))
                {
                    return Task.FromResult(new TokenValidationResult { IsValid = false, ErrorMessage = "Invalid token" });
                }

                // Create user claims based on token
                var claims = CreateUserClaims(token);
                var identity = new ClaimsIdentity(claims, "Bearer");
                var principal = new ClaimsPrincipal(identity);

                return Task.FromResult(new TokenValidationResult 
                { 
                    IsValid = true, 
                    User = principal,
                    ErrorMessage = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token validation error");
                return Task.FromResult(new TokenValidationResult 
                { 
                    IsValid = false, 
                    ErrorMessage = "Token validation failed" 
                });
            }
        }

        private static List<Claim> CreateUserClaims(string token)
        {
            var claims = new List<Claim>
            {
                new Claim("userId", GetUserIdFromToken(token)),
                new Claim("token", token)
            };

            // Add role based on token type
            if (token.Contains("admin"))
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
                claims.Add(new Claim("role", "Admin"));
            }
            else if (token.Contains("user"))
            {
                claims.Add(new Claim(ClaimTypes.Role, "User"));
                claims.Add(new Claim("role", "User"));
            }
            else
            {
                claims.Add(new Claim(ClaimTypes.Role, "User"));
                claims.Add(new Claim("role", "User"));
            }

            return claims;
        }

        private static string GetUserIdFromToken(string token)
        {
            // Simple demo implementation - in real app, extract from JWT payload
            return token switch
            {
                "admin-token-456" => "admin-001",
                "user-token-789" => "user-001",
                "demo-token-123" => "demo-001",
                _ => "unknown-user"
            };
        }

        private async Task WriteUnauthorizedResponse(HttpContext context, string? message)
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";

            var errorResponse = new
            {
                error = message ?? "Authentication failed",
                statusCode = 401,
                timestamp = DateTime.UtcNow,
                path = context.Request.Path,
                method = context.Request.Method
            };

            var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            });

            await context.Response.WriteAsync(jsonResponse);
        }
    }

    /// <summary>
    /// Result of token validation
    /// </summary>
    public class TokenValidationResult
    {
        public bool IsValid { get; set; }
        public ClaimsPrincipal? User { get; set; }
        public string? ErrorMessage { get; set; }
    }

    /// <summary>
    /// Extension method to register the AuthenticationMiddleware
    /// </summary>
    public static class AuthenticationMiddlewareExtensions
    {
        public static IApplicationBuilder UseTokenAuthentication(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthenticationMiddleware>();
        }
    }
}
