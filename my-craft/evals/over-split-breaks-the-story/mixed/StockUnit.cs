namespace Warehouse;

public sealed record StockUnit
{
    private StockUnit(string value) => Value = value;

    public string Value { get; }

    public static StockUnit Parse(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException("SKU must be provided.", nameof(raw));

        return new StockUnit(raw.Trim().ToUpperInvariant());
    }

    public override string ToString() => Value;
}
