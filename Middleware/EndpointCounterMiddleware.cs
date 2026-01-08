using UserManagementAPI.Services;

namespace UserManagementAPI.Middleware
{
  public class EndpointCounterMiddleware
  {
    private readonly RequestDelegate _next;
    private readonly IEndpointCounterService _counterService;

    public EndpointCounterMiddleware(RequestDelegate next, IEndpointCounterService counterService)
    {
      _next = next;
      _counterService = counterService;
    }

    public async Task InvokeAsync(HttpContext context)
    {
      // Get the endpoint path and HTTP method
      var path = context.Request.Path.Value ?? "/";
      var method = context.Request.Method;

      // Increment the counter for this endpoint
      _counterService.IncrementCount(path, method);

      // Call the next middleware in the pipeline
      await _next(context);
    }
  }

  // Extension method to make it easy to add the middleware
  public static class EndpointCounterMiddlewareExtensions
  {
    public static IApplicationBuilder UseEndpointCounter(this IApplicationBuilder builder)
    {
      return builder.UseMiddleware<EndpointCounterMiddleware>();
    }
  }
}
