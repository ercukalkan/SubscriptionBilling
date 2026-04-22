using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SubscriptionBilling.Domain.Aggregates.Customers;
using SubscriptionBilling.Domain.Aggregates.Customers.ValueObjects;
using SubscriptionBilling.Domain.Aggregates.Subscriptions.ValueObjects;

namespace SubscriptionBilling.Infrastructure.Persistence.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasConversion(id => id.Value, value => CustomerId.Create(value))
            .HasColumnName("Id");

        // FullName owned value object — flattened into two columns
        builder.OwnsOne(c => c.Name, name =>
        {
            name.Property(n => n.FirstName).HasColumnName("FirstName").HasMaxLength(100).IsRequired();
            name.Property(n => n.LastName).HasColumnName("LastName").HasMaxLength(100).IsRequired();
        });

        // Email owned value object
        builder.OwnsOne(c => c.Email, email =>
        {
            email.Property(e => e.Value).HasColumnName("Email").HasMaxLength(254).IsRequired();
            email.HasIndex(e => e.Value).IsUnique();
        });

        // Address owned value object
        builder.OwnsOne(c => c.Address, address =>
        {
            address.Property(a => a.Street).HasColumnName("Street").HasMaxLength(200).IsRequired();
            address.Property(a => a.City).HasColumnName("City").HasMaxLength(100).IsRequired();
            address.Property(a => a.State).HasColumnName("State").HasMaxLength(100);
            address.Property(a => a.Country).HasColumnName("Country").HasMaxLength(100).IsRequired();
            address.Property(a => a.PostalCode).HasColumnName("PostalCode").HasMaxLength(20).IsRequired();
        });

        builder.Property(c => c.IsActive).IsRequired();
        builder.Property(c => c.CreatedAt).IsRequired();

        // SubscriptionIds stored as a separate join table (list of Guids)
        builder.OwnsMany(c => c.SubscriptionIds, sid =>
        {
            sid.ToTable("CustomerSubscriptionIds");
            sid.WithOwner().HasForeignKey("CustomerId");
            sid.Property<int>("Id").ValueGeneratedOnAdd();
            sid.HasKey("Id");
            sid.Property(s => s.Value).HasColumnName("SubscriptionId").IsRequired();
        });
    }
}
