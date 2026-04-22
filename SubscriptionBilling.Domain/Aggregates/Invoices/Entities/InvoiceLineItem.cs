using SubscriptionBilling.Domain.Aggregates.Invoices.ValueObjects;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Aggregates.Invoices.Entities;

public sealed class InvoiceLineItem : Entity<InvoiceLineItemId>
{
    public string Description { get; private set; }
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; }
    public Money Total => Money.Create(UnitPrice.Amount * Quantity, UnitPrice.Currency);

    // Parameterless constructor required by EF Core for entity materialization.
    private InvoiceLineItem() { Description = default!; UnitPrice = default!; }

    private InvoiceLineItem(
        InvoiceLineItemId id,
        string description,
        int quantity,
        Money unitPrice) : base(id)
    {
        Description = description;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    internal static InvoiceLineItem Create(string description, int quantity, Money unitPrice)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be empty.", nameof(description));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

        ArgumentNullException.ThrowIfNull(unitPrice);

        return new(InvoiceLineItemId.New(), description, quantity, unitPrice);
    }
}
