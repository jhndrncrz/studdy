using System;
using MediatR;
using Studdy.Application.Common.Models;
using Studdy.Domain.Features.Users.UserMatches;

namespace Studdy.Application.Features.Users.UserMatches.Queries.GetUserMatches;

public record GetUserMatchesQuery(
    Guid UserId,
    UserMatchStatus? Status = null
) : IRequest<Result<GetUserMatchesResponse>>;
