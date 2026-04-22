using MediatR;
using SubscriptionBilling.Application.Invoices.Commands;
using SubscriptionBilling.Application.Invoices.Queries;

namespace SubscriptionBilling.API.Endpoints;

public static class InvoiceEndpoints
{
    public static IEndpointRouteBuilder MapInvoiceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/invoices").WithTags("Invoices");

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetInvoiceByIdQuery(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        })
        .WithName("GetInvoice");

        group.MapPost("/{id:guid}/pay", async (Guid id, PayInvoiceRequest request, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new PayInvoiceCommand(id, request.PaidDate), ct);
            return Results.NoContent();
        })
        .WithName("PayInvoice");

        return app;
    }
}

public sealed record PayInvoiceRequest(DateTime PaidDate);
