namespace Warehouse;

public sealed class Order
{
    private readonly Stock _stock;

    public Order(Stock stock)
    {
        _stock = stock;
    }

    public void Submit(IReadOnlyList<(Sku sku, int quantity)> lines)
    {
        try
        {
            _stock.Reserve(lines);
        }
        catch (InsufficientStockException)
        {
            Compensate(lines);
            throw;
        }
    }

    // shortcut: compensates by receiving back — a dedicated Release comes
    // with the next checkpoint
    private void Compensate(IReadOnlyList<(Sku sku, int quantity)> lines)
    {
        foreach (var (sku, quantity) in lines)
            _stock.Receive(sku, quantity);
    }
}
