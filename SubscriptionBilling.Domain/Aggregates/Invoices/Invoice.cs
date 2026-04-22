using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Invoices.Entities;
using SubscriptionBilling.Domain.Aggregates.Invoices.Enumerations;
using SubscriptionBilling.Domain.Aggregates.Invoices.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Aggregates.Invoices;

public sealed class Invoice : AggregateRoot<InvoiceId>
{
    private readonly List<InvoiceLineItem> _lineItems = [];

    public CustomerId CustomerId { get; private set; }
    public SubscriptionId SubscriptionId { get; private set; }
    public InvoiceStatus Status { get; private set; }
    public DateTime IssuedDate { get; private set; }
    public DateTime DueDate { get; private set; }
    public DateTime? PaidDate { get; private set; }
    public string Currency { get; private set; }

    public IReadOnlyList<InvoiceLineItem> LineItems => _lineItems.AsReadOnly();

    public Money Subtotal => _lineItems.Aggregate(
        Money.Create(0, Currency),
        (sum, item) => sum + item.Total);

    // Parameterless constructor required by EF Core for entity materialization.
    private Invoice() { CustomerId = default!; SubscriptionId = default!; Currency = default!; }

    private Invoice(
        InvoiceId id,
        CustomerId customerId,
        SubscriptionId subscriptionId,
        string currency,
        DateTime issuedDate,
        DateTime dueDate) : base(id)
    {
        CustomerId = customerId;
        SubscriptionId = subscriptionId;
        Currency = currency;
        Status = InvoiceStatus.Draft;
        IssuedDate = issuedDate;
        DueDate = dueDate;
    }

    public static Invoice Create(
        CustomerId customerId,
        SubscriptionId subscriptionId,
        string currency,
        DateTime issuedDate,
        DateTime dueDate)
    {
        ArgumentNullException.ThrowIfNull(customerId);
        ArgumentNullException.ThrowIfNull(subscriptionId);

        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            throw new ArgumentException("Currency must be a 3-letter ISO 4217 code.", nameof(currency));

        if (dueDate < issuedDate)
            throw new ArgumentException("Due date cannot be before the issued date.", nameof(dueDate));

        return new(InvoiceId.New(), customerId, subscriptionId, currency.ToUpperInvariant(), issuedDate, dueDate);
    }

    // Invariant: line items can only be added while in Draft
    public InvoiceLineItem AddLineItem(string description, int quantity, Money unitPrice)
    {
        EnsureDraft();

        if (unitPrice.Currency != Currency)
            throw new InvalidOperationException(
                $"Line item currency '{unitPrice.Currency}' does not match invoice currency '{Currency}'.");

        var lineItem = InvoiceLineItem.Create(description, quantity, unitPrice);
        _lineItems.Add(lineItem);
        return lineItem;
    }

    public void RemoveLineItem(InvoiceLineItemId lineItemId)
    {
        EnsureDraft();

        var item = _lineItems.FirstOrDefault(l => l.Id == lineItemId)
            ?? throw new InvalidOperationException($"Line item '{lineItemId}' not found.");

        _lineItems.Remove(item);
    }

    // Invariant: must have at least one line item to issue
    public void Issue()
    {
        EnsureDraft();

        if (_lineItems.Count == 0)
            throw new InvalidOperationException("Cannot issue an invoice with no line items.");

        Status = InvoiceStatus.Issued;
    }

    public void MarkAsPaid(DateTime paidDate)
    {
        if (Status != InvoiceStatus.Issued && Status != InvoiceStatus.Overdue)
            throw new InvalidOperationException($"Cannot mark a '{Status}' invoice as paid.");

        Status = InvoiceStatus.Paid;
        PaidDate = paidDate;
    }

    public void MarkAsOverdue()
    {
        if (Status != InvoiceStatus.Issued)
            throw new InvalidOperationException("Only issued invoices can be marked as overdue.");

        Status = InvoiceStatus.Overdue;
    }

    // Invariant: only Draft or Issued invoices can be voided
    public void Void()
    {
        if (Status is InvoiceStatus.Paid or InvoiceStatus.Void)
            throw new InvalidOperationException($"Cannot void a '{Status}' invoice.");

        Status = InvoiceStatus.Void;
    }

    private void EnsureDraft()
    {
        if (Status != InvoiceStatus.Draft)
            throw new InvalidOperationException($"Operation is only allowed on Draft invoices. Current status: {Status}.");
    }
}
