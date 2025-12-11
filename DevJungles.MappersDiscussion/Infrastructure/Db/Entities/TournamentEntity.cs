namespace DevJungles.MappersDiscussion.Infrastructure.Db.Entities;

public class TournamentEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public ICollection<BoutEntity> Bouts { get; set; } = new List<BoutEntity>();
}
