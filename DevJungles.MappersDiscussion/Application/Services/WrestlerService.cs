using DevJungles.MappersDiscussion.Infrastructure.Db.Entities;
using DevJungles.MappersDiscussion.Infrastructure.Repositories;

namespace DevJungles.MappersDiscussion.Application.Services;

public class WrestlerService
{
    private readonly IWrestlerRepository _repo;
    public WrestlerService(IWrestlerRepository repo) => _repo = repo;

    public Task<List<WrestlerEntity>> ListAsync(CancellationToken ct) => _repo.ListAsync(ct);

    public async Task<WrestlerEntity> CreateAsync(string shikona, string? realName, string? country, CancellationToken ct)
    {
        var exists = await _repo.GetByShikonaAsync(shikona, ct);
        if (exists != null) throw new InvalidOperationException("Wrestler with same shikona already exists");
        var w = new WrestlerEntity { Shikona = shikona, RealName = realName, Country = country };
        await _repo.AddAsync(w, ct);
        return w;
    }
}
