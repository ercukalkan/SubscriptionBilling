using MediatR;

namespace SubscriptionBilling.Application.Invoices.Queries;

public sealed record GetInvoiceByIdQuery(Guid InvoiceId) : IRequest<InvoiceDto?>;
