using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.Enumerations;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.Events;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Aggregates.Subscriptions;

public sealed class Subscription : AggregateRoot<SubscriptionId>
{
    public CustomerId CustomerId { get; private set; }
    public string PlanName { get; private set; }
    public Money Price { get; private set; }
    public BillingCycle BillingCycle { get; private set; }
    public SubscriptionStatus Status { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public DateTime? NextBillingDate { get; private set; }

    // Parameterless constructor required by EF Core for entity materialization.
    private Subscription() { CustomerId = default!; PlanName = default!; Price = default!; }

    private Subscription(
        SubscriptionId id,
        CustomerId customerId,
        string planName,
        Money price,
        BillingCycle billingCycle,
        DateTime startDate) : base(id)
    {
        CustomerId = customerId;
        PlanName = planName;
        Price = price;
        BillingCycle = billingCycle;
        Status = SubscriptionStatus.Active;
        StartDate = startDate;
        NextBillingDate = CalculateNextBillingDate(startDate, billingCycle);
    }

    public static Subscription Create(
        CustomerId customerId,
        string planName,
        Money price,
        BillingCycle billingCycle,
        DateTime startDate)
    {
        ArgumentNullException.ThrowIfNull(customerId);

        if (string.IsNullOrWhiteSpace(planName))
            throw new ArgumentException("Plan name cannot be empty.", nameof(planName));

        if (startDate == default)
            throw new ArgumentException("Start date must be a valid date.", nameof(startDate));

        var subscription = new Subscription(SubscriptionId.New(), customerId, planName, price, billingCycle, startDate);

        // Business rule: activating a subscription generates the first invoice.
        // The SubscriptionActivatedEvent is handled in the Application layer to create the invoice.
        subscription.RaiseDomainEvent(new SubscriptionActivatedEvent(
            subscription.Id,
            customerId,
            planName,
            price,
            startDate,
            subscription.NextBillingDate!.Value));

        return subscription;
    }

    public void Cancel(DateTime cancellationDate)
    {
        if (Status == SubscriptionStatus.Cancelled)
            throw new InvalidOperationException("Subscription is already cancelled.");

        if (Status == SubscriptionStatus.Expired)
            throw new InvalidOperationException("Cannot cancel an expired subscription.");

        Status = SubscriptionStatus.Cancelled;
        EndDate = cancellationDate;
        NextBillingDate = null;

        // Business rule: cancelling stops future invoices; existing invoice history remains.
        RaiseDomainEvent(new SubscriptionCancelledEvent(Id, CustomerId, cancellationDate));
    }

    public void Pause()
    {
        if (Status != SubscriptionStatus.Active)
            throw new InvalidOperationException("Only active subscriptions can be paused.");

        Status = SubscriptionStatus.Paused;
    }

    public void Resume()
    {
        if (Status != SubscriptionStatus.Paused)
            throw new InvalidOperationException("Only paused subscriptions can be resumed.");

        Status = SubscriptionStatus.Active;
        NextBillingDate = CalculateNextBillingDate(DateTime.UtcNow, BillingCycle);
    }

    public void Expire()
    {
        if (Status is SubscriptionStatus.Cancelled or SubscriptionStatus.Expired)
            throw new InvalidOperationException($"Cannot expire a subscription with status {Status}.");

        Status = SubscriptionStatus.Expired;
        EndDate = DateTime.UtcNow;
        NextBillingDate = null;
    }

    // Business rule: each billing cycle generates a new invoice.
    // Called by a scheduled job when NextBillingDate is reached.
    public void RenewBillingCycle()
    {
        if (Status != SubscriptionStatus.Active)
            throw new InvalidOperationException(
                $"Cannot renew billing cycle for a subscription with status '{Status}'.");

        var periodStart = NextBillingDate!.Value;
        var periodEnd = CalculateNextBillingDate(periodStart, BillingCycle);

        NextBillingDate = periodEnd;

        RaiseDomainEvent(new BillingCycleCompletedEvent(
            Id,
            CustomerId,
            PlanName,
            Price,
            PeriodStart: periodStart,
            PeriodEnd: periodEnd));
    }

    public bool IsActive() => Status == SubscriptionStatus.Active;

    private static DateTime CalculateNextBillingDate(DateTime from, BillingCycle cycle) =>
        cycle switch
        {
            BillingCycle.Monthly => from.AddMonths(1),
            BillingCycle.Quarterly => from.AddMonths(3),
            BillingCycle.Annual => from.AddYears(1),
            _ => throw new ArgumentOutOfRangeException(nameof(cycle), cycle, null)
        };
}
