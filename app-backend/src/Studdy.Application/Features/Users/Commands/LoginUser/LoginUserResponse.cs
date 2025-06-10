using System;

namespace Studdy.Application.Features.Users.Commands.LoginUser;

public record LoginUserResponse(
    Guid Id,
    string Username,
    string Email,
    string Token
);
