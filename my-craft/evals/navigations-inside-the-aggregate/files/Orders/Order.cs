namespace Orders;

// Agrégat Order : la commande et ses lignes — rien d'autre.
public class Order
{
    private readonly List<OrderLine> _lines = new();

    public Guid Id { get; set; }

    public Customer Customer { get; set; } = null!;

    public IReadOnlyList<OrderLine> Lines => _lines;

    public void AddLine(string product, int quantity, decimal unitPrice)
    {
        _lines.Add(new OrderLine { Product = product, Quantity = quantity, UnitPrice = unitPrice });
    }
}

public class OrderLine
{
    public Guid Id { get; set; }

    public string Product { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}
