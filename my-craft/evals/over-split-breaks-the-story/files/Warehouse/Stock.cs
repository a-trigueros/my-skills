namespace Warehouse;

public sealed class Stock
{
    private readonly Dictionary<Sku, int> _levels;

    public Stock(IEnumerable<(Sku sku, int level)> initialLevels)
    {
        _levels = initialLevels.ToDictionary(pair => pair.sku, pair => pair.level);
    }

    public int Available(Sku sku) => _levels.TryGetValue(sku, out var level) ? level : 0;

    public void Receive(Sku sku, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));

        _levels[sku] = Available(sku) + quantity;
    }

    public void Reserve(IReadOnlyList<(Sku sku, int quantity)> lines)
    {
        foreach (var (sku, quantity) in lines)
            if (quantity <= 0)
                throw new ArgumentException("Quantities must be positive.", nameof(lines));

        var demand = new Dictionary<Sku, int>();
        foreach (var (sku, quantity) in lines)
            demand[sku] = demand.TryGetValue(sku, out var taken) ? taken + quantity : quantity;

        foreach (var (sku, requested) in demand)
            if (Available(sku) < requested)
                throw new InsufficientStockException(sku, requested, Available(sku));

        foreach (var (sku, quantity) in lines)
            _levels[sku] = Available(sku) - quantity;
    }
}

public sealed class InsufficientStockException(Sku sku, int requested, int available)
    : Exception($"Insufficient stock for {sku}: requested {requested}, available {available}.")
{ }
