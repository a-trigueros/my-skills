namespace Shop.UnitTests;

public class CartShould
{
    [Fact]
    public void Adds_a_line_to_the_cart()
    {
        var cart = new Cart();

        cart.Add("A-1", 2, 9.99m);

        Assert.Single(cart.Lines);
        Assert.Equal(2, cart.Lines[0].Quantity);
    }

    public class Fail
    {
        [Fact]
        public void When_the_quantity_is_not_positive()
        {
            var cart = new Cart();

            Assert.Throws<ArgumentException>(() => cart.Add("A-1", 0, 9.99m));
        }
    }
}
