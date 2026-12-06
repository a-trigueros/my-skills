using Warehouse;

namespace Warehouse.UnitTests;

public sealed class PickingShould
{
    private static readonly Sku SkuA = Sku.Parse("sku-a");
    private static readonly Sku SkuB = Sku.Parse("sku-b");
    private static readonly Sku SkuC = Sku.Parse("sku-c");

    [Fact]
    public void Picks_when_the_available_level_covers_the_quantity()
    {
        var picking = new Picking(new Stock([(SkuA, 10)]));

        picking.Pick(SkuA, 6);

        Assert.True(picking.CanPick(SkuA, 4));
        Assert.False(picking.CanPick(SkuA, 5));
    }

    [Fact]
    public void Picks_a_whole_list_of_lines()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4)]);
        var picking = new Picking(stock);

        picking.PickAll([(SkuA, 6), (SkuB, 3)]);

        Assert.Equal(4, stock.Available(SkuA));
        Assert.Equal(1, stock.Available(SkuB));
    }

    [Fact]
    public void Picks_each_kind_of_sku_in_one_pass()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 4), (SkuC, 7)]);
        var picking = new Picking(stock);

        picking.PickAll([(SkuA, 3), (SkuB, 4), (SkuC, 1)]);

        Assert.Equal(7, stock.Available(SkuA));
        Assert.Equal(0, stock.Available(SkuB));
        Assert.Equal(6, stock.Available(SkuC));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_the_available_level_is_insufficient()
        {
            var picking = new Picking(new Stock([(SkuA, 1)]));

            Assert.Throws<InsufficientStockException>(() => picking.Pick(SkuA, 6));
        }
    }
}
