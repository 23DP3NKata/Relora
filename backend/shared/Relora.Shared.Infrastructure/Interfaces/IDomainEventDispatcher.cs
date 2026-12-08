using Relora.Shared.Domain.Abstractions;

namespace Relora.Shared.Infrastructure.Interfaces;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken ct);
}
