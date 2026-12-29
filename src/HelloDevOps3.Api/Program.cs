// under root directory: src/HelloDevOps3.Api

using HelloDevOps3.Api;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello from HelloDevOps3!");
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/greet/{name}", (string name) => Greeter.Greet(name));

app.Run();
this will not compile
