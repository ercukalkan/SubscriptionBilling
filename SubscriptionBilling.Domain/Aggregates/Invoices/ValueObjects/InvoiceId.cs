using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Aggregates.Invoices.ValueObjects;

public sealed class InvoiceId : ValueObject
{
    public Guid Value { get; }

    private InvoiceId(Guid value) => Value = value;

    public static InvoiceId New() => new(Guid.NewGuid());

    public static InvoiceId Create(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("Invoice ID cannot be empty.", nameof(value));

        return new(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
}
