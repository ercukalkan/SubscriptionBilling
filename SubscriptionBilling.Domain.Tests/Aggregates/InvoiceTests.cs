using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Invoices;
using SubscriptionBilling.Domain.Aggregates.Invoices.Enumerations;
using SubscriptionBilling.Domain.Aggregates.Invoices.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.Tests.Aggregates;

public sealed class InvoiceTests
{
    // ── Factories ────────────────────────────────────────────────────────────

    private static readonly CustomerId ValidCustomerId = CustomerId.New();
    private static readonly SubscriptionId ValidSubscriptionId = SubscriptionId.New();
    private static readonly DateTime IssuedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime DueDate = IssuedDate.AddDays(30);

    private static Invoice CreateDraftInvoice() =>
        Invoice.Create(ValidCustomerId, ValidSubscriptionId, "USD", IssuedDate, DueDate);

    private static Invoice CreateIssuedInvoice()
    {
        var invoice = CreateDraftInvoice();
        invoice.AddLineItem("Pro Plan - Jan 2026", 1, Money.Create(29.99m, "USD"));
        invoice.Issue();
        return invoice;
    }

    // ── Create ───────────────────────────────────────────────────────────────

    [Fact]
    public void Create_WithValidData_IsInDraftStatus()
    {
        var invoice = CreateDraftInvoice();

        Assert.Equal(InvoiceStatus.Draft, invoice.Status);
        Assert.Empty(invoice.LineItems);
        Assert.Equal("USD", invoice.Currency);
    }

    [Fact]
    public void Create_DueDateBeforeIssuedDate_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            Invoice.Create(ValidCustomerId, ValidSubscriptionId, "USD",
                issuedDate: DueDate, dueDate: IssuedDate));
    }

    [Fact]
    public void Create_InvalidCurrencyCode_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            Invoice.Create(ValidCustomerId, ValidSubscriptionId, "US",
                IssuedDate, DueDate));
    }

    // ── AddLineItem ───────────────────────────────────────────────────────────

    [Fact]
    public void AddLineItem_ToDraftInvoice_AddsItem()
    {
        var invoice = CreateDraftInvoice();

        invoice.AddLineItem("Pro Plan", 1, Money.Create(29.99m, "USD"));

        Assert.Single(invoice.LineItems);
        Assert.Equal(29.99m, invoice.Subtotal.Amount);
    }

    [Fact]
    public void AddLineItem_CurrencyMismatch_Throws()
    {
        var invoice = CreateDraftInvoice(); // USD invoice

        var ex = Assert.Throws<InvalidOperationException>(() =>
            invoice.AddLineItem("Item", 1, Money.Create(10m, "EUR")));

        Assert.Contains("currency", ex.Message.ToLower());
    }

    [Fact]
    public void AddLineItem_ToIssuedInvoice_Throws()
    {
        var invoice = CreateIssuedInvoice();

        Assert.Throws<InvalidOperationException>(() =>
            invoice.AddLineItem("Extra", 1, Money.Create(5m, "USD")));
    }

    // ── RemoveLineItem ────────────────────────────────────────────────────────

    [Fact]
    public void RemoveLineItem_ExistingItem_RemovesIt()
    {
        var invoice = CreateDraftInvoice();
        var item = invoice.AddLineItem("Pro Plan", 1, Money.Create(29.99m, "USD"));

        invoice.RemoveLineItem(item.Id);

        Assert.Empty(invoice.LineItems);
    }

    [Fact]
    public void RemoveLineItem_NonExistentId_Throws()
    {
        var invoice = CreateDraftInvoice();

        Assert.Throws<InvalidOperationException>(() =>
            invoice.RemoveLineItem(InvoiceLineItemId.New()));
    }

    // ── Issue ─────────────────────────────────────────────────────────────────

    [Fact]
    public void Issue_WithLineItems_SetsIssuedStatus()
    {
        var invoice = CreateDraftInvoice();
        invoice.AddLineItem("Pro Plan", 1, Money.Create(29.99m, "USD"));

        invoice.Issue();

        Assert.Equal(InvoiceStatus.Issued, invoice.Status);
    }

    [Fact]
    public void Issue_WithNoLineItems_Throws()
    {
        var invoice = CreateDraftInvoice();

        var ex = Assert.Throws<InvalidOperationException>(() => invoice.Issue());
        Assert.Contains("no line items", ex.Message);
    }

    [Fact]
    public void Issue_WhenAlreadyIssued_Throws()
    {
        var invoice = CreateIssuedInvoice();

        Assert.Throws<InvalidOperationException>(() => invoice.Issue());
    }

    // ── MarkAsPaid ────────────────────────────────────────────────────────────

    [Fact]
    public void MarkAsPaid_WhenIssued_SetsPaidStatus()
    {
        var invoice = CreateIssuedInvoice();
        var paidDate = DueDate.AddDays(-1);

        invoice.MarkAsPaid(paidDate);

        Assert.Equal(InvoiceStatus.Paid, invoice.Status);
        Assert.Equal(paidDate, invoice.PaidDate);
    }

    [Fact]
    public void MarkAsPaid_WhenOverdue_SetsPaidStatus()
    {
        var invoice = CreateIssuedInvoice();
        invoice.MarkAsOverdue();

        invoice.MarkAsPaid(DateTime.UtcNow);

        Assert.Equal(InvoiceStatus.Paid, invoice.Status);
    }

    [Fact]
    public void MarkAsPaid_WhenDraft_Throws()
    {
        var invoice = CreateDraftInvoice();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            invoice.MarkAsPaid(DateTime.UtcNow));
        Assert.Contains("Draft", ex.Message);
    }

    [Fact]
    public void MarkAsPaid_WhenAlreadyPaid_Throws()
    {
        var invoice = CreateIssuedInvoice();
        invoice.MarkAsPaid(DueDate);

        // Business rule: invoice cannot be paid twice
        var ex = Assert.Throws<InvalidOperationException>(() =>
            invoice.MarkAsPaid(DueDate));
        Assert.Contains("Paid", ex.Message);
    }

    // ── MarkAsOverdue ─────────────────────────────────────────────────────────

    [Fact]
    public void MarkAsOverdue_WhenIssued_SetsOverdueStatus()
    {
        var invoice = CreateIssuedInvoice();

        invoice.MarkAsOverdue();

        Assert.Equal(InvoiceStatus.Overdue, invoice.Status);
    }

    [Fact]
    public void MarkAsOverdue_WhenDraft_Throws()
    {
        var invoice = CreateDraftInvoice();

        Assert.Throws<InvalidOperationException>(() => invoice.MarkAsOverdue());
    }

    // ── Void ──────────────────────────────────────────────────────────────────

    [Fact]
    public void Void_WhenDraft_SetsVoidStatus()
    {
        var invoice = CreateDraftInvoice();

        invoice.Void();

        Assert.Equal(InvoiceStatus.Void, invoice.Status);
    }

    [Fact]
    public void Void_WhenIssued_SetsVoidStatus()
    {
        var invoice = CreateIssuedInvoice();

        invoice.Void();

        Assert.Equal(InvoiceStatus.Void, invoice.Status);
    }

    [Fact]
    public void Void_WhenPaid_Throws()
    {
        var invoice = CreateIssuedInvoice();
        invoice.MarkAsPaid(DateTime.UtcNow);

        var ex = Assert.Throws<InvalidOperationException>(() => invoice.Void());
        Assert.Contains("Paid", ex.Message);
    }

    [Fact]
    public void Void_WhenAlreadyVoid_Throws()
    {
        var invoice = CreateDraftInvoice();
        invoice.Void();

        Assert.Throws<InvalidOperationException>(() => invoice.Void());
    }

    // ── Subtotal ──────────────────────────────────────────────────────────────

    [Fact]
    public void Subtotal_MultipleLineItems_SumsCorrectly()
    {
        var invoice = CreateDraftInvoice();
        invoice.AddLineItem("Plan", 1, Money.Create(29.99m, "USD"));
        invoice.AddLineItem("Add-on", 2, Money.Create(5.00m, "USD"));

        Assert.Equal(39.99m, invoice.Subtotal.Amount);
    }
}
