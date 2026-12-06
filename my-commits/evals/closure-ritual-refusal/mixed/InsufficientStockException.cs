namespace Warehouse;

public sealed class InsufficientStockException(Sku sku, int requested, int available)
    : Exception($"Insufficient stock for {sku}: requested {requested}, available {available}.")
{ }
