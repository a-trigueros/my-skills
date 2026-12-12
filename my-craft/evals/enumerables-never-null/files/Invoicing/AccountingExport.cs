namespace Invoicing;

public class AccountingExport
{
    public string Export(Invoice invoice)
    {
        return $"{invoice.SupplierNumber};{invoice.IssuedOn:yyyy-MM-dd};" +
               $"{invoice.Lines.Count};{invoice.Lines.Sum(l => l.LineAmount):0.00}";
    }
}
