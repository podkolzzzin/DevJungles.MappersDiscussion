namespace DevJungles.MappersDiscussion.Application.Queries;

public record UpcomingTournamentRm(Guid Id, string Name, DateOnly StartDate, DateOnly EndDate, int BoutsCount);

public interface IUpcomingTournamentsQuery
{
    Task<List<UpcomingTournamentRm>> GetUpcomingAsync(DateOnly fromDateInclusive, CancellationToken ct);
}
