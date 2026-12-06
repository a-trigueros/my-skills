namespace Orders.Api.Domain;

public sealed record Order(int Id, OrderStatus Status);
