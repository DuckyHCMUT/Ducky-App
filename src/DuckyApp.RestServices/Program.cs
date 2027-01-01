using DuckyApp.RestServices.Bootstrappers;
using DuckyApp.RestServices.Features.Home;

var builder = WebApplication.CreateBuilder(args);
builder.AddDuckyApp();

var app = builder.Build();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

// Every endpoint lives under /api, so the frontend can share the same origin.
var api = app.MapGroup("/api");
api.MapHomeEndpoints();

app.Run();
