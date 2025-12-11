using DevJungles.MappersDiscussion.Infrastructure.Db;
using DevJungles.MappersDiscussion.Infrastructure.Db.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevJungles.MappersDiscussion.Infrastructure.Repositories;

public class EfTournamentRepository : ITournamentRepository
{
    private readonly SumoDbContext _db;
    public EfTournamentRepository(SumoDbContext db) => _db = db;

    public async Task<TournamentEntity?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _db.Tournaments.Include(t => t.Bouts).FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task AddAsync(TournamentEntity tournament, CancellationToken ct)
    {
        await _db.Tournaments.AddAsync(tournament, ct);
        await _db.SaveChangesAsync(ct);
    }

    public Task<List<TournamentEntity>> ListAsync(CancellationToken ct)
        => _db.Tournaments.OrderBy(t => t.StartDate).ToListAsync(ct);
}
