using DevJungles.MappersDiscussion.Api.Contracts;
using DevJungles.MappersDiscussion.Application.Services;
using DevJungles.MappersDiscussion.Infrastructure.Db;
using Microsoft.EntityFrameworkCore;

namespace DevJungles.MappersDiscussion.Api.Endpoints;

public static class PublicEndpoints
{
    public static IEndpointRouteBuilder MapPublicEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/public");

        // 1) Direct DbContext injection in Minimal API
        group.MapGet("/wrestlers", async (SumoDbContext db, CancellationToken ct) =>
        {
            var items = await db.Wrestlers
                .OrderBy(w => w.Shikona)
                .Select(w => new WrestlerDto(w.Id, w.Shikona, w.RealName, w.Country))
                .ToListAsync(ct);
            return Results.Ok(items);
        });

        // 1a) Expose EF entity directly (no mapping) — demo only
        group.MapGet("/wrestlers/raw", async (SumoDbContext db, CancellationToken ct) =>
        {
            var items = await db.Wrestlers
                .AsNoTracking()
                .OrderBy(w => w.Shikona)
                .ToListAsync(ct);
            return Results.Ok(items);
        });

        // 2) Service + Query (through TournamentService)
        group.MapGet("/tournaments/upcoming", async (TournamentService svc, CancellationToken ct) =>
        {
            var from = DateOnly.FromDateTime(DateTime.UtcNow.Date);
            var list = await svc.GetUpcomingAsync(from, ct);
            var dto = list.Select(x => new UpcomingTournamentDto(x.Id, x.Name, x.StartDate, x.EndDate, x.BoutsCount));
            return Results.Ok(dto);
        });

        return app;
    }
}
