using System;

namespace Studdy.Presentation.Models.Auth;

public record RegisterUserRequest(
    string Username,
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? Bio,
    string? StudyField,
    string? University,
    int Age
);

public record LoginUserRequest(
    string Email,
    string Password
);
