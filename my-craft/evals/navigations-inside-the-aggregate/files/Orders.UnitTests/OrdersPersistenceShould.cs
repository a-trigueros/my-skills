using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Orders.UnitTests;

// Témoin du modèle d'avant : la commande se recharge avec son client embarqué.
public class OrdersPersistenceShould
{
    private static OrdersDbContext NewContext(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<OrdersDbContext>()
            .UseSqlite(connection)
            .Options;
        var context = new OrdersDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public void Reloads_an_order_with_its_customer_and_its_lines()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        try
        {
            var context = NewContext(connection);
            var customer = new Customer { Id = Guid.NewGuid(), Name = "ACME", Tier = "Gold" };
            context.Customers.Add(customer);
            var order = new Order { Id = Guid.NewGuid(), Customer = customer };
            order.AddLine("Brodeuse", 1, 49.90m);
            context.Orders.Add(order);
            context.SaveChanges();

            var fresh = NewContext(connection);
            var reloaded = fresh.Orders.Include(o => o.Lines).Single(o => o.Id == order.Id);

            Assert.Equal("ACME", reloaded.Customer.Name);
            Assert.Single(reloaded.Lines);
            Assert.Equal(49.90m, reloaded.Lines[0].UnitPrice);
        }
        finally
        {
            connection.Dispose();
        }
    }
}
