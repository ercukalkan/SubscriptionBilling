using MediatR;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.Enumerations;

namespace SubscriptionBilling.Application.Subscriptions.Commands;

public sealed record CreateSubscriptionCommand(
    Guid CustomerId,
    string PlanName,
    decimal PriceAmount,
    string PriceCurrency,
    BillingCycle BillingCycle,
    DateTime StartDate) : IRequest<Guid>;
