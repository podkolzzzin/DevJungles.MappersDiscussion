using DevJungles.MappersDiscussion.Infrastructure.Db.Entities;

namespace DevJungles.MappersDiscussion.Infrastructure.Repositories;

public interface ITournamentRepository
{
    Task<TournamentEntity?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(TournamentEntity tournament, CancellationToken ct);
    Task<List<TournamentEntity>> ListAsync(CancellationToken ct);
}
