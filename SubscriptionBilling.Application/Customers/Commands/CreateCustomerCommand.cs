using MediatR;

namespace SubscriptionBilling.Application.Customers.Commands;

public sealed record CreateCustomerCommand(
    string FirstName,
    string LastName,
    string Email,
    string Street,
    string City,
    string State,
    string Country,
    string PostalCode) : IRequest<Guid>;
