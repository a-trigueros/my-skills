using Warehouse;

namespace Warehouse.UnitTests;

public sealed class ReserveOrderShould
{
    private static readonly Sku SkuA = Sku.Parse("sku-a");
    private static readonly Sku SkuB = Sku.Parse("sku-b");

    [Fact]
    public void Decrements_the_available_level_of_every_reserved_sku()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4)]);

        stock.Reserve([(SkuA, 6), (SkuB, 3)]);

        Assert.Equal(4, stock.Available(SkuA));
        Assert.Equal(1, stock.Available(SkuB));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_any_line_has_insufficient_stock()
        {
            var stock = new Stock([(SkuA, 10), (SkuB, 4)]);

            Assert.Throws<InsufficientStockException>(
                () => stock.Reserve([(SkuA, 6), (SkuB, 9)]));

            Assert.Equal(10, stock.Available(SkuA));
            Assert.Equal(4, stock.Available(SkuB));
        }
    }
}
