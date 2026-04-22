using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Aggregates.Customers;

public sealed class Customer : AggregateRoot<CustomerId>
{
    private readonly List<SubscriptionId> _subscriptionIds = [];

    public FullName Name { get; private set; }
    public Email Email { get; private set; }
    public Address Address { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Customer holds only ID references — Subscription is its own aggregate
    public IReadOnlyList<SubscriptionId> SubscriptionIds => _subscriptionIds.AsReadOnly();

    // Parameterless constructor required by EF Core for entity materialization.
    private Customer() { Name = default!; Email = default!; Address = default!; }

    private Customer(
        CustomerId id,
        FullName name,
        Email email,
        Address address,
        DateTime createdAt) : base(id)
    {
        Name = name;
        Email = email;
        Address = address;
        IsActive = true;
        CreatedAt = createdAt;
    }

    public static Customer Create(
        string firstName,
        string lastName,
        string email,
        string street,
        string city,
        string state,
        string country,
        string postalCode)
    {
        var id = CustomerId.New();
        var name = FullName.Create(firstName, lastName);
        var emailVo = Email.Create(email);
        var address = Address.Create(street, city, state, country, postalCode);

        return new Customer(id, name, emailVo, address, DateTime.UtcNow);
    }

    // Invariant: only active customers can hold new subscriptions
    public void AddSubscriptionReference(SubscriptionId subscriptionId)
    {
        EnsureIsActive();
        ArgumentNullException.ThrowIfNull(subscriptionId);

        if (_subscriptionIds.Contains(subscriptionId))
            throw new InvalidOperationException(
                $"Subscription '{subscriptionId}' is already linked to this customer.");

        _subscriptionIds.Add(subscriptionId);
    }

    public void RemoveSubscriptionReference(SubscriptionId subscriptionId)
    {
        if (!_subscriptionIds.Remove(subscriptionId))
            throw new InvalidOperationException(
                $"Subscription '{subscriptionId}' is not linked to this customer.");
    }

    public void UpdateEmail(string newEmail)
    {
        EnsureIsActive();
        Email = Email.Create(newEmail);
    }

    public void UpdateAddress(string street, string city, string state, string country, string postalCode)
    {
        EnsureIsActive();
        Address = Address.Create(street, city, state, country, postalCode);
    }

    // Invariant: deactivated customers cannot own active subscriptions
    public void Deactivate()
    {
        if (!IsActive)
            throw new InvalidOperationException("Customer is already deactivated.");

        IsActive = false;
    }

    private void EnsureIsActive()
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot perform this operation on an inactive customer.");
    }
}
