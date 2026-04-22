using Microsoft.EntityFrameworkCore;
using SubscriptionBilling.Domain.Aggregates.Invoices;
using SubscriptionBilling.Domain.Aggregates.Invoices.Enumerations;
using SubscriptionBilling.Domain.Aggregates.Invoices.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;
using SubscriptionBilling.Domain.Repositories;
using SubscriptionBilling.Infrastructure.Persistence;

namespace SubscriptionBilling.Infrastructure.Repositories;

internal sealed class InvoiceRepository : IInvoiceRepository
{
    private readonly AppDbContext _db;

    public InvoiceRepository(AppDbContext db) => _db = db;

    public async Task<Invoice?> GetByIdAsync(InvoiceId id, CancellationToken cancellationToken = default) =>
        await _db.Invoices
            .Include("_lineItems")
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Invoice>> GetDraftsBySubscriptionIdAsync(
        SubscriptionId subscriptionId,
        CancellationToken cancellationToken = default)
    {
        return await _db.Invoices
            .Include("_lineItems")
            .Where(i => i.SubscriptionId == subscriptionId && i.Status == InvoiceStatus.Draft)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Invoice invoice, CancellationToken cancellationToken = default) =>
        await _db.Invoices.AddAsync(invoice, cancellationToken);

    public Task UpdateAsync(Invoice invoice, CancellationToken cancellationToken = default)
    {
        _db.Invoices.Update(invoice);
        return Task.CompletedTask;
    }
}
