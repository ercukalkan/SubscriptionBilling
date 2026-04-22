using MediatR;
using Microsoft.EntityFrameworkCore;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Domain.Aggregates.Customers;
using SubscriptionBilling.Domain.Aggregates.Invoices;
using SubscriptionBilling.Domain.Aggregates.Subscriptions;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext, IUnitOfWork
{
    private readonly IPublisher _publisher;

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Invoice> Invoices => Set<Invoice>();

    public AppDbContext(DbContextOptions<AppDbContext> options, IPublisher publisher)
        : base(options)
    {
        _publisher = publisher;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Collect aggregates with pending events before the first save.
        var aggregates = ChangeTracker.Entries<IAggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Count > 0)
            .Select(e => e.Entity)
            .ToList();

        // First save: persist aggregate state changes.
        var result = await base.SaveChangesAsync(cancellationToken);

        // Dispatch domain events; handlers may add new tracked entities (e.g. invoices).
        foreach (var aggregate in aggregates)
        {
            foreach (IDomainEvent domainEvent in aggregate.DomainEvents)
            {
                var notification = (INotification)Activator.CreateInstance(
                    typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType()),
                    domainEvent)!;

                await _publisher.Publish(notification, cancellationToken);
            }

            aggregate.ClearDomainEvents();
        }

        // Second save: persist anything the event handlers added/modified.
        await base.SaveChangesAsync(cancellationToken);

        return result;
    }
}
