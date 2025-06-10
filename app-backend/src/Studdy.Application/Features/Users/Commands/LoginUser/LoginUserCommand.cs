using System;
using MediatR;
using Studdy.Application.Common.Models;

namespace Studdy.Application.Features.Users.Commands.LoginUser;

public record LoginUserCommand(
    string Email,
    string Password
) : IRequest<Result<LoginUserResponse>>;
