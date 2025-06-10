#nullable enable
using System;
using System.Collections.Generic;

namespace Studdy.Application.Features.Users.UserMatches.Queries.GetUserMatches;

public record GetUserMatchesResponse(
    IEnumerable<UserMatchDto> Matches
);

public record UserMatchDto(
    Guid Id,
    Guid InitiatorId,
    Guid TargetId,
    string Status,
    DateTime? MatchedAt,
    DateTime CreatedAt,
    UserDto Initiator,
    UserDto Target
);

public record UserDto(
    Guid Id,
    string Username,
    string FirstName,
    string LastName,
    string? StudyField,
    string? University
);
