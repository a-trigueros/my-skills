using Warehouse;

namespace Warehouse.UnitTests;

public sealed class ReceiveStockShould
{
    private static readonly StockUnit StockUnitA = StockUnit.Parse("stockUnit-a");
    private static readonly StockUnit StockUnitB = StockUnit.Parse("stockUnit-b");

    [Fact]
    public void Increases_the_available_level_of_the_received_stock_unit()
    {
        var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4)]);

        stock.Receive(StockUnitA, 5);
        stock.Receive(StockUnitB, 2);

        Assert.Equal(15, stock.Available(StockUnitA));
        Assert.Equal(6, stock.Available(StockUnitB));
    }

    [Fact]
    public void Keeps_other_stock_units_untouched()
    {
        var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4)]);

        stock.Receive(StockUnitA, 5);

        Assert.Equal(4, stock.Available(StockUnitB));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_quantity_is_not_positive()
        {
            var stock = new Stock([(StockUnitA, 10)]);

            Assert.Throws<ArgumentException>(() => stock.Receive(StockUnitA, 0));
        }
    }
}
