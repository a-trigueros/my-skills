namespace Products.Api.Domain;

public sealed class ProductService : IProductService
{
    private readonly Dictionary<int, ProductResponse> _products = new()
    {
        [1] = new ProductResponse(1, "Mechanical keyboard", 129.90m),
        [2] = new ProductResponse(2, "USB-C dock", 89.00m),
        [3] = new ProductResponse(3, "27-inch monitor", 349.00m),
    };

    public IReadOnlyList<ProductResponse> List() => _products.Values.OrderBy(p => p.Id).ToList();

    public ProductResponse Create(CreateProductRequest request)
    {
        var id = _products.Count == 0 ? 1 : _products.Keys.Max() + 1;
        var product = new ProductResponse(id, request.Name, request.Price);
        _products[id] = product;
        return product;
    }
}
