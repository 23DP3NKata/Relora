using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Relora.Auctions.Application.Interfaces;

public interface IAuctionRealtimeNotifier
{
    Task BidPlaced(Guid auctionId, Guid bidderId ,decimal amount, string currency);
    Task AuctionStarted(Guid auctionId, Guid? lotId);
    Task AuctionEnded(Guid auctionId, Guid? winnerId, Guid? winningBidId);
}
