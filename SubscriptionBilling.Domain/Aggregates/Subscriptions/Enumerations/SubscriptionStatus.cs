namespace SubscriptionBilling.Domain.Aggregates.Subscriptions.Enumerations;

public enum SubscriptionStatus
{
    Active = 1,
    Paused = 2,
    Cancelled = 3,
    Expired = 4,
    PendingCancellation = 5
}
