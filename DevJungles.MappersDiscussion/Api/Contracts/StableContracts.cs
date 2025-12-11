using System.Collections.Generic;

namespace DevJungles.MappersDiscussion.Api.Contracts;

public record StableDto(int Id, string Name, List<WrestlerDto> Wrestlers, PromotionDto Promotion);

