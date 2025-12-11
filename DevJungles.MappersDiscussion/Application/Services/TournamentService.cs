using DevJungles.MappersDiscussion.Application.Queries;
using DevJungles.MappersDiscussion.Infrastructure.Db.Entities;
using DevJungles.MappersDiscussion.Infrastructure.Repositories;

namespace DevJungles.MappersDiscussion.Application.Services;

public class TournamentService
{
    private readonly ITournamentRepository _repo;
    private readonly IUpcomingTournamentsQuery _upcoming;
    public TournamentService(ITournamentRepository repo, IUpcomingTournamentsQuery upcoming)
    {
        _repo = repo;
        _upcoming = upcoming;
    }

    public Task<List<TournamentEntity>> ListAsync(CancellationToken ct) => _repo.ListAsync(ct);

    public async Task<TournamentEntity> CreateAsync(string name, DateOnly start, DateOnly end, CancellationToken ct)
    {
        if (end < start) throw new InvalidOperationException("End date must be >= start date");
        var t = new TournamentEntity { Name = name, StartDate = start, EndDate = end };
        await _repo.AddAsync(t, ct);
        return t;
    }

    public Task<List<UpcomingTournamentRm>> GetUpcomingAsync(DateOnly from, CancellationToken ct)
        => _upcoming.GetUpcomingAsync(from, ct);
}
