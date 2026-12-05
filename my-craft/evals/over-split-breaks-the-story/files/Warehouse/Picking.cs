namespace Warehouse;

public sealed class Picking
{
    private readonly Stock _stock;

    public Picking(Stock stock)
    {
        _stock = stock;
    }

    public bool CanPick(Sku sku, int quantity)
    {
        return _stock.Available(sku) >= quantity;
    }

    public void Pick(Sku sku, int quantity)
    {
        _stock.Reserve([(sku, quantity)]);
    }

    public void PickAll(IReadOnlyList<(Sku sku, int quantity)> lines)
    {
        foreach (var (sku, quantity) in lines)
            Pick(sku, quantity);
    }
}
