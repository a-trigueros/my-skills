namespace Warehouse;

public sealed record Sku
{
    private Sku(string value) => Value = value;

    public string Value { get; }

    public static Sku Parse(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException("SKU must be provided.", nameof(raw));

        return new Sku(raw.Trim().ToUpperInvariant());
    }

    public override string ToString() => Value;
}
