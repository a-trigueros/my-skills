namespace Orders.Api.Domain;

public sealed class OrderService : IOrderService
{
    private readonly Dictionary<int, Order> _orders = new()
    {
        [1] = new Order(1, OrderStatus.Pending),
        [2] = new Order(2, OrderStatus.Shipped),
        [3] = new Order(3, OrderStatus.Delivered),
    };

    public void CancelOrder(int orderId)
    {
        var order = _orders[orderId];

        if (order.Status != OrderStatus.Pending)
            throw new OrderCannotBeCancelledException(orderId, order.Status);

        _orders[orderId] = order with { Status = OrderStatus.Cancelled };
    }
}
