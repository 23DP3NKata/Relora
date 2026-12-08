using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Relora.Orders.Domain.Enums;

namespace Relora.Orders.Application.Models;

public sealed class OrderDetailsDto
{
    public Guid Id { get; init; }
    public Guid AuctionId { get; init; }
    public Guid SellerId { get; init; }
    public Guid BuyerId { get; init; }
    public OrderStatus Status { get; init; }
    public string OrderStatusName { get; init; } = default!;
    public decimal Price { get; init; }
    public decimal ShippingPrice { get; init; }
    public decimal TotalPrice { get; init; }
    public string Currency { get; init; } = default!;
    public string ShippingCurrency { get; init; } = default!;
    public string ShippingOriginCountry { get; init; } = default!;
    public string ShipsToCountries { get; init; } = default!;
    public int ShippingHandlingDays { get; init; }
    public DateTime? ShipByUtc { get; init; }
    public DateTime? ShippedAtUtc { get; init; }
    public DateTime? DeliveredAtUtc { get; init; }
    public DateTime? CompletedAtUtc { get; init; }
    public string? CarrierName { get; init; }
    public string? TrackingNumber { get; init; }
    public ShippingAddressDto? ShippingAddress { get; init; }
    public bool CanViewShippingAddress { get; init; }
    public DateTime PaymentDeadlineUtc { get; init; }
    public DateTime? PaidAtUtc { get; init; }
    public OrderDisputeDto? Dispute { get; init; }
}
