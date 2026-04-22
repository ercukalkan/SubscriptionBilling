using MediatR;
using SubscriptionBilling.Application.Subscriptions.Commands;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.Enumerations;

namespace SubscriptionBilling.API.Endpoints;

public static class SubscriptionEndpoints
{
    public static IEndpointRouteBuilder MapSubscriptionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/subscriptions").WithTags("Subscriptions");

        group.MapPost("/", async (CreateSubscriptionRequest request, ISender sender, CancellationToken ct) =>
        {
            var command = new CreateSubscriptionCommand(
                request.CustomerId,
                request.PlanName,
                request.PriceAmount,
                request.PriceCurrency,
                request.BillingCycle,
                request.StartDate);

            var id = await sender.Send(command, ct);
            return Results.Created($"/api/subscriptions/{id}", new { id });
        })
        .WithName("CreateSubscription");

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            await sender.Send(new CancelSubscriptionCommand(id, DateTime.UtcNow), ct);
            return Results.NoContent();
        })
        .WithName("CancelSubscription");

        return app;
    }
}

public sealed record CreateSubscriptionRequest(
    Guid CustomerId,
    string PlanName,
    decimal PriceAmount,
    string PriceCurrency,
    BillingCycle BillingCycle,
    DateTime StartDate);
