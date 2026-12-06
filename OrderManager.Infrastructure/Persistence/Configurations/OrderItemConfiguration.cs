using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OrderManager.Domain.Orders;
using OrderManager.Domain.Products;

namespace OrderManager.Infrastructure.Persistence.Configurations
{
    public sealed class OrderItemConfiguration
    : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            // Table and Schema
            builder.ToTable("OrderItems", "dbo");

            // Primary Key
            builder.HasKey(x => x.Id)
                .IsClustered();

            // Strong Type Id
            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => new OrderItemId(value))
                .ValueGeneratedNever();

            // Strong Type Id
            builder.Property(x => x.ProductId)
                .HasConversion(
                    id => id.Value,
                    value => new ProductId(value))
                .IsRequired();

            // Basic Properties
            builder.Property(x => x.Quantity)
                .IsRequired();

            builder.Property(x => x.UnitPrice)
                .HasPrecision(18, 2)
                .IsRequired();
        }
    }
}
