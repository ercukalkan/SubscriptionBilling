using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.Enumerations;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;
using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Infrastructure.Persistence.Configurations;

internal sealed class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToTable("Subscriptions");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasConversion(id => id.Value, value => SubscriptionId.Create(value))
            .HasColumnName("Id");

        builder.Property(s => s.CustomerId)
            .HasConversion(id => id.Value, value => CustomerId.Create(value))
            .HasColumnName("CustomerId")
            .IsRequired();

        builder.Property(s => s.PlanName).HasMaxLength(200).IsRequired();

        // Money owned value object
        builder.OwnsOne(s => s.Price, price =>
        {
            price.Property(p => p.Amount).HasColumnName("PriceAmount").HasPrecision(18, 4).IsRequired();
            price.Property(p => p.Currency).HasColumnName("PriceCurrency").HasMaxLength(3).IsRequired();
        });

        builder.Property(s => s.BillingCycle)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(s => s.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(s => s.StartDate).IsRequired();
        builder.Property(s => s.EndDate);
        builder.Property(s => s.NextBillingDate);

        // Index used by ProcessDueBillingCyclesJob
        builder.HasIndex(s => new { s.Status, s.NextBillingDate });
    }
}
