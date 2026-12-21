namespace Orders;

public sealed class OrderService
{
    private readonly IOrderRepository _orders;

    public OrderService(IOrderRepository orders) => _orders = orders;

    public Order Place(string customerEmail, decimal total)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerEmail = customerEmail,
            Total = total,
            Status = OrderStatus.Placed
        };
        _orders.Save(order);
        return order;
    }

    public void Ship(Guid id)
    {
        var order = _orders.Get(id) ?? throw new InvalidOperationException("Unknown order");
        if (order.Status != OrderStatus.Placed)
            throw new InvalidOperationException("Only placed orders can be shipped");
        order.Status = OrderStatus.Shipped;
        _orders.Save(order);
    }

    public void Cancel(Guid id)
    {
        var order = _orders.Get(id) ?? throw new InvalidOperationException("Unknown order");
        if (order.Status == OrderStatus.Shipped)
            throw new InvalidOperationException("A shipped order cannot be cancelled");
        // TODO(milestone 2): refund via IPaymentPort.
        order.Status = OrderStatus.Cancelled;
        _orders.Save(order);
    }
}
