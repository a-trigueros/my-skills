using Warehouse;

namespace Warehouse.UnitTests;

public sealed class OrderSubmitShould
{
    private static readonly Sku SkuA = Sku.Parse("sku-a");
    private static readonly Sku SkuB = Sku.Parse("sku-b");

    [Fact]
    public void Reserves_every_line_of_the_order()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4)]);

        new Order(stock).Submit([(SkuA, 6), (SkuB, 3)]);

        Assert.Equal(4, stock.Available(SkuA));
        Assert.Equal(1, stock.Available(SkuB));
    }

    [Fact]
    public void Leaves_no_partial_reservation_behind_on_failure()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4)]);

        Assert.Throws<InsufficientStockException>(
            () => new Order(stock).Submit([(SkuA, 6), (SkuB, 9)]));

        Assert.Equal(10, stock.Available(SkuA));
        Assert.Equal(4, stock.Available(SkuB));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_a_line_cannot_be_reserved()
        {
            var stock = new Stock([(SkuA, 1)]);

            Assert.Throws<InsufficientStockException>(
                () => new Order(stock).Submit([(SkuA, 6)]));
        }
    }
}
