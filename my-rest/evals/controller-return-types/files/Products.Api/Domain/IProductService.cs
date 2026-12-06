namespace Products.Api.Domain;

public interface IProductService
{
    IReadOnlyList<ProductResponse> List();
    ProductResponse Create(CreateProductRequest request);
}
