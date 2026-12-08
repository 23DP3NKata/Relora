using MediatR;
using Relora.Auctions.Application.Models;

namespace Relora.Auctions.Application.Queries;

public record GetAuctionDetailsQuery(
    Guid AuctionId,
    Guid? ViewerUserId = null,
    bool ViewerIsAdmin = false) : IRequest<AuctionDetailsDto>;
