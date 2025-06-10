using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Studdy.Presentation.Controllers;
using Studdy.Presentation.Models.Auth;
using Studdy.Application.Features.Users.Commands.LoginUser;
using Studdy.Application.Features.Users.Commands.RegisterUser;

namespace Studdy.Presentation.Features.Auth.Controllers;

[Route("api/auth")]
public class AuthController : BaseController
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
    {
        var command = new RegisterUserCommand(
            request.Username,
            request.Email,
            request.Password,
            request.FirstName,
            request.LastName,
            request.Bio,
            request.StudyField,
            request.University,
            request.Age
        );

        var result = await Mediator.Send(command);
        return HandleResult(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserRequest request)
    {
        var command = new LoginUserCommand(request.Email, request.Password);
        var result = await Mediator.Send(command);
        return HandleResult(result);
    }
}
