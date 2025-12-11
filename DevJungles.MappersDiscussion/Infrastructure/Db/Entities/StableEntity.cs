using System.Collections.Generic;

namespace DevJungles.MappersDiscussion.Infrastructure.Db.Entities;

public class StableEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<WrestlerEntity> Wrestlers { get; set; }
    public int PromotionId { get; set; }
    public PromotionEntity Promotion { get; set; }
}

