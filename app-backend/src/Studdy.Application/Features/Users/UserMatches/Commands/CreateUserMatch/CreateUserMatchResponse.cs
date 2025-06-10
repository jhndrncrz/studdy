using System;

namespace Studdy.Application.Features.Users.UserMatches.Commands.CreateUserMatch;

public record CreateUserMatchResponse(
    Guid MatchId,
    bool IsMutualMatch
);
