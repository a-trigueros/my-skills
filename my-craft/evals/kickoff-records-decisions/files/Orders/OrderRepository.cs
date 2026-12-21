namespace Orders;

public interface IOrderRepository
{
    Order? Get(Guid id);
    void Save(Order order);
}

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly Dictionary<Guid, Order> _orders = new();

    public Order? Get(Guid id) => _orders.TryGetValue(id, out var order) ? order : null;

    public void Save(Order order) => _orders[order.Id] = order;
}
