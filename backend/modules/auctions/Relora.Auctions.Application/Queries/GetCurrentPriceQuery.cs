using MediatR;
using Relora.Auctions.Application.Models;

namespace Relora.Auctions.Application.Queries;
public sealed record GetCurrentPriceQuery(Guid AuctionId) : IRequest<CurrentPriceDto>;
