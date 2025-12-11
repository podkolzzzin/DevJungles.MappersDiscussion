using System.Collections.Generic;

namespace DevJungles.MappersDiscussion.Domain.Entities;

public class Promotion
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Tournament> Tournaments { get; set; }
    public List<Wrestler> Wrestlers { get; set; }
    public List<Stable> Stables { get; set; }
}
