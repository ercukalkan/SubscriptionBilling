using MediatR;

namespace SubscriptionBilling.Application.Customers.Queries;

public sealed record GetCustomerByIdQuery(Guid CustomerId) : IRequest<CustomerDto?>;
