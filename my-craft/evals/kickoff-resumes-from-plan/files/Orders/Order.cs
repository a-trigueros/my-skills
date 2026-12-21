namespace Orders;

public enum OrderStatus { Draft, Placed, Shipped, Cancelled }

public sealed class Order
{
    public required Guid Id { get; init; }
    public required string CustomerEmail { get; init; }
    public required decimal Total { get; init; }
    public OrderStatus Status { get; set; }
}
