using Relora.Orders.Application.Models;

using MediatR;

namespace Relora.Orders.Application.Queries;

public sealed record GetOrderDetailsQuery(Guid orderId, Guid userId) : IRequest<OrderDetailsDto>;
