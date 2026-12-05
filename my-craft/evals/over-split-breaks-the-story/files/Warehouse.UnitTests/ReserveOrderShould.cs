using Warehouse;

namespace Warehouse.UnitTests;

public sealed class ReserveOrderShould
{
    private static readonly Sku SkuA = Sku.Parse("sku-a");
    private static readonly Sku SkuB = Sku.Parse("sku-b");
    private static readonly Sku SkuC = Sku.Parse("sku-c");

    [Fact]
    public void Decrements_the_available_level_of_every_reserved_sku()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4), (SkuC, 7)]);

        stock.Reserve([(SkuA, 6), (SkuB, 3), (SkuC, 7)]);

        Assert.Equal(4, stock.Available(SkuA));
        Assert.Equal(1, stock.Available(SkuB));
        Assert.Equal(0, stock.Available(SkuC));
    }

    [Fact]
    public void Accumulates_reservations_across_calls()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4)]);

        stock.Reserve([(SkuA, 3), (SkuB, 2)]);
        stock.Reserve([(SkuA, 4), (SkuB, 1)]);

        Assert.Equal(3, stock.Available(SkuA));
        Assert.Equal(1, stock.Available(SkuB));
    }

    [Fact]
    public void Leaves_unreserved_skus_untouched()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4), (SkuC, 7)]);

        stock.Reserve([(SkuA, 6)]);

        Assert.Equal(4, stock.Available(SkuA));
        Assert.Equal(4, stock.Available(SkuB));
        Assert.Equal(7, stock.Available(SkuC));
    }

    [Fact]
    public void Reserves_the_full_stock_of_multiple_skus_at_their_boundaries()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4), (SkuC, 7)]);

        stock.Reserve([(SkuA, 10), (SkuB, 4), (SkuC, 7)]);

        Assert.Equal(0, stock.Available(SkuA));
        Assert.Equal(0, stock.Available(SkuB));
        Assert.Equal(0, stock.Available(SkuC));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_any_line_has_insufficient_stock()
        {
            var stock = new Stock([(SkuA, 10), (SkuB, 4), (SkuC, 7)]);

            Assert.Throws<InsufficientStockException>(
                () => stock.Reserve([(SkuA, 6), (SkuB, 9), (SkuC, 1)]));

            Assert.Equal(10, stock.Available(SkuA));
            Assert.Equal(4, stock.Available(SkuB));
            Assert.Equal(7, stock.Available(SkuC));
        }

        [Fact]
        public void When_a_quantity_is_not_positive()
        {
            var stock = new Stock([(SkuA, 10)]);

            Assert.Throws<ArgumentException>(
                () => stock.Reserve([(SkuA, 0)]));
        }
    }
}
