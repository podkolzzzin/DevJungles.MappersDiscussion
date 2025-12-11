namespace DevJungles.MappersDiscussion.Api.Contracts;

public record TournamentDto(Guid Id, string Name, DateOnly StartDate, DateOnly EndDate);
public record CreateTournamentRequest(string Name, DateOnly StartDate, DateOnly EndDate);
public record UpcomingTournamentDto(Guid Id, string Name, DateOnly StartDate, DateOnly EndDate, int BoutsCount);
