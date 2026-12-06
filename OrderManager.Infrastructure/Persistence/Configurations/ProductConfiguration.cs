using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OrderManager.Domain.Products;

namespace OrderManager.Infrastructure.Persistence.Configurations
{
    public sealed class ProductConfiguration
    : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // Table and Schema
            builder.ToTable("Products", "dbo");

            // Primary Key
            builder.HasKey(x => x.Id)
                .IsClustered();

            // Strong Type Id
            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => new ProductId(value))
                .ValueGeneratedNever();

            // Basic Properties
            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.QuantityPerUnit)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(x => x.UnitPrice)
               .HasPrecision(18, 2)
               .IsRequired(false);

            builder.Property(x => x.UnitsInStock)
                .IsRequired(false);
        }
    }
}
