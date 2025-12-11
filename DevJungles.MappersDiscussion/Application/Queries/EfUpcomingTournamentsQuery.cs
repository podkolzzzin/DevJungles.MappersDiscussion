using DevJungles.MappersDiscussion.Infrastructure.Db;
using Microsoft.EntityFrameworkCore;

namespace DevJungles.MappersDiscussion.Application.Queries;

public class EfUpcomingTournamentsQuery : IUpcomingTournamentsQuery
{
    private readonly SumoDbContext _db;
    public EfUpcomingTournamentsQuery(SumoDbContext db) => _db = db;

    public Task<List<UpcomingTournamentRm>> GetUpcomingAsync(DateOnly fromDateInclusive, CancellationToken ct)
    {
        return _db.Tournaments
            .Where(t => t.StartDate >= fromDateInclusive)
            .OrderBy(t => t.StartDate)
            .Select(t => new UpcomingTournamentRm(
                t.Id,
                t.Name,
                t.StartDate,
                t.EndDate,
                t.Bouts.Count))
            .ToListAsync(ct);
    }
}
