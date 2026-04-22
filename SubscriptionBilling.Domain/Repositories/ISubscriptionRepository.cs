using SubscriptionBilling.Domain.Aggregates.Subscriptions;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;

namespace SubscriptionBilling.Domain.Repositories;

public interface ISubscriptionRepository
{
    Task<Subscription?> GetByIdAsync(SubscriptionId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Subscription>> GetActiveDueForBillingAsync(DateTime asOfDate, CancellationToken cancellationToken = default);
    Task AddAsync(Subscription subscription, CancellationToken cancellationToken = default);
    Task UpdateAsync(Subscription subscription, CancellationToken cancellationToken = default);
}
