using MediatR;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;
using SubscriptionBilling.Domain.Repositories;

namespace SubscriptionBilling.Application.Subscriptions.Commands;

public sealed class CancelSubscriptionCommandHandler : IRequestHandler<CancelSubscriptionCommand>
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelSubscriptionCommandHandler(
        ISubscriptionRepository subscriptionRepository,
        IUnitOfWork unitOfWork)
    {
        _subscriptionRepository = subscriptionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CancelSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscriptionId = SubscriptionId.Create(request.SubscriptionId);

        var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId, cancellationToken)
            ?? throw new InvalidOperationException($"Subscription '{subscriptionId}' not found.");

        subscription.Cancel(request.CancelledAt);

        await _subscriptionRepository.UpdateAsync(subscription, cancellationToken);
        // SaveChangesAsync dispatches SubscriptionCancelledEvent via AppDbContext,
        // which triggers SubscriptionCancelledEventHandler to void any draft invoices.
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
