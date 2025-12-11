namespace DevJungles.MappersDiscussion.Domain.Entities;

public class Banzuke
{
    public int TournamentId { get; set; }
    public Tournament Tournament { get; set; }

    public int WrestlerId { get; set; }
    public Wrestler Wrestler { get; set; }

    public Rank Rank { get; set; }
}

