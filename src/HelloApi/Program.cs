var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();

var app = builder.Build();

const string AppVersion = "v1";

// Main endpoint: shows the version and which pod answered
app.MapGet("/", () => new
{
    message = "Hello from .NET on Kubernetes!",
    version = AppVersion,
    pod = Environment.MachineName
});

// Kubernetes will call this to check the app is alive
app.MapHealthChecks("/health");

app.Run();