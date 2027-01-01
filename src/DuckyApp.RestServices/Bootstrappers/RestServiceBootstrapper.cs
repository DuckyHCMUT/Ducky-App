using DuckyApp.Business.Interfaces;
using DuckyApp.Business.MappingProfiles;
using DuckyApp.Business.Services;
using DuckyApp.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace DuckyApp.RestServices.Bootstrappers;

public static class RestServiceBootstrapper
{
    // Program.cs から呼ぶのは、このメソッドだけ
    public static void AddDuckyApp(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers()
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
                new JsonStringEnumConverter(allowIntegerValues: false))); // enum は文字だけで受け渡す
        builder.Services.AddOpenApi();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddDbContext<DuckyDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DuckyDb")));

        builder.AddBusinessServices();
    }

    private static void AddBusinessServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddAutoMapper(typeof(PurchaseOrderProfile));
        builder.Services.AddScoped<IPurchaseOrderService, PurchaseOrderService>();
        builder.Services.AddScoped<IShipmentService, ShipmentService>();
    }
}
