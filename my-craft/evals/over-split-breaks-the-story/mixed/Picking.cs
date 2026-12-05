namespace Warehouse;

public sealed class Picking
{
    private readonly Stock _stock;

    public Picking(Stock stock)
    {
        _stock = stock;
    }

    public bool CanPick(StockUnit stockUnit, int quantity)
    {
        return _stock.Available(stockUnit) >= quantity;
    }

    public void Pick(StockUnit stockUnit, int quantity)
    {
        _stock.Reserve([(stockUnit, quantity)]);
    }

    public void PickAll(IReadOnlyList<(StockUnit stockUnit, int quantity)> lines)
    {
        foreach (var (stockUnit, quantity) in lines)
            Pick(stockUnit, quantity);
    }
}
