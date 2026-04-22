using MediatR;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Domain.Aggregates.Invoices;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.Events;
using SubscriptionBilling.Domain.Repositories;

namespace SubscriptionBilling.Application.Subscriptions.EventHandlers;

public sealed class SubscriptionActivatedEventHandler
    : INotificationHandler<DomainEventNotification<SubscriptionActivatedEvent>>
{
    private readonly IInvoiceRepository _invoiceRepository;

    public SubscriptionActivatedEventHandler(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task Handle(
        DomainEventNotification<SubscriptionActivatedEvent> notification,
        CancellationToken cancellationToken)
    {
        var @event = notification.Event;

        // Create the first invoice covering the first billing period
        var invoice = Invoice.Create(
            customerId: @event.CustomerId,
            subscriptionId: @event.SubscriptionId,
            currency: @event.Price.Currency,
            issuedDate: @event.StartDate,
            dueDate: @event.StartDate.AddDays(7));

        invoice.AddLineItem(
            description: $"{@event.PlanName} subscription — {FormatPeriod(@event.StartDate, @event.NextBillingDate)}",
            quantity: 1,
            unitPrice: @event.Price);

        invoice.Issue();

        await _invoiceRepository.AddAsync(invoice, cancellationToken);
    }

    private static string FormatPeriod(DateTime start, DateTime end) =>
        $"{start:MMM dd, yyyy} – {end:MMM dd, yyyy}";
}
