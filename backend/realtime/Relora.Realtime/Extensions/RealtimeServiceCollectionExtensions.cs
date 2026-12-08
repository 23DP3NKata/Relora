using Relora.Auctions.Application.Interfaces;
using Relora.Realtime.Notifier;
using Microsoft.Extensions.DependencyInjection;

namespace Relora.Realtime.Extensions;

public static class RealtimeServiceCollectionExtensions
{
    public static IServiceCollection AddReloraRealtime(this IServiceCollection services)
    {
        services.AddSignalR();

        services.AddScoped<
            IAuctionRealtimeNotifier,
            SignalRAuctionRealtimeNotifier>();

        return services;
    }
}
