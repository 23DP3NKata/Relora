using MediatR;

namespace Relora.Auctions.Application.Commands;

public record StopAuctionCommand(
    Guid AuctionId,
    Guid? UserId = null,
    bool IsAdmin = false,
    bool IsSystem = false) : IRequest;
