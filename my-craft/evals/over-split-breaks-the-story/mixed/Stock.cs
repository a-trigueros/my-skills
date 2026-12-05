namespace Warehouse;

public sealed class Stock
{
    private readonly Dictionary<StockUnit, int> _levels;

    public Stock(IEnumerable<(StockUnit stockUnit, int level)> initialLevels)
    {
        _levels = initialLevels.ToDictionary(pair => pair.stockUnit, pair.level);
    }

    public int Available(StockUnit stockUnit) => _levels.TryGetValue(stockUnit, out var level) ? level : 0;

    public void Receive(StockUnit stockUnit, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));

        _levels[stockUnit] = Available(stockUnit) + quantity;
    }

    public void Reserve(IReadOnlyList<(StockUnit stockUnit, int quantity)> lines)
    {
        foreach (var (stockUnit, quantity) in lines)
            if (quantity <= 0)
                throw new ArgumentException("Quantities must be positive.", nameof(lines));

        foreach (var (stockUnit, quantity) in lines)
            if (Available(stockUnit) < quantity)
                throw new InsufficientStockException(stockUnit, quantity, Available(stockUnit));

        foreach (var (stockUnit, quantity) in lines)
            _levels[stockUnit] = Available(stockUnit) - quantity;
    }
}

public sealed class InsufficientStockException(StockUnit stockUnit, int requested, int available)
    : Exception($"Insufficient stock for {stockUnit}: requested {requested}, available {available}.")
