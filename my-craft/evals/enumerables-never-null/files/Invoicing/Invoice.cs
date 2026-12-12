namespace Invoicing;

public class Invoice
{
    public Invoice(string supplierNumber, DateOnly issuedOn, List<InvoiceLine>? lines)
    {
        SupplierNumber = supplierNumber;
        IssuedOn = issuedOn;
        Lines = lines;
    }

    public string SupplierNumber { get; }

    public DateOnly IssuedOn { get; }

    // Null when the supplier feed carries no detail rows (settlement invoices).
    public List<InvoiceLine>? Lines { get; }

    public decimal TotalAmount => Lines?.Sum(l => l.LineAmount) ?? 0m;
}

public sealed record InvoiceLine(string ArticleNumber, int Quantity, decimal UnitPrice)
{
    public decimal LineAmount => Quantity * UnitPrice;
}
