using FluentValidation;

namespace Studdy.Application.Features.Users.UserMatches.Commands.CreateUserMatch;

public class CreateUserMatchValidator : AbstractValidator<CreateUserMatchCommand>
{
    public CreateUserMatchValidator()
    {
        RuleFor(x => x.InitiatorId)
            .NotEmpty();

        RuleFor(x => x.TargetId)
            .NotEmpty();

        RuleFor(x => x)
            .Must(x => x.InitiatorId != x.TargetId)
            .WithMessage("Cannot match with yourself");
    }
}
