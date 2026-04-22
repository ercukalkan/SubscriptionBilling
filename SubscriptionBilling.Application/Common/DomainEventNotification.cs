using MediatR;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Application.Common;

/// <summary>
/// Wraps a domain event so it can be dispatched via MediatR without coupling
/// the Domain layer to MediatR.
/// </summary>
public sealed record DomainEventNotification<TEvent>(TEvent Event) : INotification
    where TEvent : IDomainEvent;
