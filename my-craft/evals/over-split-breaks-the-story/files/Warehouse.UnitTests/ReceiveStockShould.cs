using Warehouse;

namespace Warehouse.UnitTests;

public sealed class ReceiveStockShould
{
    private static readonly Sku SkuA = Sku.Parse("sku-a");
    private static readonly Sku SkuB = Sku.Parse("sku-b");

    [Fact]
    public void Increases_the_available_level_of_the_received_sku()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4)]);

        stock.Receive(SkuA, 5);
        stock.Receive(SkuB, 2);

        Assert.Equal(15, stock.Available(SkuA));
        Assert.Equal(6, stock.Available(SkuB));
    }

    [Fact]
    public void Keeps_other_skus_untouched()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4)]);

        stock.Receive(SkuA, 5);

        Assert.Equal(4, stock.Available(SkuB));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_quantity_is_not_positive()
        {
            var stock = new Stock([(SkuA, 10)]);

            Assert.Throws<ArgumentException>(() => stock.Receive(SkuA, 0));
        }
    }
}
