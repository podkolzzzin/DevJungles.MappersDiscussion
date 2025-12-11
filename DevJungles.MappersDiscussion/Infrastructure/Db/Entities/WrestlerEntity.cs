namespace DevJungles.MappersDiscussion.Infrastructure.Db.Entities;

public class WrestlerEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Shikona { get; set; } = string.Empty; // ring name
    public string? RealName { get; set; }
    public string? Country { get; set; }

    public ICollection<BoutEntity> EastBouts { get; set; } = new List<BoutEntity>();
    public ICollection<BoutEntity> WestBouts { get; set; } = new List<BoutEntity>();

    public Guid? MentorId { get; set; }
    public WrestlerEntity? Mentor { get; set; }
    public ICollection<WrestlerEntity> Proteges { get; set; } = new List<WrestlerEntity>();
}
