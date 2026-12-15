using Relora.Identity.Application.Commands;
using System.Text;
using FluentValidation;

namespace Relora.Identity.Application.Validators;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.username)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(20);

        RuleFor(x => x.email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.password)
            .NotEmpty()
            .MinimumLength(8)
            .Must(p => Encoding.UTF8.GetByteCount(p ?? "") <= 72)
            .WithMessage("Password must be at most 72 bytes");

        RuleFor(x => x.confirmPassword)
            .NotEmpty()
            .Equal(x => x.password)
            .WithMessage("Passwords do not match");
    }
}
