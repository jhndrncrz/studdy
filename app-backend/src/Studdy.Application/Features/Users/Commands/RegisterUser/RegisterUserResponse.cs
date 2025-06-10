using System;

namespace Studdy.Application.Features.Users.Commands.RegisterUser;

public record RegisterUserResponse(
    Guid Id,
    string Username,
    string Email,
    string Token
);
