using System;
using MediatR;
using Studdy.Application.Common.Models;

namespace Studdy.Application.Features.Users.Queries.GetPotentialMatches;

public record GetPotentialMatchesQuery(
    Guid UserId,
    PagedRequest PagedRequest
) : IRequest<Result<PagedResult<PotentialMatchDto>>>;
