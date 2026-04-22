using SubscriptionBilling.Domain.Aggregates.Customers;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;

namespace SubscriptionBilling.Domain.Tests.Aggregates;

public sealed class CustomerTests
{
    // ── Factories ────────────────────────────────────────────────────────────

    private static Customer CreateValidCustomer() =>
        Customer.Create("Jane", "Doe", "jane@example.com",
            "123 Main St", "Springfield", "IL", "US", "62701");

    // ── Create ───────────────────────────────────────────────────────────────

    [Fact]
    public void Create_WithValidData_SetsPropertiesCorrectly()
    {
        var customer = CreateValidCustomer();

        Assert.Equal("Jane", customer.Name.FirstName);
        Assert.Equal("Doe", customer.Name.LastName);
        Assert.Equal("jane@example.com", customer.Email.Value);
        Assert.True(customer.IsActive);
        Assert.Empty(customer.SubscriptionIds);
    }

    [Theory]
    [InlineData("", "Doe", "jane@example.com")]
    [InlineData("Jane", "", "jane@example.com")]
    [InlineData("Jane", "Doe", "not-an-email")]
    [InlineData("Jane", "Doe", "")]
    public void Create_WithInvalidData_Throws(string firstName, string lastName, string email)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            Customer.Create(firstName, lastName, email,
                "123 Main St", "Springfield", "IL", "US", "62701"));
    }

    // ── AddSubscriptionReference ──────────────────────────────────────────────

    [Fact]
    public void AddSubscriptionReference_WhenActive_AddsReference()
    {
        var customer = CreateValidCustomer();
        var subId = SubscriptionId.New();

        customer.AddSubscriptionReference(subId);

        Assert.Single(customer.SubscriptionIds);
        Assert.Contains(subId, customer.SubscriptionIds);
    }

    [Fact]
    public void AddSubscriptionReference_Duplicate_Throws()
    {
        var customer = CreateValidCustomer();
        var subId = SubscriptionId.New();
        customer.AddSubscriptionReference(subId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            customer.AddSubscriptionReference(subId));

        Assert.Contains("already linked", ex.Message);
    }

    [Fact]
    public void AddSubscriptionReference_WhenDeactivated_Throws()
    {
        var customer = CreateValidCustomer();
        customer.Deactivate();

        Assert.Throws<InvalidOperationException>(() =>
            customer.AddSubscriptionReference(SubscriptionId.New()));
    }

    // ── RemoveSubscriptionReference ───────────────────────────────────────────

    [Fact]
    public void RemoveSubscriptionReference_ExistingId_RemovesIt()
    {
        var customer = CreateValidCustomer();
        var subId = SubscriptionId.New();
        customer.AddSubscriptionReference(subId);

        customer.RemoveSubscriptionReference(subId);

        Assert.Empty(customer.SubscriptionIds);
    }

    [Fact]
    public void RemoveSubscriptionReference_NonExistentId_Throws()
    {
        var customer = CreateValidCustomer();

        Assert.Throws<InvalidOperationException>(() =>
            customer.RemoveSubscriptionReference(SubscriptionId.New()));
    }

    // ── UpdateEmail ───────────────────────────────────────────────────────────

    [Fact]
    public void UpdateEmail_WhenActive_UpdatesEmail()
    {
        var customer = CreateValidCustomer();

        customer.UpdateEmail("new@example.com");

        Assert.Equal("new@example.com", customer.Email.Value);
    }

    [Fact]
    public void UpdateEmail_WhenDeactivated_Throws()
    {
        var customer = CreateValidCustomer();
        customer.Deactivate();

        Assert.Throws<InvalidOperationException>(() =>
            customer.UpdateEmail("new@example.com"));
    }

    // ── Deactivate ────────────────────────────────────────────────────────────

    [Fact]
    public void Deactivate_WhenActive_SetsIsActiveFalse()
    {
        var customer = CreateValidCustomer();

        customer.Deactivate();

        Assert.False(customer.IsActive);
    }

    [Fact]
    public void Deactivate_WhenAlreadyDeactivated_Throws()
    {
        var customer = CreateValidCustomer();
        customer.Deactivate();

        var ex = Assert.Throws<InvalidOperationException>(() => customer.Deactivate());
        Assert.Contains("already deactivated", ex.Message);
    }
}
