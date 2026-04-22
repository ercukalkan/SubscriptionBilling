using MediatR;
using SubscriptionBilling.Application.Customers.Commands;
using SubscriptionBilling.Application.Customers.Queries;

namespace SubscriptionBilling.API.Endpoints;

public static class CustomerEndpoints
{
    public static IEndpointRouteBuilder MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/customers").WithTags("Customers");

        group.MapPost("/", async (CreateCustomerRequest request, ISender sender, CancellationToken ct) =>
        {
            var command = new CreateCustomerCommand(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Street,
                request.City,
                request.State,
                request.Country,
                request.PostalCode);

            var id = await sender.Send(command, ct);
            return Results.Created($"/api/customers/{id}", new { id });
        })
        .WithName("CreateCustomer");

        group.MapGet("/{id:guid}", async (Guid id, ISender sender, CancellationToken ct) =>
        {
            var dto = await sender.Send(new GetCustomerByIdQuery(id), ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        })
        .WithName("GetCustomer");

        return app;
    }
}

public sealed record CreateCustomerRequest(
    string FirstName,
    string LastName,
    string Email,
    string Street,
    string City,
    string State,
    string Country,
    string PostalCode);
