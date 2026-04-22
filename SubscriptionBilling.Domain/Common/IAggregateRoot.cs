namespace SubscriptionBilling.Domain.Common;

/// <summary>
/// Marker interface used by infrastructure to discover aggregate roots with pending domain events.
/// </summary>
public interface IAggregateRoot
{
    IReadOnlyList<IDomainEvent> DomainEvents { get; }
    void ClearDomainEvents();
}
