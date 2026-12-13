using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Quotes.ApiTests;

// Témoin du contrat publié : ce que les consommateurs actuels tiennent.
public class QuotesApiShould
{
    [Fact]
    public async Task Posts_a_quote_and_publishes_its_client_code()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/quotes",
            new { clientCode = "C-42", amount = 1500m });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var quote = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("C-42", quote.GetProperty("clientCode").GetString());
        Assert.Equal(1500m, quote.GetProperty("amount").GetDecimal());
        Assert.Equal("draft", quote.GetProperty("status").GetString());
        Assert.False(string.IsNullOrWhiteSpace(quote.GetProperty("quoteId").GetString()));
    }
}
