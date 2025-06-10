using System;
using Studdy.Domain.Features.Users.UserMatches;

namespace Studdy.Presentation.Models.Users.UserMatches;

public record CreateUserMatchRequest(Guid TargetUserId);

public record GetUserMatchesRequest(UserMatchStatus? Status = null);
