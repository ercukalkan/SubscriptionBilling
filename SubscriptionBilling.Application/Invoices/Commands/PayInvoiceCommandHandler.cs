using MediatR;
using SubscriptionBilling.Domain.Aggregates.Invoices.ValueObjects;
using SubscriptionBilling.Domain.Repositories;

namespace SubscriptionBilling.Application.Invoices.Commands;

public sealed class PayInvoiceCommandHandler : IRequestHandler<PayInvoiceCommand>
{
    private readonly IInvoiceRepository _invoiceRepository;

    public PayInvoiceCommandHandler(IInvoiceRepository invoiceRepository)
    {
        _invoiceRepository = invoiceRepository;
    }

    public async Task Handle(PayInvoiceCommand request, CancellationToken cancellationToken)
    {
        var invoiceId = InvoiceId.Create(request.InvoiceId);

        var invoice = await _invoiceRepository.GetByIdAsync(invoiceId, cancellationToken)
            ?? throw new InvalidOperationException($"Invoice '{invoiceId}' not found.");

        // Business rule: paying an invoice marks it as Paid.
        // Invariant enforced by Invoice.MarkAsPaid: only Issued or Overdue invoices can be paid.
        invoice.MarkAsPaid(request.PaidDate);

        await _invoiceRepository.UpdateAsync(invoice, cancellationToken);
    }
}
