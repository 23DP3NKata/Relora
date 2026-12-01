using MediatR;

namespace Relora.Identity.Application.Commands;

public record ResetPasswordCommand(string token, string password, string confirmPassword) : IRequest;
