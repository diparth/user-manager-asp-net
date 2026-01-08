using System.Text.Json;

namespace UserManagementAPI.Middleware
{
  public class AuthenticationMiddleware
  {
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthenticationMiddleware> _logger;

    public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
    {
      _next = next;
      _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
      // Extract the Authorization header
      var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

      if (string.IsNullOrEmpty(authHeader))
      {
        _logger.LogWarning("Request received without Authorization header from {Path}", context.Request.Path);
        await ReturnUnauthorizedResponse(context, "Missing authorization token.");
        return;
      }

      // Extract the token (assuming Bearer token format)
      var token = authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
          ? authHeader.Substring("Bearer ".Length).Trim()
          : authHeader;

      // Validate the token
      if (!IsValidToken(token))
      {
        _logger.LogWarning("Invalid token received from {Path}", context.Request.Path);
        await ReturnUnauthorizedResponse(context, "Invalid authorization token.");
        return;
      }

      // Token is valid, continue to the next middleware
      await _next(context);
    }

    private bool IsValidToken(string token)
    {
      // Simple token validation logic
      // In a real application, you would validate JWT tokens or check against a database
      // For now, we'll accept any non-empty token that meets basic criteria

      // Example: Token must be at least 10 characters long
      if (string.IsNullOrWhiteSpace(token) || token.Length < 10)
      {
        return false;
      }

      // Add more validation logic here as needed
      // For example: JWT validation, database lookup, etc.

      return true;
    }

    private static Task ReturnUnauthorizedResponse(HttpContext context, string message)
    {
      context.Response.StatusCode = StatusCodes.Status401Unauthorized;
      context.Response.ContentType = "application/json";

      var errorResponse = new
      {
        error = message
      };

      var jsonResponse = JsonSerializer.Serialize(errorResponse);
      return context.Response.WriteAsync(jsonResponse);
    }
  }

  // Extension method to make it easy to add the middleware
  public static class AuthenticationMiddlewareExtensions
  {
    public static IApplicationBuilder UseTokenAuthentication(this IApplicationBuilder builder)
    {
      return builder.UseMiddleware<AuthenticationMiddleware>();
    }
  }
}
