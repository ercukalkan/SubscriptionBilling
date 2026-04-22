using MediatR;

namespace SubscriptionBilling.Application.Invoices.Commands;

public sealed record PayInvoiceCommand(Guid InvoiceId, DateTime PaidDate) : IRequest;
