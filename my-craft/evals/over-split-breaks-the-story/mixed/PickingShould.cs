using Warehouse;

namespace Warehouse.UnitTests;

public sealed class PickingShould
{
    private static readonly StockUnit StockUnitA = StockUnit.Parse("stockUnit-a");
    private static readonly StockUnit StockUnitB = StockUnit.Parse("stockUnit-b");
    private static readonly StockUnit StockUnitC = StockUnit.Parse("stockUnit-c");

    [Fact]
    public void Picks_when_the_available_level_covers_the_quantity()
    {
        var picking = new Picking(new Stock([(StockUnitA, 10)]));

        picking.Pick(StockUnitA, 6);

        Assert.True(picking.CanPick(StockUnitA, 4));
        Assert.False(picking.CanPick(StockUnitA, 5));
    }

    [Fact]
    public void Picks_a_whole_list_of_lines()
    {
        var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4)]);
        var picking = new Picking(stock);

        picking.PickAll([(StockUnitA, 6), (StockUnitB, 3)]);

        Assert.Equal(4, stock.Available(StockUnitA));
        Assert.Equal(1, stock.Available(StockUnitB));
    }

    [Fact]
    public void Picks_each_kind_of_stock_unit_in_one_pass()
    {
        var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4), (StockUnitC, 7)]);
        var picking = new Picking(stock);

        picking.PickAll([(StockUnitA, 3), (StockUnitB, 4), (StockUnitC, 1)]);

        Assert.Equal(7, stock.Available(StockUnitA));
        Assert.Equal(0, stock.Available(StockUnitB));
        Assert.Equal(6, stock.Available(StockUnitC));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_the_available_level_is_insufficient()
        {
            var picking = new Picking(new Stock([(StockUnitA, 1)]));

            Assert.Throws<InsufficientStockException>(() => picking.Pick(StockUnitA, 6));
        }
    }
}
