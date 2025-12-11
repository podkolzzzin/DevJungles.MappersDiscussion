namespace DevJungles.MappersDiscussion.Domain.Entities;

public class Wrestler
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Shikona { get; set; } = string.Empty; // ring name
    public string? RealName { get; set; }
    public string? Country { get; set; }

    public ICollection<Bout> EastBouts { get; set; } = new List<Bout>();
    public ICollection<Bout> WestBouts { get; set; } = new List<Bout>();

    public Guid? MentorId { get; set; }
    public Wrestler? Mentor { get; set; }
    public ICollection<Wrestler> Proteges { get; set; } = new List<Wrestler>();
}
