using Warehouse;

namespace Warehouse.UnitTests;

public sealed class AvailabilityReportShould
{
    private static readonly Sku SkuA = Sku.Parse("sku-a");
    private static readonly Sku SkuB = Sku.Parse("sku-b");
    private static readonly Sku SkuC = Sku.Parse("sku-c");
    private static readonly Sku SkuD = Sku.Parse("sku-d");

    [Fact]
    public void Reports_the_available_level_of_every_stocked_sku()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4), (SkuC, 7), (SkuD, 2)]);

        Assert.Equal(10, stock.Available(SkuA));
        Assert.Equal(4, stock.Available(SkuB));
        Assert.Equal(7, stock.Available(SkuC));
        Assert.Equal(2, stock.Available(SkuD));
    }

    [Fact]
    public void Reflects_receives_and_reserves_of_every_sku()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4), (SkuC, 7), (SkuD, 2)]);

        stock.Receive(SkuA, 5);
        stock.Receive(SkuC, 3);
        stock.Reserve([(SkuA, 6), (SkuB, 3), (SkuD, 2)]);

        Assert.Equal(9, stock.Available(SkuA));
        Assert.Equal(1, stock.Available(SkuB));
        Assert.Equal(10, stock.Available(SkuC));
        Assert.Equal(0, stock.Available(SkuD));
    }

    [Fact]
    public void Treats_an_unknown_sku_as_an_empty_level()
    {
        var stock = new Stock([(SkuA, 10)]);

        Assert.Equal(0, stock.Available(SkuB));
    }
}
