namespace Orders;

// Agrégat distinct : le client vit sa propre vie, hors des commandes.
public class Customer
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Tier { get; set; } = string.Empty;
}
