using MediatR;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.Events;
using SubscriptionBilling.Domain.Repositories;

namespace SubscriptionBilling.Application.Subscriptions.EventHandlers;

/// <summary>
/// Voids any Draft invoices for the cancelled subscription.
/// Issued, Overdue, and Paid invoices are left intact — history is preserved.
/// </summary>
public sealed class SubscriptionCancelledEventHandler
    : INotificationHandler<DomainEventNotification<SubscriptionCancelledEvent>>
{
    private readonly IInvoiceRepository _invoiceRepository;

    public SubscriptionCancelledEventHandler(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task Handle(
        DomainEventNotification<SubscriptionCancelledEvent> notification,
        CancellationToken cancellationToken)
    {
        var @event = notification.Event;

        var draftInvoices = await _invoiceRepository
            .GetDraftsBySubscriptionIdAsync(@event.SubscriptionId, cancellationToken);

        foreach (var invoice in draftInvoices)
        {
            invoice.Void();
            await _invoiceRepository.UpdateAsync(invoice, cancellationToken);
        }
    }
}
