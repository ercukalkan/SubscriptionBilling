using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.Enumerations;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.Events;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Tests.Aggregates;

public sealed class SubscriptionTests
{
    // ── Factories ────────────────────────────────────────────────────────────

    private static readonly CustomerId ValidCustomerId = CustomerId.New();
    private static readonly DateTime ValidStart = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private static Subscription CreateActive(BillingCycle cycle = BillingCycle.Monthly) =>
        Subscription.Create(ValidCustomerId, "Pro Plan", Money.Create(29.99m, "USD"), cycle, ValidStart);

    // ── Create ───────────────────────────────────────────────────────────────

    [Fact]
    public void Create_WithValidData_IsActive()
    {
        var sub = CreateActive();

        Assert.Equal(SubscriptionStatus.Active, sub.Status);
        Assert.Equal("Pro Plan", sub.PlanName);
        Assert.Equal(ValidCustomerId, sub.CustomerId);
    }

    [Fact]
    public void Create_RaisesSubscriptionActivatedEvent()
    {
        var sub = CreateActive();

        var evt = Assert.Single(sub.DomainEvents.OfType<SubscriptionActivatedEvent>());
        Assert.Equal(sub.Id, evt.SubscriptionId);
        Assert.Equal(ValidCustomerId, evt.CustomerId);
    }

    [Theory]
    [InlineData(BillingCycle.Monthly, 1)]
    [InlineData(BillingCycle.Quarterly, 3)]
    public void Create_SetsCorrectNextBillingDate(BillingCycle cycle, int monthsAhead)
    {
        var sub = CreateActive(cycle);

        Assert.Equal(ValidStart.AddMonths(monthsAhead), sub.NextBillingDate);
    }

    [Fact]
    public void Create_Annual_SetsNextBillingDateOneYearAhead()
    {
        var sub = CreateActive(BillingCycle.Annual);

        Assert.Equal(ValidStart.AddYears(1), sub.NextBillingDate);
    }

    [Fact]
    public void Create_WithEmptyPlanName_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            Subscription.Create(ValidCustomerId, "  ", Money.Create(10m, "USD"), BillingCycle.Monthly, ValidStart));
    }

    [Fact]
    public void Create_WithDefaultStartDate_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            Subscription.Create(ValidCustomerId, "Plan", Money.Create(10m, "USD"), BillingCycle.Monthly, default));
    }

    // ── Cancel ───────────────────────────────────────────────────────────────

    [Fact]
    public void Cancel_WhenActive_SetsCancelledStatus()
    {
        var sub = CreateActive();
        var cancelDate = ValidStart.AddDays(15);

        sub.Cancel(cancelDate);

        Assert.Equal(SubscriptionStatus.Cancelled, sub.Status);
        Assert.Equal(cancelDate, sub.EndDate);
        Assert.Null(sub.NextBillingDate);
    }

    [Fact]
    public void Cancel_RaisesSubscriptionCancelledEvent()
    {
        var sub = CreateActive();
        sub.ClearDomainEvents();
        var cancelDate = ValidStart.AddDays(15);

        sub.Cancel(cancelDate);

        var evt = Assert.Single(sub.DomainEvents.OfType<SubscriptionCancelledEvent>());
        Assert.Equal(sub.Id, evt.SubscriptionId);
        Assert.Equal(cancelDate, evt.CancelledAt);
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_Throws()
    {
        var sub = CreateActive();
        sub.Cancel(ValidStart.AddDays(1));

        var ex = Assert.Throws<InvalidOperationException>(() =>
            sub.Cancel(ValidStart.AddDays(2)));
        Assert.Contains("already cancelled", ex.Message);
    }

    [Fact]
    public void Cancel_WhenExpired_Throws()
    {
        var sub = CreateActive();
        sub.Expire();

        Assert.Throws<InvalidOperationException>(() => sub.Cancel(DateTime.UtcNow));
    }

    // ── Pause / Resume ────────────────────────────────────────────────────────

    [Fact]
    public void Pause_WhenActive_SetsPausedStatus()
    {
        var sub = CreateActive();

        sub.Pause();

        Assert.Equal(SubscriptionStatus.Paused, sub.Status);
    }

    [Fact]
    public void Pause_WhenNotActive_Throws()
    {
        var sub = CreateActive();
        sub.Pause();

        Assert.Throws<InvalidOperationException>(() => sub.Pause());
    }

    [Fact]
    public void Resume_WhenPaused_SetsActiveStatus()
    {
        var sub = CreateActive();
        sub.Pause();

        sub.Resume();

        Assert.Equal(SubscriptionStatus.Active, sub.Status);
        Assert.NotNull(sub.NextBillingDate);
    }

    [Fact]
    public void Resume_WhenNotPaused_Throws()
    {
        var sub = CreateActive();

        Assert.Throws<InvalidOperationException>(() => sub.Resume());
    }

    // ── RenewBillingCycle ────────────────────────────────────────────────────

    [Fact]
    public void RenewBillingCycle_WhenActive_AdvancesNextBillingDate()
    {
        var sub = CreateActive(BillingCycle.Monthly);
        var expectedNext = ValidStart.AddMonths(2);

        sub.RenewBillingCycle();

        Assert.Equal(expectedNext, sub.NextBillingDate);
    }

    [Fact]
    public void RenewBillingCycle_RaisesBillingCycleCompletedEvent()
    {
        var sub = CreateActive(BillingCycle.Monthly);
        sub.ClearDomainEvents();

        sub.RenewBillingCycle();

        var evt = Assert.Single(sub.DomainEvents.OfType<BillingCycleCompletedEvent>());
        Assert.Equal(ValidStart.AddMonths(1), evt.PeriodStart);
        Assert.Equal(ValidStart.AddMonths(2), evt.PeriodEnd);
    }

    [Fact]
    public void RenewBillingCycle_WhenCancelled_Throws()
    {
        var sub = CreateActive();
        sub.Cancel(ValidStart.AddDays(5));

        Assert.Throws<InvalidOperationException>(() => sub.RenewBillingCycle());
    }

    // ── IsActive ─────────────────────────────────────────────────────────────

    [Fact]
    public void IsActive_ReturnsTrueForActiveStatus()
    {
        var sub = CreateActive();
        Assert.True(sub.IsActive());
    }

    [Fact]
    public void IsActive_ReturnsFalseAfterCancellation()
    {
        var sub = CreateActive();
        sub.Cancel(DateTime.UtcNow);
        Assert.False(sub.IsActive());
    }
}
