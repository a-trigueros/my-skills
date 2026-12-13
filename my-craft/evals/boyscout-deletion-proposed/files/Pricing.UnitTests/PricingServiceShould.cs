namespace Pricing.UnitTests;

public class PricingServiceShould
{
    [Fact]
    public void Converts_an_amount_to_francs_with_the_table_rate()
    {
        var service = new PricingService(new FxRateTable(new Dictionary<string, decimal>
        {
            ["EUR"] = 6.55957m,
        }));

        Assert.Equal(655.957m, service.ConvertToFrancs(100m, "EUR"));
    }

    public class Fail
    {
        [Fact]
        public void When_the_currency_is_unknown()
        {
            var service = new PricingService(new FxRateTable(new Dictionary<string, decimal>
            {
                ["EUR"] = 6.55957m,
            }));

            Assert.Throws<KeyNotFoundException>(() => service.ConvertToFrancs(100m, "GBP"));
        }
    }
}
