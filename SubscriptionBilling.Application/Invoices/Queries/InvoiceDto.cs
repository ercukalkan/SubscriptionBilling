using SubscriptionBilling.Domain.Aggregates.Invoices.Enumerations;

namespace SubscriptionBilling.Application.Invoices.Queries;

public sealed record InvoiceDto(
    Guid Id,
    Guid CustomerId,
    Guid SubscriptionId,
    InvoiceStatus Status,
    DateTime IssuedDate,
    DateTime DueDate,
    DateTime? PaidDate,
    string Currency,
    decimal Subtotal,
    IReadOnlyList<InvoiceLineItemDto> LineItems);

public sealed record InvoiceLineItemDto(
    Guid Id,
    string Description,
    int Quantity,
    decimal UnitPrice,
    string Currency,
    decimal Total);
