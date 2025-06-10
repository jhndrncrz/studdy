#nullable enable
using System;

namespace Studdy.Application.Features.Users.Queries.GetPotentialMatches;

public record PotentialMatchDto(
    Guid Id,
    string Username,
    string FirstName,
    string LastName,
    string? Bio,
    string? StudyField,
    string? University,
    int Age
);
