namespace DevJungles.MappersDiscussion.Domain.Entities;

public class Bout
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid TournamentId { get; set; }
    public Tournament? Tournament { get; set; }

    public Guid EastWrestlerId { get; set; }
    public Wrestler? EastWrestler { get; set; }

    public Guid WestWrestlerId { get; set; }
    public Wrestler? WestWrestler { get; set; }

    public Guid? WinnerId { get; set; }
    public Wrestler? Winner { get; set; }

    public DateTimeOffset ScheduledAt { get; set; }
}
