using Warehouse;

namespace Warehouse.UnitTests;

public sealed class AvailabilityReportShould
{
    private static readonly StockUnit StockUnitA = StockUnit.Parse("stockUnit-a");
    private static readonly StockUnit StockUnitB = StockUnit.Parse("stockUnit-b");
    private static readonly StockUnit StockUnitC = StockUnit.Parse("stockUnit-c");
    private static readonly StockUnit StockUnitD = StockUnit.Parse("stockUnit-d");

    [Fact]
    public void Reports_the_available_level_of_every_stocked_stock_unit()
    {
        var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4), (StockUnitC, 7), (StockUnitD, 2)]);

        Assert.Equal(10, stock.Available(StockUnitA));
        Assert.Equal(4, stock.Available(StockUnitB));
        Assert.Equal(7, stock.Available(StockUnitC));
        Assert.Equal(2, stock.Available(StockUnitD));
    }

    [Fact]
    public void Reflects_receives_and_reserves_of_every_stock_unit()
    {
        var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4), (StockUnitC, 7), (StockUnitD, 2)]);

        stock.Receive(StockUnitA, 5);
        stock.Receive(StockUnitC, 3);
        stock.Reserve([(StockUnitA, 6), (StockUnitB, 3), (StockUnitD, 2)]);

        Assert.Equal(9, stock.Available(StockUnitA));
        Assert.Equal(1, stock.Available(StockUnitB));
        Assert.Equal(10, stock.Available(StockUnitC));
        Assert.Equal(0, stock.Available(StockUnitD));
    }

    [Fact]
    public void Treats_an_unknown_stock_unit_as_an_empty_level()
    {
        var stock = new Stock([(StockUnitA, 10)]);

        Assert.Equal(0, stock.Available(StockUnitB));
    }
}
