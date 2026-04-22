namespace SubscriptionBilling.Application.Common;

/// <summary>
/// Represents a unit of work that flushes all pending changes and dispatches
/// domain events to their handlers in a single atomic operation.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
