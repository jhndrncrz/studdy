#nullable enable
using System;

namespace Studdy.Application.Features.Users.Queries.GetUser;

public record GetUserResponse(
    Guid Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    string? Bio,
    string? StudyField,
    string? University,
    int Age,
    DateTime CreatedAt
);
