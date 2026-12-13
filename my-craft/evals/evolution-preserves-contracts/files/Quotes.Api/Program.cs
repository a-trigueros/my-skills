using Quotes;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var repository = new InMemoryQuoteRepository();

app.MapPost("/api/quotes", (CreateQuoteRequest request) =>
{
    var quote = new Quote(request.ClientCode, request.Amount);
    repository.Add(quote);

    return Results.Created(
        $"/api/quotes/{quote.Id}",
        new QuoteCreatedResponse(quote.Id, request.ClientCode, request.Amount,
            quote.Status.ToString().ToLowerInvariant()));
});

app.Run();

public record CreateQuoteRequest(string ClientCode, decimal Amount);

public record QuoteCreatedResponse(Guid QuoteId, string ClientCode, decimal Amount, string Status);

// Point d'entrée visible de WebApplicationFactory.
public partial class Program { }
