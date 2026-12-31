using DuckyApp.Infrastructure;
using DuckyApp.RestServices.Features.Home;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddDbContext<DuckyDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DuckyDb")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Every endpoint lives under /api, so the frontend can share the same origin.
var api = app.MapGroup("/api");
api.MapHomeEndpoints();

app.Run();
