using Warehouse;

namespace Warehouse.UnitTests;

public sealed class ReceiveStockShould
{
    private static readonly Sku SkuA = Sku.Parse("sku-a");

    [Fact]
    public void Increases_the_available_level()
    {
        var stock = new Stock([(SkuA, 10)]);

        stock.Receive(SkuA, 5);

        Assert.Equal(15, stock.Available(SkuA));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_quantity_is_not_positive()
        {
            var stock = new Stock([]);

            Assert.Throws<ArgumentException>(() => stock.Receive(SkuA, 0));
        }
    }
}
