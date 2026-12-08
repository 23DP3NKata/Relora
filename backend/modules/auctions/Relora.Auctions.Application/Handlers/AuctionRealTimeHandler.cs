using Relora.Auctions.Application.Interfaces;
using Relora.Auctions.Domain.Events;

using MediatR;

namespace Relora.Auctions.Application.Handlers;
public sealed class AuctionRealTimeHandler(IAuctionRealtimeNotifier auctionRealtimeNotifier)
    : INotificationHandler<AuctionStartedDomainEvent>,
      INotificationHandler<AuctionEndedDomainEvent>,
      INotificationHandler<BidPlacedDomainEvent>
{
    private readonly IAuctionRealtimeNotifier _auctionRealtimeNotifier = auctionRealtimeNotifier;

    public async Task Handle(AuctionEndedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        await _auctionRealtimeNotifier.AuctionEnded(
            domainEvent.AuctionId,
            domainEvent.WinnerId,
            domainEvent.WinningBidId);
    }

    public async Task Handle(AuctionStartedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        await _auctionRealtimeNotifier.AuctionStarted(domainEvent.AuctionId, domainEvent.LotId);
    }

    public async Task Handle(BidPlacedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        await _auctionRealtimeNotifier.BidPlaced(
            domainEvent.AuctionId,
            domainEvent.UserId,
            domainEvent.Money.Amount,
            domainEvent.Money.Currency
        );
    }
}
