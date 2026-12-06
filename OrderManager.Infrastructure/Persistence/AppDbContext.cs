using Microsoft.EntityFrameworkCore;

using OrderManager.Domain.Customers;
using OrderManager.Domain.Orders;
using OrderManager.Domain.Products;

namespace OrderManager.Infrastructure.Persistence
{
    public sealed class AppDbContext(
        DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly);


            base.OnModelCreating(modelBuilder);
        }
    }
}
