using System.Net;
using System.Text.Json;

namespace ShopLite.Tests;

public class OrdersCharacterizationTests
    : IClassFixture<ShopLiteFactory>
{
    private readonly HttpClient _client;

    public OrdersCharacterizationTests(ShopLiteFactory f)
    {
        _client = f.NewClient();
    }

    [Fact]
    public async Task Details_ExistingOrder_Returns200()
    {
        var r = await _client.GetAsync("/Orders/Details/1");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
    }

    [Fact]
    public async Task Details_MissingOrder_Returns404()
    {
        var r = await _client.GetAsync("/Orders/Details/99");
        Assert.Equal(HttpStatusCode.NotFound, r.StatusCode);
    }

    [Fact]
    public async Task Checkout_Closed_Returns400()
    {
        var r = await ShopLiteFactory.PostCheckout(
            _client, 2, "");
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Equal("Closed",
            await r.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task OrdersApi_ReturnsFourJsonKeys()
    {
        var r = await _client.GetAsync("/api/orders");
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);

        var json = await r.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var first = doc.RootElement[0];
        foreach (var key in new[]
            { "id", "customerName", "status", "total" })
            Assert.True(first.TryGetProperty(key, out _));
    }
}
