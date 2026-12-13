namespace Quotes;

public class InMemoryQuoteRepository
{
    private readonly List<Quote> _quotes = new();

    public void Add(Quote quote) => _quotes.Add(quote);

    public IReadOnlyList<Quote> QuotesForClient(string clientCode)
    {
        return _quotes.Where(q => q.ClientCode == clientCode).ToList();
    }
}
