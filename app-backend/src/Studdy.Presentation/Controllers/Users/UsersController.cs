using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Studdy.Presentation.Controllers;
using Studdy.Presentation.Models.Users;
using Studdy.Application.Features.Users.Queries.GetPotentialMatches;
using Studdy.Application.Features.Users.Queries.GetUser;
using Studdy.Application.Common.Models;

namespace Studdy.Presentation.Features.Users.Controllers;

[Route("api/users")]
[Authorize]
public class UsersController : BaseController
{
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = GetCurrentUserId();
        var query = new GetUserQuery(userId);
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUser(Guid id)
    {
        var query = new GetUserQuery(id);
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }    [HttpGet("potential-matches")]
    public async Task<IActionResult> GetPotentialMatches([FromQuery] GetPotentialMatchesRequest request)
    {
        var userId = GetCurrentUserId();
        var pagedRequest = new PagedRequest(request.PageNumber, request.PageSize);
        var query = new GetPotentialMatchesQuery(userId, pagedRequest);
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }
}
