using SubscriptionBilling.Application.Common;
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
    private readonly IUnitOfWork _unitOfWork;

    public ProcessDueBillingCyclesJob(
        ISubscriptionRepository subscriptionRepository,
        IUnitOfWork unitOfWork)
    {
        _subscriptionRepository = subscriptionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task ExecuteAsync(DateTime asOfDate, CancellationToken cancellationToken = default)
    {
        var dueSubscriptions = await _subscriptionRepository
            .GetActiveDueForBillingAsync(asOfDate, cancellationToken);

        foreach (var subscription in dueSubscriptions)
        {
            subscription.RenewBillingCycle();

            await _subscriptionRepository.UpdateAsync(subscription, cancellationToken);
            // SaveChangesAsync dispatches BillingCycleCompletedEvent via AppDbContext,
            // which triggers BillingCycleCompletedEventHandler to create and persist the new invoice.
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
