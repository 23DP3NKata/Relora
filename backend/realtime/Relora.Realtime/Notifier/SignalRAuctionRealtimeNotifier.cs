using Microsoft.AspNetCore.SignalR;
using Relora.Auctions.Application.Interfaces;
using Relora.Realtime.Hubs;

namespace Relora.Realtime.Notifier;

public sealed class SignalRAuctionRealtimeNotifier(IHubContext<AuctionHub> hubContext) : IAuctionRealtimeNotifier
{
    private readonly IHubContext<AuctionHub> _hubContext = hubContext;

    public Task BidPlaced(Guid auctionId, Guid bidderId, decimal amount, string currency)
    {
        return _hubContext.Clients.Group(AuctionHub.GroupName(auctionId)).SendAsync
        (
            "BidPlaced",
            new { auctionId, bidderId, amount, currency }
        );
    }

    public Task AuctionEnded(Guid auctionId, Guid? winnerId, Guid? winningBidId)
    {
        return _hubContext.Clients.Group(AuctionHub.GroupName(auctionId)).SendAsync
        (
            "AuctionEnded",
            new { auctionId, winnerId, winningBidId }
        );
    }

    public Task AuctionStarted(Guid auctionId, Guid? lotId)
    {
        var payload = new { auctionId, lotId };
        var auctionNotification = _hubContext.Clients.Group(AuctionHub.GroupName(auctionId)).SendAsync
        (
            "AuctionStarted",
            payload
        );

        if (!lotId.HasValue || lotId.Value == Guid.Empty)
        {
            return auctionNotification;
        }

        var lotNotification = _hubContext.Clients.Group(AuctionHub.LotGroupName(lotId.Value)).SendAsync
        (
            "AuctionStarted",
            payload
        );

        return Task.WhenAll(auctionNotification, lotNotification);
    }
}
