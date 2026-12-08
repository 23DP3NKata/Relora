namespace Relora.Orders.Domain.Enums;

public enum OrderStatus
{
    PendingPayment,
    PaymentExpired,
    Paid,
    AwaitingShipment,
    Shipped,
    Delivered,
    Completed,
    Cancelled,
    Disputed
}
