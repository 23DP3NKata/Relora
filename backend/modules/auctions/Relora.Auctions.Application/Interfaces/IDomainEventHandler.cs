using Relora.Shared.Domain.Abstractions;

namespace Relora.Auctions.Application.Interfaces;
public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task Handle(TEvent domainEvent, CancellationToken ct);
}
