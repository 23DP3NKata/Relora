using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;

using Relora.Auctions.Application.Models;
using Relora.Auctions.Application.Queries;
using Relora.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Relora.Auctions.Application.Handlers.Queries;
public sealed class GetCurrentPriceQueryHandler : IRequestHandler<GetCurrentPriceQuery, CurrentPriceDto>
{
    private readonly ReloraDbContext _context;

    public GetCurrentPriceQueryHandler(ReloraDbContext context)
    {
        _context = context;
    }

    public Task<CurrentPriceDto> Handle(GetCurrentPriceQuery request, CancellationToken cancellationToken)
    {
        var dto = _context.Auctions
            .Where(a => a.Id == request.AuctionId)
            .Select(a => new CurrentPriceDto
            {
                AuctionId = a.Id,
                Price = a.CurrentPrice.Amount,
                Currency = a.CurrentPrice.Currency,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            throw new InvalidOperationException("Auction not found");
        }

        return dto;
    }
}
