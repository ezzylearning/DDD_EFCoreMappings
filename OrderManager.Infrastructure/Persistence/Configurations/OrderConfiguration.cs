using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OrderManager.Domain.Customers;
using OrderManager.Domain.Orders;

namespace OrderManager.Infrastructure.Persistence.Configurations
{
    public sealed class OrderConfiguration 
        : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            // Table and Schema
            builder.ToTable("Orders", "dbo");

            // Primary Key
            builder.HasKey(x => x.Id)
                .IsClustered(); ;

            // Strong Type Id
            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value, 
                    value => new OrderId(value))
                .ValueGeneratedNever();

            // Strong Type Id
            builder.Property(x => x.CustomerId)
                .IsRequired()
                .HasConversion(
                    id => id.Value,
                    value => new CustomerId(value));

            // Basic Properties
            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30); 

            // Complex Property
            builder.ComplexProperty(x => x.ShippingAddress,
                address =>
                {
                    address.Property(x => x.Street)
                        .HasMaxLength(200)
                        .HasColumnName("Street")
                        .IsRequired();

                    address.Property(x => x.City)
                        .HasMaxLength(100)
                        .HasColumnName("City")
                        .IsRequired();

                    address.Property(x => x.PostalCode)
                        .HasMaxLength(20)
                        .HasColumnName("PostalCode")
                        .IsRequired();

                    address.Property(x => x.Country)
                        .HasMaxLength(100)
                        .HasColumnName("Country")
                        .IsRequired();
                });

            // Relationships
            builder.HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey("OrderId")
                .OnDelete(DeleteBehavior.Cascade);

            // Backing Field Mapping
            builder.Navigation(x => x.Items)
                .HasField("_items")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
