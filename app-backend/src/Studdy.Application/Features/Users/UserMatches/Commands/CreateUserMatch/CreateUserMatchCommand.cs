using System;
using MediatR;
using Studdy.Application.Common.Models;

namespace Studdy.Application.Features.Users.UserMatches.Commands.CreateUserMatch;

public record CreateUserMatchCommand(
    Guid InitiatorId,
    Guid TargetId
) : IRequest<Result<CreateUserMatchResponse>>;
