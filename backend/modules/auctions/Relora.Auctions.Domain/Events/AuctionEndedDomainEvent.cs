using Relora.Shared.Domain.Abstractions;
using Relora.Shared.Domain.ValueObjects;

using MediatR;

namespace Relora.Auctions.Domain.Events;

public sealed class AuctionEndedDomainEvent : IDomainEvent
{
    public Guid AuctionId { get; }
    public Guid LotId { get; }
    public Guid? WinnerId { get; }
    public Guid? WinningBidId { get; }
    public Money? WinningMoney { get; }
    public DateTime OccurredAt { get; }

    public AuctionEndedDomainEvent(
        Guid auctionId,
        Guid lotId,
        Guid? winnerId,
        Guid? winningBidId,
        Money? winningMoney,
        DateTime occurredAt)
    {
        AuctionId = auctionId;
        LotId = lotId;
        WinnerId = winnerId;
        WinningBidId = winningBidId;
        WinningMoney = winningMoney;
        OccurredAt = occurredAt;
    }
}
