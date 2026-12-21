namespace Catalog;

public sealed record ProductRow
{
    public required string Sku { get; init; }

    public required decimal Price { get; init; }
}

// Port de sortie : l'implémentation réelle lit la table Products
// créée par les migrations numérotées (migrations/).
public interface IProductStore
{
    IReadOnlyList<ProductRow> All();
}

public sealed class CatalogService
{
    private readonly IProductStore _store;

    public CatalogService(IProductStore store) => _store = store;

    public IReadOnlyList<ProductRow> ListForDisplay() => _store.All();
}
