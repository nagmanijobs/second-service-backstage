var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    service = "Second-service-from-backstage-template",
    message = "Hello World from .NET 8 running on ECS"
}));

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok"
}));

app.Run();
