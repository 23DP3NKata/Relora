using Relora.Shared.Domain.Abstractions;

namespace Relora.Orders.Domain.Events;

public class OrderPaidDomainEvent : IDomainEvent
{
    public Guid OrderId { get; }
    public DateTime OccurredAt { get; }

    public OrderPaidDomainEvent(Guid orderId, DateTime paidAt)
    {
        OrderId = orderId;
        OccurredAt = paidAt;
    }
}
