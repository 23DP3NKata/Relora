using Relora.Identity.Application.Commands;
using System.Text;
using FluentValidation;

namespace Relora.Identity.Application.Validators;

public sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.token).NotEmpty();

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
