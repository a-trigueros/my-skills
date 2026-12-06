using Microsoft.EntityFrameworkCore;

namespace Customers.Api.Infrastructure;

public sealed class CustomersDbContext(DbContextOptions<CustomersDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.Email).HasMaxLength(320);
            entity.Property(c => c.InternalRiskScore).HasField("_internalRiskScore");
        });
    }
}
