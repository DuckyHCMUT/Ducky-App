namespace DuckyApp.RestServices.Features.Home;

public static class HomeEndpoints
{
    public static IEndpointRouteBuilder MapHomeEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/home", (TimeProvider clock) =>
                new HomeResponse("Ducky-App へようこそ！", clock.GetUtcNow()))
            .WithName("GetHome");

        return routes;
    }
}

public record HomeResponse(string Message, DateTimeOffset ServerTime);
