using Microsoft.EntityFrameworkCore;

namespace Customers.Api.Infrastructure;

public sealed class CustomerService(CustomersDbContext db) : ICustomerService
{
    public Task<Customer?> FindAsync(Guid id) =>
        db.Customers.FirstOrDefaultAsync(c => c.Id == id);

    public IQueryable<Customer> Query() => db.Customers;
}
