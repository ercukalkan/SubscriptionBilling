using MediatR;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Domain.Aggregates.Invoices;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.Events;
using SubscriptionBilling.Domain.Repositories;

namespace SubscriptionBilling.Application.Subscriptions.EventHandlers;

public sealed class BillingCycleCompletedEventHandler
    : INotificationHandler<DomainEventNotification<BillingCycleCompletedEvent>>
{
    private readonly IInvoiceRepository _invoiceRepository;

    public BillingCycleCompletedEventHandler(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task Handle(
        DomainEventNotification<BillingCycleCompletedEvent> notification,
        CancellationToken cancellationToken)
    {
        var @event = notification.Event;

        var invoice = Invoice.Create(
            customerId: @event.CustomerId,
            subscriptionId: @event.SubscriptionId,
            currency: @event.Price.Currency,
            issuedDate: @event.PeriodStart,
            dueDate: @event.PeriodStart.AddDays(7));

        invoice.AddLineItem(
            description: $"{@event.PlanName} subscription — {FormatPeriod(@event.PeriodStart, @event.PeriodEnd)}",
            quantity: 1,
            unitPrice: @event.Price);

        invoice.Issue();

        await _invoiceRepository.AddAsync(invoice, cancellationToken);
    }

    private static string FormatPeriod(DateTime start, DateTime end) =>
        $"{start:MMM dd, yyyy} – {end:MMM dd, yyyy}";
}
