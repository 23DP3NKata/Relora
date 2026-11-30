using Relora.Identity.Application.Commands;
using Relora.Identity.Application.Interfaces;
using Relora.Identity.Application.Services;
using Relora.Identity.Domain;
using Relora.Shared.Domain.Exceptions;

using MediatR;
using Microsoft.AspNetCore.Http;

namespace Relora.Identity.Application.Handlers;

public sealed class ResetPasswordCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IEmailCodeRepository emailCodeRepository) : IRequestHandler<ResetPasswordCommand>
{
    public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        if (request.password != request.confirmPassword)
        {
            throw new Error("Passwords do not match", StatusCodes.Status400BadRequest);
        }

        var emailCode = await emailCodeRepository.GetByHashAsync(CodeHelper.Hash(request.token), EmailCode.ResetPurpose);

        if (emailCode is null || emailCode.IsExpired)
        {
            throw new Error("The link is invalid or has expired.", StatusCodes.Status400BadRequest);
        }

        var user = await userRepository.GetUserByEmailAsync(emailCode.Email);
        if (user is null)
        {
            throw new Error("The link is invalid or has expired.", StatusCodes.Status400BadRequest);
        }

        await userRepository.ChangePasswordAsync(user, passwordHasher.HashPassword(request.password), cancellationToken);
        await emailCodeRepository.DeleteAsync(emailCode);
    }
}
