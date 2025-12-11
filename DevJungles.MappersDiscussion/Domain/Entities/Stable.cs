using System.Collections.Generic;
namespace DevJungles.MappersDiscussion.Domain.Entities;
public class Stable
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Wrestler> Wrestlers { get; set; }
    public Promotion Promotion { get; set; }
}
