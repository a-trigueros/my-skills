namespace Pricing;

// Taux du jour, sourcés par la feuille hebdomadaire du desk.
public sealed class RateProvider
{
    private readonly IReadOnlyDictionary<string, decimal> _rates;

    public RateProvider(IReadOnlyDictionary<string, decimal> rates) => _rates = rates;

    public decimal ConvertToFrancs(decimal amount, string currency)
    {
        return amount * _rates[currency];
    }
}
