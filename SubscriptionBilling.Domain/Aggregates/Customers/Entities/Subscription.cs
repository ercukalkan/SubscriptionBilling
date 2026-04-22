using SubscriptionBilling.Domain.Aggregates.Customers.Enumerations;
using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Aggregates.Customers.Entities;

public sealed class Subscription : Entity<SubscriptionId>
{
    public string PlanName { get; private set; }
    public Money Price { get; private set; }
    public BillingCycle BillingCycle { get; private set; }
    public SubscriptionStatus Status { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public DateTime? NextBillingDate { get; private set; }

    private Subscription(
        SubscriptionId id,
        string planName,
        Money price,
        BillingCycle billingCycle,
        DateTime startDate) : base(id)
    {
        PlanName = planName;
        Price = price;
        BillingCycle = billingCycle;
        Status = SubscriptionStatus.Active;
        StartDate = startDate;
        NextBillingDate = CalculateNextBillingDate(startDate, billingCycle);
    }

    internal static Subscription Create(
        string planName,
        Money price,
        BillingCycle billingCycle,
        DateTime startDate)
    {
        if (string.IsNullOrWhiteSpace(planName))
            throw new ArgumentException("Plan name cannot be empty.", nameof(planName));

        if (startDate == default)
            throw new ArgumentException("Start date must be a valid date.", nameof(startDate));

        return new(SubscriptionId.New(), planName, price, billingCycle, startDate);
    }

    internal void Cancel(DateTime cancellationDate)
    {
        if (Status == SubscriptionStatus.Cancelled)
            throw new InvalidOperationException("Subscription is already cancelled.");

        if (Status == SubscriptionStatus.Expired)
            throw new InvalidOperationException("Cannot cancel an expired subscription.");

        Status = SubscriptionStatus.Cancelled;
        EndDate = cancellationDate;
        NextBillingDate = null;
    }

    internal void Pause()
    {
        if (Status != SubscriptionStatus.Active)
            throw new InvalidOperationException("Only active subscriptions can be paused.");

        Status = SubscriptionStatus.Paused;
    }

    internal void Resume()
    {
        if (Status != SubscriptionStatus.Paused)
            throw new InvalidOperationException("Only paused subscriptions can be resumed.");

        Status = SubscriptionStatus.Active;
        NextBillingDate = CalculateNextBillingDate(DateTime.UtcNow, BillingCycle);
    }

    internal void Expire()
    {
        if (Status is SubscriptionStatus.Cancelled or SubscriptionStatus.Expired)
            throw new InvalidOperationException($"Cannot expire a subscription with status {Status}.");

        Status = SubscriptionStatus.Expired;
        EndDate = DateTime.UtcNow;
        NextBillingDate = null;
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
