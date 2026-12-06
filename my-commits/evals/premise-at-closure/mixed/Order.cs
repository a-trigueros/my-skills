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

        try
        {
            _stock.Reserve(lines);
            placed.AddRange(lines);
        }
        catch (InsufficientStockException)
        {
            // shortcut: compensates by receiving back — a dedicated Release
            // comes with the next checkpoint
            foreach (var (sku, quantity) in placed)
                _stock.Receive(sku, quantity);

            throw;
        }
    }
}
