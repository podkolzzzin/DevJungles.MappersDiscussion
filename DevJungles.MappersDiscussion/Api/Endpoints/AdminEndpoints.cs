using DevJungles.MappersDiscussion.Api.Contracts;
using DevJungles.MappersDiscussion.Application.Services;

namespace DevJungles.MappersDiscussion.Api.Endpoints;

public static class AdminEndpoints
{
    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/admin");

        // Service with repository under the hood: create wrestler
        group.MapPost("/wrestlers", async (CreateWrestlerRequest req, WrestlerService svc, CancellationToken ct) =>
        {
            var w = await svc.CreateAsync(req.Shikona, req.RealName, req.Country, ct);
            return Results.Created($"/public/wrestlers/{w.Id}", new WrestlerDto(w.Id, w.Shikona, w.RealName, w.Country));
        });

        // Service with repository under the hood: create tournament
        group.MapPost("/tournaments", async (CreateTournamentRequest req, TournamentService svc, CancellationToken ct) =>
        {
            var t = await svc.CreateAsync(req.Name, req.StartDate, req.EndDate, ct);
            return Results.Created($"/public/tournaments/{t.Id}", new TournamentDto(t.Id, t.Name, t.StartDate, t.EndDate));
        });

        return app;
    }
}
