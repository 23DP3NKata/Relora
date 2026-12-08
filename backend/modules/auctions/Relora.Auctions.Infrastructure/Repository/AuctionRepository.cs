using Relora.Auctions.Application.Interfaces;
using Relora.Auctions.Domain;
using Relora.Persistance;

using Microsoft.EntityFrameworkCore;

namespace Relora.Auctions.Infrastructure.Repository;

public class AuctionRepository : IAuctionRepository
{
    private readonly ReloraDbContext _context;

    public AuctionRepository(ReloraDbContext context)
    {
        _context = context;
    }

    public async Task<Auction?> GetAuctionById(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Auctions
            .Include(a => a.Bids)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<Auction?> GetAuctionByLotId(Guid lotId, CancellationToken cancellationToken)
    {
        return await _context.Auctions
            .Where(a => a.LotId == lotId)
            .OrderByDescending(a => a.StartDate)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAuctionAsync(Auction auction, CancellationToken cancellationToken)
    {
        await _context.Auctions.AddAsync(auction, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveAuctionAsync(Auction auction, CancellationToken cancellationToken)
    {
        if (_context.Entry(auction).State == EntityState.Detached)
        {
            _context.Auctions.Attach(auction);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
