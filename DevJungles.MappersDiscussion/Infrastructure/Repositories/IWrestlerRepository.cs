using DevJungles.MappersDiscussion.Infrastructure.Db.Entities;

namespace DevJungles.MappersDiscussion.Infrastructure.Repositories;

public interface IWrestlerRepository
{
    Task<WrestlerEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<WrestlerEntity?> GetByShikonaAsync(string shikona, CancellationToken ct);
    Task AddAsync(WrestlerEntity wrestler, CancellationToken ct);
    Task<List<WrestlerEntity>> ListAsync(CancellationToken ct);
}
