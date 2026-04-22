using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;

public sealed class SubscriptionId : ValueObject
{
    public Guid Value { get; }

    private SubscriptionId(Guid value) => Value = value;

    public static SubscriptionId New() => new(Guid.NewGuid());

    public static SubscriptionId Create(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("Subscription ID cannot be empty.", nameof(value));

        return new(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
}
