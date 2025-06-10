using System;

namespace Studdy.Presentation.Models.Users;

public record GetUserRequest(Guid Id);

public record GetPotentialMatchesRequest(
    int PageNumber = 1,
    int PageSize = 10
);
