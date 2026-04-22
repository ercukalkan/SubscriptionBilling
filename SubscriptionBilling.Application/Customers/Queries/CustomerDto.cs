namespace SubscriptionBilling.Application.Customers.Queries;

public sealed record CustomerDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string Street,
    string City,
    string State,
    string Country,
    string PostalCode,
    bool IsActive,
    DateTime CreatedAt,
    IReadOnlyList<Guid> SubscriptionIds);
