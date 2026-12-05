namespace Warehouse;

public sealed class Order
{
    private readonly Stock _stock;
    private readonly List<(StockUnit stockUnit, int quantity)> _lines = [];

    public Order(Stock stock)
    {
        _stock = stock;
    }

    public void AddLine(StockUnit stockUnit, int quantity)
    {
        _lines.Add((stockUnit, quantity));
    }

    public int TotalQuantity()
    {
        var total = 0;

        foreach (var (_, quantity) in _lines)
            total += quantity;

        return total;
    }

    public void Submit()
    {
        _stock.Reserve(_lines);
    }
}
