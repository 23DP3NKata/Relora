using MediatR;

namespace Relora.Auctions.Application.Commands;

public sealed record CreateAuctionCommand(Guid LotId, Guid UserId, bool IsAdmin) : IRequest<Guid>;
