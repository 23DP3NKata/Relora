using Relora.Identity.Application.Commands;
using Relora.Identity.Application.Interfaces;
using Relora.Identity.Application.Services;
using Relora.Identity.Domain;
using Relora.Shared.Application.Emails;

using MediatR;
using Microsoft.Extensions.Configuration;

namespace Relora.Identity.Application.Handlers;

public sealed class ForgotPasswordCommandHandler(
    IUserRepository userRepository,
    IEmailCodeRepository emailCodeRepository,
    IEmailSender emailSender,
    IConfiguration configuration) : IRequestHandler<ForgotPasswordCommand>
{
    public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetUserByEmailAsync(request.email);

        // Same answer for unknown emails, so nobody can check who is registered
        if (user is null)
        {
            return;
        }

        var token = CodeHelper.NewLongToken();
        var emailCode = new EmailCode(
            user.Email,
            EmailCode.ResetPurpose,
            CodeHelper.Hash(token),
            DateTime.UtcNow.AddMinutes(30));

        await emailCodeRepository.ReplaceAsync(emailCode);

        var link = $"{configuration["PublicSite:Url"]}/en/reset-password?token={token}";

        var body = $"""
            <p>We received a request to reset your Relora password.</p>
            <p><a href="{link}">Reset password</a></p>
            <p style="color:#6b7280;font-size:12px;">The link is valid for 30 minutes. If you did not ask for it, just ignore this email.</p>
            """;

        await emailSender.SendAsync(user.Email, "Reset your Relora password", body, cancellationToken);
    }
}
