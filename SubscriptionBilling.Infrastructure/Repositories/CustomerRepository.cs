using Microsoft.EntityFrameworkCore;
using SubscriptionBilling.Domain.Aggregates.Customers;
using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Repositories;
using SubscriptionBilling.Infrastructure.Persistence;

namespace SubscriptionBilling.Infrastructure.Repositories;

internal sealed class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _db;

    public CustomerRepository(AppDbContext db) => _db = db;

    public async Task<Customer?> GetByIdAsync(CustomerId id, CancellationToken cancellationToken = default) =>
        await _db.Customers
            .Include("_subscriptionIds")
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default) =>
        await _db.Customers.AddAsync(customer, cancellationToken);

    public Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        _db.Customers.Update(customer);
        return Task.CompletedTask;
    }
}
