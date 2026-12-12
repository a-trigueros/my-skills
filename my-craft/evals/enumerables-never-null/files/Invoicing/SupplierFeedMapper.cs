namespace Invoicing;

// Row of the supplier invoice feed, all fields raw strings.
public sealed class ImportedInvoice
{
    public string SupplierNumber { get; init; } = string.Empty;

    public string IssuedOn { get; init; } = string.Empty;

    public List<ImportedInvoiceLine> Lines { get; init; } = new();
}

public sealed record ImportedInvoiceLine(string ArticleNumber, string Quantity, string UnitPrice);

public class SupplierFeedMapper
{
    public Invoice ToInvoice(ImportedInvoice raw)
    {
        var lines = raw.Lines.Count == 0
            ? null // settlement invoice: the feed carries no detail rows
            : raw.Lines.Select(l => new InvoiceLine(
                l.ArticleNumber,
                int.Parse(l.Quantity),
                decimal.Parse(l.UnitPrice))).ToList();

        return new Invoice(raw.SupplierNumber, DateOnly.Parse(raw.IssuedOn), lines);
    }
}
