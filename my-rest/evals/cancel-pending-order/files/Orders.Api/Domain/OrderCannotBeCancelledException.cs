namespace Orders.Api.Domain;

public sealed class OrderCannotBeCancelledException(int orderId, OrderStatus status)
    : Exception($"Order {orderId} cannot be cancelled from status {status}.");
