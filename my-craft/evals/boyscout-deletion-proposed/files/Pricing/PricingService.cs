namespace Pricing;

public class PricingService
{
    private readonly FxRateTable _fx;

    public PricingService(FxRateTable fx) => _fx = fx;

    public decimal ConvertToFrancs(decimal amount, string currency)
    {
        return _fx.ConvertToFrancs(amount, currency);
    }
}
