using System.Collections.Generic;

namespace DevJungles.MappersDiscussion.Api.Contracts;

public record PromotionDto(int Id, string Name, List<TournamentDto> Tournaments, List<WrestlerDto> Wrestlers);

