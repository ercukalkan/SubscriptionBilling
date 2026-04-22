using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Aggregates.Subscriptions.Events;

public sealed record BillingCycleCompletedEvent(
    SubscriptionId SubscriptionId,
    CustomerId CustomerId,
    string PlanName,
    Money Price,
    DateTime PeriodStart,
    DateTime PeriodEnd) : IDomainEvent;
