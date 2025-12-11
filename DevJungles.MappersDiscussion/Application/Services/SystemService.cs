using DevJungles.MappersDiscussion.Infrastructure.Db;
using DevJungles.MappersDiscussion.Infrastructure.Db.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevJungles.MappersDiscussion.Application.Services;

public record HealthInfo(int Wrestlers, int Tournaments, int Bouts, string Status);

public class SystemService
{
    private readonly SumoDbContext _db;
    public SystemService(SumoDbContext db) => _db = db;

    public async Task<HealthInfo> HealthAsync(CancellationToken ct)
    {
        var wrestlers = await _db.Wrestlers.CountAsync(ct);
        var tournaments = await _db.Tournaments.CountAsync(ct);
        var bouts = await _db.Bouts.CountAsync(ct);
        return new HealthInfo(wrestlers, tournaments, bouts, "OK");
    }

    public async Task SeedAsync(CancellationToken ct)
    {
        if (await _db.Wrestlers.AnyAsync(ct)) return; // already seeded

        var hakuho = new WrestlerEntity { Shikona = "Hakuho", RealName = "Mönkhbatyn Davaajargal", Country = "MNG" };
        var asashoryu = new WrestlerEntity { Shikona = "Asashoryu", RealName = "Dolgorsürengiin Dagvadorj", Country = "MNG" };
        var taiho = new WrestlerEntity { Shikona = "Taiho", RealName = "Koki Naya", Country = "JPN" };

        await _db.Wrestlers.AddRangeAsync(new[] { hakuho, asashoryu, taiho }, ct);

        var start = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(7));
        var end = start.AddDays(14);
        var basho = new TournamentEntity { Name = "Nagoya Basho", StartDate = start, EndDate = end };
        await _db.Tournaments.AddAsync(basho, ct);
        await _db.SaveChangesAsync(ct);

        var b1 = new BoutEntity
        {
            TournamentId = basho.Id,
            EastWrestlerId = hakuho.Id,
            WestWrestlerId = asashoryu.Id,
            ScheduledAt = DateTimeOffset.UtcNow.AddDays(8)
        };
        var b2 = new BoutEntity
        {
            TournamentId = basho.Id,
            EastWrestlerId = hakuho.Id,
            WestWrestlerId = taiho.Id,
            ScheduledAt = DateTimeOffset.UtcNow.AddDays(9)
        };
        await _db.Bouts.AddRangeAsync(new[] { b1, b2 }, ct);
        await _db.SaveChangesAsync(ct);
    }
}
