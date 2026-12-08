using Relora.Orders.Application.Interfaces;
using Relora.Orders.Domain;
using Relora.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Relora.Orders.Infrastructure.Repository;

public sealed class OrdersRepository (ReloraDbContext reloraDbContext) : IOrderRepository
{
    private readonly ReloraDbContext _reloraDbContext = reloraDbContext;

    public async Task AddOrderAsync(Order order, CancellationToken cancellationToken)
    {
        _reloraDbContext.Orders.Add(order);
        await _reloraDbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Order>> GetOrdersByBuyerId(Guid buyerId, CancellationToken cancellationToken)
    {
        return await _reloraDbContext.Orders.Where(o => o.BuyerId == buyerId).ToListAsync(cancellationToken);
    }
    
    public async Task<IReadOnlyList<Order>> GetOrdersBySellerId(Guid sellerId, CancellationToken cancellationToken)
    {
        return await _reloraDbContext.Orders.Where(o => o.SellerId == sellerId).ToListAsync(cancellationToken);
    }

    public async Task<Order?> GetOrderByIdAsync(Guid orderId, CancellationToken cancellationToken)
    {
        return await _reloraDbContext.Orders.FindAsync(new object[] { orderId }, cancellationToken);
    }

    public async Task UpdateOrderAsync(Order order, CancellationToken cancellationToken)
    {
        _reloraDbContext.Orders.Update(order);
        await _reloraDbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteOrderAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await GetOrderByIdAsync(orderId, cancellationToken);

        if (order != null)
        {
            _reloraDbContext.Orders.Remove(order);
            await _reloraDbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<bool> ExistsForAuctionAsync(Guid auctionId, CancellationToken cancellationToken)
    {
        return await _reloraDbContext.Orders.AnyAsync(o => o.AuctionId == auctionId, cancellationToken);
    }

    public async Task<Order> GetOrderDetailsById(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await _reloraDbContext.Orders.FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken);

        if (order == null)
        {
            throw new KeyNotFoundException($"Order with ID {orderId} not found.");
        }

        return order;
    }
}
