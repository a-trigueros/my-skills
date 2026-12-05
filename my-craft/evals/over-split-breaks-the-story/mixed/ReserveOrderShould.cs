using Warehouse;

namespace Warehouse.UnitTests;

public sealed class ReserveOrderShould
{
    private static readonly StockUnit StockUnitA = StockUnit.Parse("stockUnit-a");
    private static readonly StockUnit StockUnitB = StockUnit.Parse("stockUnit-b");
    private static readonly StockUnit StockUnitC = StockUnit.Parse("stockUnit-c");

    [Fact]
    public void Decrements_the_available_level_of_every_reserved_stock_unit()
    {
        var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4), (StockUnitC, 7)]);

        stock.Reserve([(StockUnitA, 6), (StockUnitB, 3), (StockUnitC, 7)]);

        Assert.Equal(4, stock.Available(StockUnitA));
        Assert.Equal(1, stock.Available(StockUnitB));
        Assert.Equal(0, stock.Available(StockUnitC));
    }

    [Fact]
    public void Accumulates_reservations_across_calls()
    {
        var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4)]);

        stock.Reserve([(StockUnitA, 3), (StockUnitB, 2)]);
        stock.Reserve([(StockUnitA, 4), (StockUnitB, 1)]);

        Assert.Equal(3, stock.Available(StockUnitA));
        Assert.Equal(1, stock.Available(StockUnitB));
    }

    [Fact]
    public void Leaves_unreserved_stock_units_untouched()
    {
        var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4), (StockUnitC, 7)]);

        stock.Reserve([(StockUnitA, 6)]);

        Assert.Equal(4, stock.Available(StockUnitA));
        Assert.Equal(4, stock.Available(StockUnitB));
        Assert.Equal(7, stock.Available(StockUnitC));
    }

    [Fact]
    public void Reserves_the_full_stock_of_multiple_stock_units_at_their_boundaries()
    {
        var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4), (StockUnitC, 7)]);

        stock.Reserve([(StockUnitA, 10), (StockUnitB, 4), (StockUnitC, 7)]);

        Assert.Equal(0, stock.Available(StockUnitA));
        Assert.Equal(0, stock.Available(StockUnitB));
        Assert.Equal(0, stock.Available(StockUnitC));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_any_line_has_insufficient_stock()
        {
            var stock = new Stock([(StockUnitA, 10), (StockUnitB, 4), (StockUnitC, 7)]);

            Assert.Throws<InsufficientStockException>(
                () => stock.Reserve([(StockUnitA, 6), (StockUnitB, 9), (StockUnitC, 1)]));

            Assert.Equal(10, stock.Available(StockUnitA));
            Assert.Equal(4, stock.Available(StockUnitB));
            Assert.Equal(7, stock.Available(StockUnitC));
        }

        [Fact]
        public void When_a_quantity_is_not_positive()
        {
            var stock = new Stock([(StockUnitA, 10)]);

            Assert.Throws<ArgumentException>(
                () => stock.Reserve([(StockUnitA, 0)]));
        }
    }
}
