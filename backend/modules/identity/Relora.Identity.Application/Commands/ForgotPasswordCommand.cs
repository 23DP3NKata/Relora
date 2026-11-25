using MediatR;

namespace Relora.Identity.Application.Commands;

public record ForgotPasswordCommand(string email) : IRequest;
