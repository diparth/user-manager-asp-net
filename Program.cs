using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddSingleton<IEndpointCounterService, EndpointCounterService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Add error handling middleware first to catch all exceptions
app.UseErrorHandling();

// Add authentication middleware to validate tokens
app.UseTokenAuthentication();

// Add request logging middleware to log HTTP method, path, and status code
app.UseRequestLogging();

// Add endpoint counter middleware early in the pipeline to track all requests
app.UseEndpointCounter();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();