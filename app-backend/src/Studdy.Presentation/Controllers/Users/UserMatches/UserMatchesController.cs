using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Studdy.Presentation.Controllers;
using Studdy.Presentation.Models.Users.UserMatches;
using Studdy.Application.Features.Users.UserMatches.Commands.CreateUserMatch;
using Studdy.Application.Features.Users.UserMatches.Queries.GetUserMatches;
using Studdy.Domain.Features.Users.UserMatches;

namespace Studdy.Presentation.Controllers;

[Route("api/matches")]
[Authorize]
public class UserMatchesController : BaseController
{    [HttpPost]
    public async Task<IActionResult> CreateMatch([FromBody] CreateUserMatchRequest request)
    {
        var userId = GetCurrentUserId();
        var command = new CreateUserMatchCommand(userId, request.TargetUserId);
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetMatches([FromQuery] GetUserMatchesRequest request)
    {
        var userId = GetCurrentUserId();
        var query = new GetUserMatchesQuery(userId, request.Status);
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }

    [HttpGet("mutual")]
    public async Task<IActionResult> GetMutualMatches()
    {
        var userId = GetCurrentUserId();
        var query = new GetUserMatchesQuery(userId, UserMatchStatus.Mutual);
        var result = await Mediator.Send(query);
        return HandleResult(result);
    }
}
