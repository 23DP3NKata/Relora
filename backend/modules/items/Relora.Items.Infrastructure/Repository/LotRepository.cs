using Relora.Items.Application.Interfaces;
using Relora.Items.Domain;
using Relora.Persistance;

using Microsoft.EntityFrameworkCore;

namespace Relora.Items.Infrastructure.Repository;
public class LotRepository : ILotRepository
{
    private readonly ReloraDbContext _context;

    public LotRepository(ReloraDbContext context)
    {
        _context = context;
    }


    public async Task<Lot?> GetLotById(Guid? id, CancellationToken cancellationToken)
    {
        return await _context.Lots
            .Include(l => l.Media)
            .Include(l => l.Materials)
            .Include(l => l.SecondaryColors)
            .Include(l => l.Measurements)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Lot>> GetLotsBySellerIdAsync(Guid sellerId, CancellationToken cancellationToken)
    {
        return await _context.Lots
            .AsNoTracking()
            .Include(l => l.Media)
            .Include(l => l.Materials)
            .Include(l => l.SecondaryColors)
            .Include(l => l.Measurements)
            .Where(l => l.SellerId == sellerId)
            .OrderByDescending(l => l.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveLotAsync(Lot lot, CancellationToken cancellationToken)
    {
        _context.Lots.Update(lot);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddLotAsync(Lot lot, CancellationToken cancellationToken)
    {
        await _context.Lots.AddAsync(lot, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteLotAsync(Lot lot, CancellationToken cancellationToken)
    {
        _context.Remove(lot);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public IQueryable<Lot> GetQueryable()
    {
        return _context.Lots
            .Include(x => x.Media)
            .Include(x => x.Materials)
            .Include(x => x.SecondaryColors)
            .Include(x => x.Measurements)
            .AsQueryable()
            .AsNoTracking();
    }
}
