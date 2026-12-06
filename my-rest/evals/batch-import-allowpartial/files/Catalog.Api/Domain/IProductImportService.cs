namespace Catalog.Api.Domain;

public interface IProductImportService
{
    ProductImportResult Import(IReadOnlyList<ProductLine> lines, bool allowPartial);
}
