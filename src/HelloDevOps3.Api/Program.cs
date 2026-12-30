// under root directory: src/HelloDevOps3.Api

using HelloDevOps3.Api;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello from HelloDevOps3!");
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/greet/{name}", (string name) => Greeter.Greet(name));
app.MapGet("/version", () => Results.Ok(new { version = Environment.GetEnvironmentVariable("APP_VERSION") ?? "dev" }));

app.Run();
