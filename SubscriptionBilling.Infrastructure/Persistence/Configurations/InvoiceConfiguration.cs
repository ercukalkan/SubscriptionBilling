using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Invoices;
using SubscriptionBilling.Domain.Aggregates.Invoices.Entities;
using SubscriptionBilling.Domain.Aggregates.Invoices.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;

namespace SubscriptionBilling.Infrastructure.Persistence.Configurations;

internal sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("Invoices");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.Id)
            .HasConversion(id => id.Value, value => InvoiceId.Create(value))
            .HasColumnName("Id");

        builder.Property(i => i.CustomerId)
            .HasConversion(id => id.Value, value => CustomerId.Create(value))
            .HasColumnName("CustomerId")
            .IsRequired();

        builder.Property(i => i.SubscriptionId)
            .HasConversion(id => id.Value, value => SubscriptionId.Create(value))
            .HasColumnName("SubscriptionId")
            .IsRequired();

        builder.Property(i => i.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(i => i.IssuedDate).IsRequired();
        builder.Property(i => i.DueDate).IsRequired();
        builder.Property(i => i.PaidDate);

        builder.Property(i => i.Currency).HasMaxLength(3).IsRequired();

        builder.HasIndex(i => i.SubscriptionId);
        builder.HasIndex(i => new { i.SubscriptionId, i.Status });

        // Line items as owned collection
        builder.OwnsMany(i => i.LineItems, lineItem =>
        {
            lineItem.ToTable("InvoiceLineItems");
            lineItem.WithOwner().HasForeignKey("InvoiceId");

            lineItem.HasKey(l => l.Id);

            lineItem.Property(l => l.Id)
                .HasConversion(id => id.Value, value => InvoiceLineItemId.Create(value))
                .HasColumnName("Id");

            lineItem.Property(l => l.Description).HasMaxLength(500).IsRequired();
            lineItem.Property(l => l.Quantity).IsRequired();

            lineItem.OwnsOne(l => l.UnitPrice, price =>
            {
                price.Property(p => p.Amount).HasColumnName("UnitPriceAmount").HasPrecision(18, 4).IsRequired();
                price.Property(p => p.Currency).HasColumnName("UnitPriceCurrency").HasMaxLength(3).IsRequired();
            });
        });
    }
}
