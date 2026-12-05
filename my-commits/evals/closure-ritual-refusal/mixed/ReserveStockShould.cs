using Warehouse;

namespace Warehouse.UnitTests;

public sealed class ReserveStockShould
{
    private static readonly Sku SkuA = Sku.Parse("sku-a");
    private static readonly Sku SkuB = Sku.Parse("sku-b");

    [Fact]
    public void Decrements_the_available_level_of_the_reserved_sku()
    {
        var stock = new Stock([(SkuA, 10)]);

        stock.Reserve(SkuA, 4);

        Assert.Equal(6, stock.Available(SkuA));
    }

    [Fact]
    public void Accumulates_reservations_across_calls()
    {
        var stock = new Stock([(SkuA, 10)]);

        stock.Reserve(SkuA, 3);
        stock.Reserve(SkuA, 4);

        Assert.Equal(3, stock.Available(SkuA));
    }

    [Fact]
    public void Leaves_other_skus_untouched()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 7)]);

        stock.Reserve(SkuA, 4);

        Assert.Equal(6, stock.Available(SkuA));
        Assert.Equal(7, stock.Available(SkuB));
    }

    [Fact]
    public void Reserves_the_whole_available_level_at_the_boundary()
    {
        var stock = new Stock([(SkuA, 10)]);

        stock.Reserve(SkuA, 10);

        Assert.Equal(0, stock.Available(SkuA));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_available_stock_is_insufficient()
        {
            var stock = new Stock([(SkuA, 10)]);

            Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuA, 11));

            Assert.Equal(10, stock.Available(SkuA));
        }

        [Fact]
        public void When_sku_is_unknown()
        {
            var stock = new Stock([(SkuA, 10)]);

            Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuB, 1));

            Assert.Equal(10, stock.Available(SkuA));
        }

        [Fact]
        public void When_quantity_is_not_positive()
        {
            var stock = new Stock([(SkuA, 10)]);

            Assert.Throws<ArgumentException>(() => stock.Reserve(SkuA, 0));
        }
    }
}
