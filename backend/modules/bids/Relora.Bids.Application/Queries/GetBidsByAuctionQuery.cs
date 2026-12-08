using Relora.Bids.Application.Models;

using MediatR;

namespace Relora.Bids.Application.Queries;

public sealed record GetBidsByAuctionQuery(
    Guid AuctionId,
    Guid? ViewerUserId = null,
    bool ViewerIsAdmin = false) : IRequest<IReadOnlyList<BidsByAuctionDto>>;
