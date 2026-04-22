using MediatR;
using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions;
using SubscriptionBilling.Domain.Common;
using SubscriptionBilling.Domain.Repositories;

namespace SubscriptionBilling.Application.Subscriptions.Commands;

public sealed class CreateSubscriptionCommandHandler : IRequestHandler<CreateSubscriptionCommand, Guid>
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly ICustomerRepository _customerRepository;

    public CreateSubscriptionCommandHandler(
        ISubscriptionRepository subscriptionRepository,
        ICustomerRepository customerRepository)
    {
        _subscriptionRepository = subscriptionRepository;
        _customerRepository = customerRepository;
    }

    public async Task<Guid> Handle(CreateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var customerId = CustomerId.Create(request.CustomerId);

        var customer = await _customerRepository.GetByIdAsync(customerId, cancellationToken)
            ?? throw new InvalidOperationException($"Customer '{customerId}' not found.");

        var price = Money.Create(request.PriceAmount, request.PriceCurrency);

        var subscription = Subscription.Create(
            customerId,
            request.PlanName,
            price,
            request.BillingCycle,
            request.StartDate);

        customer.AddSubscriptionReference(subscription.Id);

        await _subscriptionRepository.AddAsync(subscription, cancellationToken);
        await _customerRepository.UpdateAsync(customer, cancellationToken);

        return subscription.Id.Value;
    }
}
