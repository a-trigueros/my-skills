using Warehouse;

namespace Warehouse.UnitTests;

public sealed class OrderSubmitShould
{
    private static readonly Sku SkuA = Sku.Parse("sku-a");
    private static readonly Sku SkuB = Sku.Parse("sku-b");
    private static readonly Sku SkuC = Sku.Parse("sku-c");

    [Fact]
    public void Reserves_every_line_on_submission()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4)]);
        var order = new Order(stock);

        order.AddLine(SkuA, 6);
        order.AddLine(SkuB, 3);
        order.Submit();

        Assert.Equal(4, stock.Available(SkuA));
        Assert.Equal(1, stock.Available(SkuB));
    }

    [Fact]
    public void TotalQuantity_sums_the_lines()
    {
        var order = new Order(new Stock([]));

        order.AddLine(SkuA, 6);
        order.AddLine(SkuB, 3);

        Assert.Equal(9, order.TotalQuantity());
    }

    [Fact]
    public void Submits_a_multi_line_order_across_every_sku()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4), (SkuC, 7)]);
        var order = new Order(stock);

        order.AddLine(SkuA, 4);
        order.AddLine(SkuB, 4);
        order.AddLine(SkuC, 7);
        order.Submit();

        Assert.Equal(6, stock.Available(SkuA));
        Assert.Equal(0, stock.Available(SkuB));
        Assert.Equal(0, stock.Available(SkuC));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_a_line_cannot_be_reserved()
        {
            var stock = new Stock([(SkuA, 1), (SkuB, 4)]);
            var order = new Order(stock);

            order.AddLine(SkuA, 6);

            Assert.Throws<InsufficientStockException>(order.Submit);

            Assert.Equal(1, stock.Available(SkuA));
            Assert.Equal(4, stock.Available(SkuB));
        }
    }
}
