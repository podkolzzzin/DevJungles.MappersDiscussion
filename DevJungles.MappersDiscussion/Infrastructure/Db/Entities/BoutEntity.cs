namespace DevJungles.MappersDiscussion.Infrastructure.Db.Entities;

public class BoutEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid TournamentId { get; set; }
    public TournamentEntity? Tournament { get; set; }

    public Guid EastWrestlerId { get; set; }
    public WrestlerEntity? EastWrestler { get; set; }

    public Guid WestWrestlerId { get; set; }
    public WrestlerEntity? WestWrestler { get; set; }

    public Guid? WinnerId { get; set; }
    public WrestlerEntity? Winner { get; set; }

    public DateTimeOffset ScheduledAt { get; set; }
}
