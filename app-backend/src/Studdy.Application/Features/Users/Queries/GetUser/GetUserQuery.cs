using System;
using MediatR;
using Studdy.Application.Common.Models;

namespace Studdy.Application.Features.Users.Queries.GetUser;

public record GetUserQuery(Guid UserId) : IRequest<Result<GetUserResponse>>;
