using Relora.Orders.Domain.Enums;
using Relora.Shared.Domain.Abstractions;

namespace Relora.Orders.Domain.Events;
public class OrderCreatedDomainEvent : IDomainEvent
{
    public Guid OrderId { get; set; }

    public Guid AuctionId { get; set; }
    public Guid SellerId { get; set; }
    public Guid BuyerId { get; set; }

    public OrderStatus Status { get; set; }

    public decimal Price { get; set; }
    public string Currency { get; set; }

    public DateTime PaymentDeadlineUtc { get; set; }
    public DateTime OccurredAt { get; set; }

    public OrderCreatedDomainEvent
    (
        Guid orderId,
        Guid auctionId,
        Guid sellerId,
        Guid buyerId,
        OrderStatus status,
        decimal price,
        string currency,
        DateTime paymentDeadlineUtc
    )
    {
        OrderId = orderId;
        AuctionId = auctionId;
        SellerId = sellerId;
        BuyerId = buyerId;
        Status = status;
        Price = price;
        Currency = currency;
        PaymentDeadlineUtc = paymentDeadlineUtc;
        OccurredAt = DateTime.UtcNow;
    }
}
