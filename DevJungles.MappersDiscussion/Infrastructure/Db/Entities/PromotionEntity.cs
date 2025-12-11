using System.Collections.Generic;

namespace DevJungles.MappersDiscussion.Infrastructure.Db.Entities;

public class PromotionEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<TournamentEntity> Tournaments { get; set; }
    public List<WrestlerEntity> Wrestlers { get; set; }
    public List<StableEntity> Stables { get; set; }
}
