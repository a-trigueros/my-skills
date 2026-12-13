namespace Pricing.UnitTests;

public class FxRateTableShould
{
    [Fact]
    public void Converts_with_the_rate_of_the_asked_currency()
    {
        var table = new FxRateTable(new Dictionary<string, decimal>
        {
            ["EUR"] = 6.55957m,
            ["CHF"] = 1.06m,
        });

        Assert.Equal(106m, table.ConvertToFrancs(100m, "CHF"));
    }
}
