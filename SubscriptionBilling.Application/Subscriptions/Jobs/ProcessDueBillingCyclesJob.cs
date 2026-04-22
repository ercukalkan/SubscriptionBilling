using MediatR;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Domain.Common;
using SubscriptionBilling.Domain.Repositories;

namespace SubscriptionBilling.Application.Subscriptions.Jobs;

/// <summary>
/// Processes all active subscriptions whose billing date has been reached,
/// advancing each billing cycle and raising BillingCycleCompletedEvent per subscription.
/// Intended to be invoked by a scheduled Infrastructure trigger (e.g. daily background job).
/// </summary>
public sealed class ProcessDueBillingCyclesJob
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IPublisher _publisher;

    public ProcessDueBillingCyclesJob(
        ISubscriptionRepository subscriptionRepository,
        IPublisher publisher)
    {
        _subscriptionRepository = subscriptionRepository;
        _publisher = publisher;
    }

    public async Task ExecuteAsync(DateTime asOfDate, CancellationToken cancellationToken = default)
    {
        var dueSubscriptions = await _subscriptionRepository
            .GetActiveDueForBillingAsync(asOfDate, cancellationToken);

        foreach (var subscription in dueSubscriptions)
        {
            subscription.RenewBillingCycle();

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
}
