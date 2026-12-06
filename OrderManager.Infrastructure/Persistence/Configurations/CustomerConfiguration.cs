using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using OrderManager.Domain.Customers;

namespace OrderManager.Infrastructure.Persistence.Configurations
{
    public sealed class CustomerConfiguration
    : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            // Table and Schema
            builder.ToTable("Customers", "dbo");

            // Primary Key
            builder.HasKey(x => x.Id)
                .IsClustered(); ;

            // Strong Type Id
            builder.Property(x => x.Id)
                .HasConversion(
                    id => id.Value,
                    value => new CustomerId(value))
                .ValueGeneratedNever();

            // Basic Properties
            builder.Property(x => x.FirstName)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(x => x.LastName)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(x => x.Email)
                .HasMaxLength(100)
                .IsRequired();

            // Complex Property
            builder.ComplexProperty(x => x.BillingAddress,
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
        }
    }
}
