#nullable enable
using System;
using MediatR;
using Studdy.Application.Common.Models;

namespace Studdy.Application.Features.Users.Commands.RegisterUser;

public record RegisterUserCommand(
    string Username,
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? Bio,
    string? StudyField,
    string? University,
    int Age
) : IRequest<Result<RegisterUserResponse>>;
