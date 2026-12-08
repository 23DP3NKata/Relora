using MediatR;

namespace Relora.Items.Application.Commands;

public record DeleteLotCommand (Guid lotId, Guid sellerId) : IRequest;