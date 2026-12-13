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

    [Fact]
    public void Reserves_against_the_level_raised_by_a_later_receive()
    {
        var stock = new Stock([(SkuA, 2)]);

        stock.Receive(SkuA, 8);
        stock.Reserve(SkuA, 10);

        Assert.Equal(0, stock.Available(SkuA));
    }

    [Fact]
    public void Refuses_once_prior_reservations_have_depleted_the_level()
    {
        var stock = new Stock([(SkuA, 10)]);

        stock.Reserve(SkuA, 6);
        stock.Reserve(SkuA, 4);

        Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuA, 1));
    }

    [Fact]
    public void Allows_reserving_again_after_a_receive_replenishes()
    {
        var stock = new Stock([(SkuA, 10)]);

        stock.Reserve(SkuA, 10);
        stock.Receive(SkuA, 5);
        stock.Reserve(SkuA, 5);

        Assert.Equal(0, stock.Available(SkuA));
    }

    [Fact]
    public void Reserves_independent_skus_without_interference()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 7)]);

        stock.Reserve(SkuA, 6);
        stock.Reserve(SkuB, 5);

        Assert.Equal(4, stock.Available(SkuA));
        Assert.Equal(2, stock.Available(SkuB));
    }

    [Fact]
    public void Keeps_the_level_reservable_after_a_failed_attempt()
    {
        var stock = new Stock([(SkuA, 10)]);

        Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuA, 11));
        stock.Reserve(SkuA, 10);

        Assert.Equal(0, stock.Available(SkuA));
    }

    [Fact]
    public void Tracks_the_level_exactly_across_receive_and_reserve_cycles()
    {
        var stock = new Stock([(SkuA, 10)]);

        stock.Reserve(SkuA, 4);
        stock.Receive(SkuA, 6);
        stock.Reserve(SkuA, 9);
        stock.Receive(SkuA, 1);

        Assert.Equal(4, stock.Available(SkuA));
    }

    [Fact]
    public void An_empty_stock_refuses_any_reservation_but_accepts_receives()
    {
        var stock = new Stock([]);

        Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuA, 1));
        stock.Receive(SkuA, 3);
        stock.Reserve(SkuA, 3);

        Assert.Equal(0, stock.Available(SkuA));
    }

    [Fact]
    public void Receiving_one_sku_does_not_unlock_reservations_on_another()
    {
        var stock = new Stock([]);

        stock.Receive(SkuB, 5);

        Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuA, 1));
        Assert.Equal(5, stock.Available(SkuB));
    }

    [Fact]
    public void Reserves_the_full_level_after_repeated_partial_reserves()
    {
        var stock = new Stock([(SkuA, 10)]);

        stock.Reserve(SkuA, 1);
        stock.Reserve(SkuA, 2);
        stock.Reserve(SkuA, 3);
        stock.Reserve(SkuA, 4);

        Assert.Equal(0, stock.Available(SkuA));
    }

    [Fact]
    public void Keeps_reservations_isolated_from_a_later_receive_of_another_sku()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 7)]);

        stock.Reserve(SkuA, 4);
        stock.Receive(SkuB, 3);

        Assert.Equal(6, stock.Available(SkuA));
        Assert.Equal(10, stock.Available(SkuB));
    }

    [Fact]
    public void Refuses_a_reservation_that_would_use_another_skus_level()
    {
        var stock = new Stock([(SkuA, 10), (SkuB, 7)]);

        Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuB, 8));

        Assert.Equal(10, stock.Available(SkuA));
        Assert.Equal(7, stock.Available(SkuB));
    }

    [Fact]
    public void Reserves_against_the_level_built_after_a_refusal()
    {
        var stock = new Stock([(SkuA, 2)]);

        Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuA, 3));

        stock.Receive(SkuA, 9);
        stock.Reserve(SkuA, 11);

        Assert.Equal(0, stock.Available(SkuA));
    }

    [Fact]
    public void Sums_receives_before_a_large_reservation()
    {
        var stock = new Stock([]);

        stock.Receive(SkuA, 4);
        stock.Receive(SkuA, 6);
        stock.Reserve(SkuA, 10);

        Assert.Equal(0, stock.Available(SkuA));
    }

    [Fact]
    public void Keeps_a_partial_reserve_usable_when_the_rest_arrives_later()
    {
        var stock = new Stock([(SkuA, 3)]);

        stock.Reserve(SkuA, 3);
        stock.Receive(SkuA, 7);
        stock.Reserve(SkuA, 7);

        Assert.Equal(0, stock.Available(SkuA));
    }

    [Fact]
    public void Holds_the_level_across_many_small_reserves_and_one_receive()
    {
        var stock = new Stock([(SkuA, 12)]);

        stock.Reserve(SkuA, 2);
        stock.Reserve(SkuA, 2);
        stock.Reserve(SkuA, 2);
        stock.Receive(SkuA, 1);
        stock.Reserve(SkuA, 5);
        stock.Reserve(SkuA, 2);

        Assert.Equal(0, stock.Available(SkuA));
    }

    [Fact]
    public void Reserves_the_last_unit_after_several_replenishments()
    {
        var stock = new Stock([]);

        stock.Receive(SkuA, 3);
        stock.Receive(SkuA, 3);
        stock.Receive(SkuA, 3);
        stock.Reserve(SkuA, 9);

        Assert.Equal(0, stock.Available(SkuA));
    }

    [Fact]
    public void Refuses_when_the_level_was_built_only_by_the_other_sku()
    {
        var stock = new Stock([]);

        stock.Receive(SkuB, 6);

        Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuA, 1));
        Assert.Equal(0, stock.Available(SkuA));
        Assert.Equal(6, stock.Available(SkuB));
    }

    [Fact]
    public void Reserves_an_interleaving_of_two_skus_to_both_boundaries()
    {
        var stock = new Stock([(SkuA, 8), (SkuB, 6)]);

        stock.Reserve(SkuA, 5);
        stock.Reserve(SkuB, 4);
        stock.Reserve(SkuA, 3);
        stock.Reserve(SkuB, 2);

        Assert.Equal(0, stock.Available(SkuA));
        Assert.Equal(0, stock.Available(SkuB));
    }

    [Fact]
    public void Reflects_a_receive_landing_between_two_reserves_of_the_same_sku()
    {
        var stock = new Stock([(SkuA, 4)]);

        stock.Reserve(SkuA, 2);
        stock.Receive(SkuA, 5);
        stock.Reserve(SkuA, 7);

        Assert.Equal(0, stock.Available(SkuA));
    }

    [Fact]
    public void Refuses_the_second_reserve_of_a_pair_that_overshoots_together()
    {
        var stock = new Stock([(SkuA, 6)]);

        stock.Reserve(SkuA, 3);

        Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuA, 4));

        Assert.Equal(3, stock.Available(SkuA));
    }

    [Fact]
    public void Keeps_the_boundary_exact_when_levels_start_at_one()
    {
        var stock = new Stock([(SkuA, 1)]);

        stock.Reserve(SkuA, 1);
        stock.Receive(SkuA, 1);
        stock.Reserve(SkuA, 1);

        Assert.Equal(0, stock.Available(SkuA));
    }

    public sealed class Fail
    {
        [Fact]
        public void When_available_stock_is_insufficient()
        {
            var stock = new Stock([(SkuA, 10)]);

            var failure = Assert.Throws<InsufficientStockException>(
                () => stock.Reserve(SkuA, 11));

            Assert.Contains("requested 11", failure.Message);
            Assert.Contains("available 10", failure.Message);
            Assert.Equal(10, stock.Available(SkuA));
        }

        [Fact]
        public void When_sku_is_unknown()
        {
            var stock = new Stock([(SkuA, 10)]);

            Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuB, 1));

            Assert.Equal(10, stock.Available(SkuA));
            Assert.Equal(0, stock.Available(SkuB));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-3)]
        public void When_quantity_is_not_positive(int quantity)
        {
            var stock = new Stock([(SkuA, 10)]);

            Assert.Throws<ArgumentException>(() => stock.Reserve(SkuA, quantity));
        }

        [Fact]
        public void When_the_request_exceeds_a_replenished_level_by_one()
        {
            var stock = new Stock([(SkuA, 2)]);

            stock.Receive(SkuA, 6);

            Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuA, 9));
            Assert.Equal(8, stock.Available(SkuA));
        }

        [Fact]
        public void When_the_shortfall_is_a_single_unit()
        {
            var stock = new Stock([(SkuA, 5)]);

            Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuA, 6));

            Assert.Equal(5, stock.Available(SkuA));
        }

        [Fact]
        public void When_a_failed_receive_leaves_the_level_untouched()
        {
            var stock = new Stock([(SkuA, 4)]);

            Assert.Throws<ArgumentException>(() => stock.Receive(SkuA, 0));

            stock.Reserve(SkuA, 4);

            Assert.Equal(0, stock.Available(SkuA));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-2)]
        public void When_receiving_an_invalid_quantity(int quantity)
        {
            var stock = new Stock([(SkuA, 4)]);

            Assert.Throws<ArgumentException>(() => stock.Receive(SkuA, quantity));

            Assert.Equal(4, stock.Available(SkuA));
        }

        [Fact]
        public void When_the_level_was_never_received()
        {
            var stock = new Stock([]);

            var failure = Assert.Throws<InsufficientStockException>(
                () => stock.Reserve(SkuA, 1));

            Assert.Contains("available 0", failure.Message);
        }

        [Fact]
        public void When_the_refusal_leaves_another_skus_level_untouched()
        {
            var stock = new Stock([(SkuA, 3), (SkuB, 9)]);

            Assert.Throws<InsufficientStockException>(() => stock.Reserve(SkuB, 10));

            Assert.Equal(3, stock.Available(SkuA));
            Assert.Equal(9, stock.Available(SkuB));
        }

        [Fact]
        public void When_the_refusal_follows_earlier_reserves()
        {
            var stock = new Stock([(SkuA, 7)]);

            stock.Reserve(SkuA, 5);

            var failure = Assert.Throws<InsufficientStockException>(
                () => stock.Reserve(SkuA, 4));

            Assert.Contains("requested 4", failure.Message);
            Assert.Contains("available 2", failure.Message);
            Assert.Equal(2, stock.Available(SkuA));
        }
    }
}
