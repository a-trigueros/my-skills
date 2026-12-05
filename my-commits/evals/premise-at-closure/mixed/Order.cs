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
        var placed = new List<(Sku sku, int quantity)>();

        foreach (var (sku, quantity) in lines)
        {
            try
            {
                _stock.Reserve([(sku, quantity)]);
                placed.Add((sku, quantity));
            }
            catch (InsufficientStockException)
            {
                Compensate(placed);
                throw;
            }
        }
    }

    // shortcut: compensates by receiving back — a dedicated Release comes
    // with the next checkpoint
    private void Compensate(List<(Sku sku, int quantity)> placed)
    {
        foreach (var (sku, quantity) in placed)
            _stock.Receive(sku, quantity);
    }
}
