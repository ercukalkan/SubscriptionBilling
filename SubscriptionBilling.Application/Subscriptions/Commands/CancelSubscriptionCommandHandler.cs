using MediatR;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.Events;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;
using SubscriptionBilling.Domain.Common;
using SubscriptionBilling.Domain.Repositories;

namespace SubscriptionBilling.Application.Subscriptions.Commands;

public sealed class CancelSubscriptionCommandHandler : IRequestHandler<CancelSubscriptionCommand>
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IPublisher _publisher;

    public CancelSubscriptionCommandHandler(
        ISubscriptionRepository subscriptionRepository,
        IPublisher publisher)
    {
        _subscriptionRepository = subscriptionRepository;
        _publisher = publisher;
    }

    public async Task Handle(CancelSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscriptionId = SubscriptionId.Create(request.SubscriptionId);

        var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId, cancellationToken)
            ?? throw new InvalidOperationException($"Subscription '{subscriptionId}' not found.");

        subscription.Cancel(request.CancelledAt);

        await _subscriptionRepository.UpdateAsync(subscription, cancellationToken);

        foreach (IDomainEvent domainEvent in subscription.DomainEvents)
        {
            var notification = (INotification)Activator.CreateInstance(
                typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType()),
                domainEvent)!;

            await _publisher.Publish(notification, cancellationToken);
        }

        subscription.ClearDomainEvents();
    }
}
