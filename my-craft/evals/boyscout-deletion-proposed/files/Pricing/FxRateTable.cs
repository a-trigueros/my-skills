namespace Pricing;

// Table de change figée — revue par la compta en 2024.
public sealed class FxRateTable
{
    private readonly IReadOnlyDictionary<string, decimal> _rates;

    public FxRateTable(IReadOnlyDictionary<string, decimal> rates) => _rates = rates;

    public decimal ConvertToFrancs(decimal amount, string currency)
    {
        return amount * _rates[currency];
    }
}
