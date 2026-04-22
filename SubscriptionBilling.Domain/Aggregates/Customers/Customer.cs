using SubscriptionBilling.Domain.Aggregates.Customers.Entities;
using SubscriptionBilling.Domain.Aggregates.Customers.Enumerations;
using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Aggregates.Customers;

public sealed class Customer : AggregateRoot<CustomerId>
{
    private readonly List<Subscription> _subscriptions = [];

    public FullName Name { get; private set; }
    public Email Email { get; private set; }
    public Address Address { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyList<Subscription> Subscriptions => _subscriptions.AsReadOnly();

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

    // Invariant: customer must be active; plan must not already be active for this customer
    public Subscription AddSubscription(
        string planName,
        Money price,
        BillingCycle billingCycle,
        DateTime startDate)
    {
        EnsureIsActive();

        var hasActivePlan = _subscriptions.Any(s =>
            s.PlanName == planName && s.IsActive());

        if (hasActivePlan)
            throw new InvalidOperationException(
                $"Customer already has an active subscription to plan '{planName}'.");

        var subscription = Subscription.Create(planName, price, billingCycle, startDate);
        _subscriptions.Add(subscription);

        return subscription;
    }

    public void CancelSubscription(SubscriptionId subscriptionId, DateTime cancellationDate)
    {
        var subscription = GetSubscriptionOrThrow(subscriptionId);
        subscription.Cancel(cancellationDate);
    }

    public void PauseSubscription(SubscriptionId subscriptionId)
    {
        var subscription = GetSubscriptionOrThrow(subscriptionId);
        subscription.Pause();
    }

    public void ResumeSubscription(SubscriptionId subscriptionId)
    {
        var subscription = GetSubscriptionOrThrow(subscriptionId);
        subscription.Resume();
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

    // Invariant: deactivating cancels all active subscriptions
    public void Deactivate()
    {
        if (!IsActive)
            throw new InvalidOperationException("Customer is already deactivated.");

        foreach (var subscription in _subscriptions.Where(s => s.IsActive()))
            subscription.Cancel(DateTime.UtcNow);

        IsActive = false;
    }

    private Subscription GetSubscriptionOrThrow(SubscriptionId subscriptionId)
    {
        return _subscriptions.FirstOrDefault(s => s.Id == subscriptionId)
            ?? throw new InvalidOperationException($"Subscription '{subscriptionId}' not found.");
    }

    private void EnsureIsActive()
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot perform this operation on an inactive customer.");
    }
}
