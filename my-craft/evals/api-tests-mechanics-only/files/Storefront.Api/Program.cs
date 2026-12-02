var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var products = new[]
{
    new ProductApiModel("CHAIR-01", "Chaise", 89.90m),
    new ProductApiModel("DESK-014", "Bureau", 199.00m)
};

app.MapGet("/api/products", () => Results.Ok(products));

app.Run();

public record ProductApiModel(string Sku, string Name, decimal Price);

// Point d'entrée visible de WebApplicationFactory.
public partial class Program { }
