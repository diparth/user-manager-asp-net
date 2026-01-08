using System.Net;
using System.Text.Json;

namespace UserManagementAPI.Middleware
{
  public class ErrorHandlingMiddleware
  {
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
      _next = next;
      _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
      try
      {
        // Call the next middleware in the pipeline
        await _next(context);
      }
      catch (Exception ex)
      {
        // Log the exception
        _logger.LogError(ex, "An unhandled exception occurred while processing the request");

        // Handle the exception and return a consistent JSON response
        await HandleExceptionAsync(context, ex);
      }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
      // Set the response status code and content type
      context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
      context.Response.ContentType = "application/json";

      // Create a consistent error response
      var errorResponse = new
      {
        error = "Internal server error."
      };

      // Serialize and return the error response
      var jsonResponse = JsonSerializer.Serialize(errorResponse);
      return context.Response.WriteAsync(jsonResponse);
    }
  }

  // Extension method to make it easy to add the middleware
  public static class ErrorHandlingMiddlewareExtensions
  {
    public static IApplicationBuilder UseErrorHandling(this IApplicationBuilder builder)
    {
      return builder.UseMiddleware<ErrorHandlingMiddleware>();
    }
  }
}
