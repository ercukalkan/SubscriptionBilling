using MediatR;

namespace SubscriptionBilling.Application.Subscriptions.Commands;

public sealed record CancelSubscriptionCommand(Guid SubscriptionId, DateTime CancelledAt) : IRequest;
