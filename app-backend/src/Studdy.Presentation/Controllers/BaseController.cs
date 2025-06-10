using System;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Studdy.Application.Common.Interfaces;
using Studdy.Application.Common.Models;

namespace Studdy.Presentation.Controllers;

[ApiController]
public abstract class BaseController : ControllerBase
{
    private IMediator? _mediator;
    private ICurrentUserService? _currentUserService;

    protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();
    protected ICurrentUserService CurrentUserService => _currentUserService ??= HttpContext.RequestServices.GetRequiredService<ICurrentUserService>();

    protected Guid GetCurrentUserId()
    {
        return CurrentUserService.UserId ?? throw new UnauthorizedAccessException("User is not authenticated");
    }

    protected string? GetCurrentUserName() => CurrentUserService.UserName;
    
    protected bool IsUserAuthenticated() => CurrentUserService.IsAuthenticated;

    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return BadRequest(new { error = result.Error });
    }

    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
        {
            return Ok();
        }

        return BadRequest(new { error = result.Error });
    }
}