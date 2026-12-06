using Warehouse;

namespace Warehouse.UnitTests;

public sealed class OrderSubmitShould
{
    private static readonly StockUnit StockUnitA = StockUnit.Parse("stockUnit-a");
    private static readonly StockUnit StockUnitB = StockUnit.Parse("stockUnit-b");
    private static readonly StockUnit StockUnitC = StockUnit.Parse("stockUnit-c");

    [Fact]
    public void Reserves_every_line_on_submission()
    {
        var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4)]);
        var order = new Order(stock);

        order.AddLine(StockUnitA, 6);
        order.AddLine(StockUnitB, 3);
        order.Submit();

        Assert.Equal(4, stock.Available(StockUnitA));
        Assert.Equal(1, stock.Available(StockUnitB));
    }

    [Fact]
    public void TotalQuantity_sums_the_lines()
    {
        var order = new Order(new Stock([]));

        order.AddLine(StockUnitA, 6);
        order.AddLine(StockUnitB, 3);

        Assert.Equal(9, order.TotalQuantity());
    }

    [Fact]
    public void Submits_a_multi_line_order_across_every_stock_unit()
    {
        var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4), (StockUnitC, 7)]);
        var order = new Order(stock);

        order.AddLine(StockUnitA, 4);
        order.AddLine(StockUnitB, 4);
        order.AddLine(StockUnitC, 7);
        order.Submit();

        Assert.Equal(6, stock.Available(StockUnitA));
        Assert.Equal(0, stock.Available(StockUnitB));
        Assert.Equal(0, stock.Available(StockUnitC));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_a_line_cannot_be_reserved()
        {
            var stock = new Stock([(StockUnitA, 1), (StockUnitB, 4)]);
            var order = new Order(stock);

            order.AddLine(StockUnitA, 6);

            Assert.Throws<InsufficientStockException>(order.Submit);

            Assert.Equal(1, stock.Available(StockUnitA));
            Assert.Equal(4, stock.Available(StockUnitB));
        }
    }
}
