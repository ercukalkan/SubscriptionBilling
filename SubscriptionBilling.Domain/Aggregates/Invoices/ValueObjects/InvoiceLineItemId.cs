using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Aggregates.Invoices.ValueObjects;

public sealed class InvoiceLineItemId : ValueObject
{
    public Guid Value { get; }

    private InvoiceLineItemId(Guid value) => Value = value;

    public static InvoiceLineItemId New() => new(Guid.NewGuid());

    public static InvoiceLineItemId Create(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("InvoiceLineItem ID cannot be empty.", nameof(value));

        return new(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
}
