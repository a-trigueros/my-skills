namespace Customers.Api.Infrastructure;

public interface ICustomerService
{
    Task<Customer?> FindAsync(Guid id);
    IQueryable<Customer> Query();
}
