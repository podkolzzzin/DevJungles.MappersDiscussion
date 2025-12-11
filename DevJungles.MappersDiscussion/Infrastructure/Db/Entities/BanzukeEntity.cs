namespace DevJungles.MappersDiscussion.Infrastructure.Db.Entities;

public class BanzukeEntity
{
    public int TournamentId { get; set; }
    public TournamentEntity Tournament { get; set; }

    public int WrestlerId { get; set; }
    public WrestlerEntity Wrestler { get; set; }

    public Rank Rank { get; set; }
}

