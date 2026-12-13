namespace Quotes;

public enum QuoteStatus
{
    Draft,
    Submitted,
}

public sealed class Quote
{
    public Quote(string clientCode, decimal amount)
    {
        if (string.IsNullOrWhiteSpace(clientCode))
            throw new ArgumentException("Client code is required.", nameof(clientCode));
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive.", nameof(amount));

        Id = Guid.NewGuid();
        ClientCode = clientCode;
        Amount = amount;
    }

    public Guid Id { get; }

    public string ClientCode { get; }

    public decimal Amount { get; }

    public QuoteStatus Status { get; private set; }

    public void Submit() => Status = QuoteStatus.Submitted;
}
