using Relora.Identity.Application.Models;

using MediatR;

namespace Relora.Identity.Application.Commands;

public record ConfirmRegistrationCommand(string email, string code) : IRequest<AuthResult>;
