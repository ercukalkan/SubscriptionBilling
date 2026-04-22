using MediatR;
using SubscriptionBilling.Domain.Aggregates.Customers;
using SubscriptionBilling.Domain.Repositories;

namespace SubscriptionBilling.Application.Customers.Commands;

public sealed class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly ICustomerRepository _customerRepository;

    public CreateCustomerCommandHandler(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = Customer.Create(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Street,
            request.City,
            request.State,
            request.Country,
            request.PostalCode);

        await _customerRepository.AddAsync(customer, cancellationToken);

        return customer.Id.Value;
    }
}
