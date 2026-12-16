using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ShopLite.Web.Data;
using ShopLite.Web.Services;

namespace ShopLite.Tests;

public class FakeMailer : IMailer
{
    public List<string> Recipients { get; } = new();

    public Task SendAsync(string to, string body)
    {
        Recipients.Add(to);
        return Task.CompletedTask;
    }
}

public class MailerFactory : ShopLiteFactory
{
    public FakeMailer Mailer { get; } = new();

    protected override void ConfigureWebHost(
        IWebHostBuilder b)
    {
        base.ConfigureWebHost(b);
        b.ConfigureServices(
            s => s.AddSingleton<IMailer>(Mailer));
    }
}

public class CheckoutTests : IClassFixture<MailerFactory>
{
    private readonly MailerFactory _factory;
    private readonly HttpClient _client;

    public CheckoutTests(MailerFactory factory)
    {
        _factory = factory;
        _client = factory.NewClient();
    }

    [Fact]
    public async Task Save10_RedirectsSavesTotalAndSendsMail()
    {
        var r = await ShopLiteFactory.PostCheckout(
            _client, 1, "SAVE10");

        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        Assert.Equal("/Orders/Details/1",
            r.Headers.Location?.ToString());
        Assert.Contains("ava@example.com",
            _factory.Mailer.Recipients);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider
            .GetRequiredService<ShopLiteDbContext>();
        Assert.Equal(106.92m,
            db.Orders.Single(o => o.Id == 1).Total);
    }

    [Fact]
    public async Task ClosedOrder_SendsNoMail()
    {
        var r = await ShopLiteFactory.PostCheckout(
            _client, 2, "SAVE10");

        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.DoesNotContain("ben@example.com",
            _factory.Mailer.Recipients);
    }
}
