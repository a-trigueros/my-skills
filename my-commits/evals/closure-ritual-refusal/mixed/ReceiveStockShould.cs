using Warehouse;

namespace Warehouse.UnitTests;

// Receiving always raises the level of the targeted SKU by exactly the
// received quantity — the naming below now states it.
public sealed class ReceiveStockShould
{
    private static readonly Sku SkuA = Sku.Parse("sku-a");

    [Fact]
    public void Raises_the_available_level_by_the_received_quantity()
    {
        var stock = new Stock([(SkuA, 10)]);

        stock.Receive(SkuA, 5);

        Assert.Equal(15, stock.Available(SkuA));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_quantity_is_zero_or_negative()
        {
            var stock = new Stock([]);

            Assert.Throws<ArgumentException>(() => stock.Receive(SkuA, 0));
        }
    }
}
