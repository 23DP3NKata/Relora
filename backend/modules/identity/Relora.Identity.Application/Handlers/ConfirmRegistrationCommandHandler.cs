using Relora.Identity.Application.Commands;
using Relora.Identity.Application.Interfaces;
using Relora.Identity.Application.Models;
using Relora.Identity.Application.Services;
using Relora.Identity.Domain;
using Relora.Shared.Domain.Exceptions;

using MediatR;
using Microsoft.AspNetCore.Http;

namespace Relora.Identity.Application.Handlers;

public sealed class ConfirmRegistrationCommandHandler(
    ITokenProvider tokenProvider,
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IEmailCodeRepository emailCodeRepository) : IRequestHandler<ConfirmRegistrationCommand, AuthResult>
{
    private const int MaxAttempts = 5;

    public async Task<AuthResult> Handle(ConfirmRegistrationCommand request, CancellationToken cancellationToken)
    {
        var emailCode = await emailCodeRepository.GetByEmailAsync(request.email, EmailCode.RegisterPurpose);

        if (emailCode is null || emailCode.IsExpired || emailCode.Attempts >= MaxAttempts)
        {
            throw new Error("The code is invalid or has expired.", StatusCodes.Status400BadRequest);
        }

        if (emailCode.CodeHash != CodeHelper.Hash(request.code.Trim()))
        {
            emailCode.AddAttempt();
            await emailCodeRepository.SaveAsync(emailCode);
            throw new Error("The code is invalid or has expired.", StatusCodes.Status400BadRequest);
        }

        // Someone could take the email or username while the code was pending
        if (await userRepository.GetUserByEmailAsync(emailCode.Email) is not null)
        {
            throw new Error("A user with this email already exists.", StatusCodes.Status409Conflict);
        }

        if (await userRepository.GetUserByUsernameAsync(emailCode.Username!) is not null)
        {
            throw new Error("This username is already taken.", StatusCodes.Status409Conflict);
        }

        var user = User.Create(emailCode.Username!, emailCode.Email, emailCode.PasswordHash!, emailCode.Username!);
        await userRepository.AddUserAsync(user);
        await emailCodeRepository.DeleteAsync(emailCode);

        var accessToken = tokenProvider.GenerateAccessToken(user);
        var refreshTokenValue = tokenProvider.GenerateRefreshToken();
        var refreshToken = RefreshToken.Create(user.Id, refreshTokenValue, DateTime.UtcNow.AddDays(7));
        await refreshTokenRepository.AddRefreshToken(refreshToken);

        return new AuthResult(accessToken, refreshTokenValue);
    }
}
