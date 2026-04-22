using MediatR;
using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Repositories;

namespace SubscriptionBilling.Application.Customers.Queries;

public sealed class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly ICustomerRepository _customerRepository;

    public GetCustomerByIdQueryHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(
            CustomerId.Create(request.CustomerId),
            cancellationToken);

        if (customer is null)
            return null;

        return new CustomerDto(
            customer.Id.Value,
            customer.Name.FirstName,
            customer.Name.LastName,
            customer.Email.Value,
            customer.Address.Street,
            customer.Address.City,
            customer.Address.State,
            customer.Address.Country,
            customer.Address.PostalCode,
            customer.IsActive,
            customer.CreatedAt,
            customer.SubscriptionIds.Select(s => s.Value).ToList());
    }
}
