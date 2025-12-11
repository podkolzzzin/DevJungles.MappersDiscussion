using DevJungles.MappersDiscussion.Application.Services;

namespace DevJungles.MappersDiscussion.Api.Endpoints;

public static class SystemEndpoints
{
    public static IEndpointRouteBuilder MapSystemEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/system");

        // Service only: health
        group.MapGet("/health", async (SystemService svc, CancellationToken ct) =>
        {
            var info = await svc.HealthAsync(ct);
            return Results.Ok(info);
        });

        // Service only: seed
        group.MapPost("/seed", async (SystemService svc, CancellationToken ct) =>
        {
            await svc.SeedAsync(ct);
            return Results.Accepted();
        });

        return app;
    }
}
