using MediatR;
using SubscriptionBilling.Domain.Aggregates.Invoices.ValueObjects;
using SubscriptionBilling.Domain.Repositories;

namespace SubscriptionBilling.Application.Invoices.Queries;

public sealed class GetInvoiceByIdQueryHandler : IRequestHandler<GetInvoiceByIdQuery, InvoiceDto?>
{
    private readonly IInvoiceRepository _invoiceRepository;

    public GetInvoiceByIdQueryHandler(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task<InvoiceDto?> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(
            InvoiceId.Create(request.InvoiceId),
            cancellationToken);

        if (invoice is null)
            return null;

        return new InvoiceDto(
            invoice.Id.Value,
            invoice.CustomerId.Value,
            invoice.SubscriptionId.Value,
            invoice.Status,
            invoice.IssuedDate,
            invoice.DueDate,
            invoice.PaidDate,
            invoice.Currency,
            invoice.Subtotal.Amount,
            invoice.LineItems.Select(l => new InvoiceLineItemDto(
                l.Id.Value,
                l.Description,
                l.Quantity,
                l.UnitPrice.Amount,
                l.UnitPrice.Currency,
                l.Total.Amount)).ToList());
    }
}
