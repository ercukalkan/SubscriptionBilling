using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Aggregates.Subscriptions.Events;

public sealed record SubscriptionCancelledEvent(
    SubscriptionId SubscriptionId,
    CustomerId CustomerId,
    DateTime CancelledAt) : IDomainEvent;
