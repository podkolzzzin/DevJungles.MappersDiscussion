namespace DevJungles.MappersDiscussion.Api.Contracts;

public record WrestlerDto(Guid Id, string Shikona, string? RealName, string? Country);
public record CreateWrestlerRequest(string Shikona, string? RealName, string? Country);
