namespace SubscriptionBilling.Domain.Aggregates.Invoices.Enumerations;

public enum InvoiceStatus
{
    Draft = 1,
    Issued = 2,
    Paid = 3,
    Overdue = 4,
    Void = 5
}
