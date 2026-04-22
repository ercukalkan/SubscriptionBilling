using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Aggregates.Invoices.ValueObjects;

public sealed class InvoiceLineItemId : ValueObject
{
    public Guid Value { get; }

    private InvoiceLineItemId(Guid value) => Value = value;

    public static InvoiceLineItemId New() => new(Guid.NewGuid());

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
}
