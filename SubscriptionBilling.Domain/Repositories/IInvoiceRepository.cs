using SubscriptionBilling.Domain.Aggregates.Invoices;
using SubscriptionBilling.Domain.Aggregates.Invoices.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;

namespace SubscriptionBilling.Domain.Repositories;

public interface IInvoiceRepository
{
    Task<Invoice?> GetByIdAsync(InvoiceId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Invoice>> GetDraftsBySubscriptionIdAsync(SubscriptionId subscriptionId, CancellationToken cancellationToken = default);
    Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default);
    Task UpdateAsync(Invoice invoice, CancellationToken cancellationToken = default);
}
