using Relora.Shared.Domain.Abstractions;

namespace Relora.Auctions.Domain.Events;

public sealed class AuctionStartedDomainEvent : IDomainEvent
{
    public Guid AuctionId { get; }

    public Guid? LotId { get; }

    public DateTime StartDate { get; }

    public DateTime EndDate { get; }

    public DateTime OccurredAt { get; }

    public AuctionStartedDomainEvent(
        Guid auctionId,
        Guid? lotId,
        DateTime startDate,
        DateTime endDate,
        DateTime occurredAt)
    {
        AuctionId = auctionId;
        LotId = lotId;
        StartDate = startDate;
        EndDate = endDate;
        OccurredAt = occurredAt;
    }
}
