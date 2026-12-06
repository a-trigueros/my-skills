namespace Catalog.Api.Domain;

public sealed class ProductImportService : IProductImportService
{
    public ProductImportResult Import(IReadOnlyList<ProductLine> lines, bool allowPartial)
    {
        var imported = 0;
        var skipped = 0;

        for (var i = 0; i < lines.Count; i++)
        {
            if (IsValid(lines[i]))
            {
                imported++;
                continue;
            }

            if (!allowPartial)
                throw new ArgumentException($"Product line {i} is invalid.");

            skipped++;
        }

        return new ProductImportResult(imported, skipped);
    }

    private static bool IsValid(ProductLine line)
    {
        return !string.IsNullOrWhiteSpace(line.Name) && line.Price >= 0;
    }
}
