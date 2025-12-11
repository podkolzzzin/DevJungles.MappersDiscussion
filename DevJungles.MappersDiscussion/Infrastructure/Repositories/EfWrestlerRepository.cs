using DevJungles.MappersDiscussion.Infrastructure.Db;
using DevJungles.MappersDiscussion.Infrastructure.Db.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevJungles.MappersDiscussion.Infrastructure.Repositories;

public class EfWrestlerRepository : IWrestlerRepository
{
    private readonly SumoDbContext _db;
    public EfWrestlerRepository(SumoDbContext db) => _db = db;

    public async Task<WrestlerEntity?> GetByIdAsync(Guid id, CancellationToken ct)
        => await _db.Wrestlers.FindAsync(new object?[] { id }, ct);

    public Task<WrestlerEntity?> GetByShikonaAsync(string shikona, CancellationToken ct)
        => _db.Wrestlers.FirstOrDefaultAsync(w => w.Shikona == shikona, ct);

    public async Task AddAsync(WrestlerEntity wrestler, CancellationToken ct)
    {
        await _db.Wrestlers.AddAsync(wrestler, ct);
        await _db.SaveChangesAsync(ct);
    }

    public Task<List<WrestlerEntity>> ListAsync(CancellationToken ct)
        => _db.Wrestlers.OrderBy(w => w.Shikona).ToListAsync(ct);
}
