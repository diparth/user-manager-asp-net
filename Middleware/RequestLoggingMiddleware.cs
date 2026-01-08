namespace UserManagementAPI.Middleware
{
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
      // Log the incoming request
      var method = context.Request.Method;
      var path = context.Request.Path;

      _logger.LogInformation("Incoming request: {Method} {Path}", method, path);

      // Call the next middleware in the pipeline
      await _next(context);

      // Log the response status code
      var statusCode = context.Response.StatusCode;
      _logger.LogInformation("Response: {Method} {Path} -> Status Code: {StatusCode}", method, path, statusCode);
    }
  }

  // Extension method to make it easy to add the middleware
  public static class RequestLoggingMiddlewareExtensions
  {
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
    {
      return builder.UseMiddleware<RequestLoggingMiddleware>();
    }
  }
}
