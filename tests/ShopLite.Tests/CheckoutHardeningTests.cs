using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShopLite.Web.Data;
using ShopLite.Web.Services;

namespace ShopLite.Tests;

public class OfflineMailFactory : ShopLiteFactory
{
    protected override void ConfigureWebHost(
        IWebHostBuilder b)
    {
        base.ConfigureWebHost(b);
        b.ConfigureServices(
            s => s.AddSingleton<IMailer, ThrowingMailer>());
    }
}

public class CheckoutRulesTests(MailerFactory factory)
    : IClassFixture<MailerFactory>
{
    private readonly HttpClient _client = factory.NewClient();

    [Fact]
    public async Task PaidOrder_IsRejectedAndMailedOnce()
    {
        await ShopLiteFactory.PostCheckout(_client, 1, "SAVE10");
        var r = await ShopLiteFactory.PostCheckout(
            _client, 1, "SAVE10");
        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
        Assert.Single(factory.Mailer.Recipients);
    }

    [Fact]
    public async Task OrderWithoutLines_IsRejected()
    {
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<ShopLiteDbContext>();
            var order = db.Orders.Include(o => o.Lines)
                .Single(o => o.Id == 3);
            db.RemoveRange(order.Lines);
            db.SaveChanges();
        }
        var r = await ShopLiteFactory.PostCheckout(
            _client, 3, "");
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
    }
}

public class MailFailureTests(OfflineMailFactory factory)
    : IClassFixture<OfflineMailFactory>
{
    [Fact]
    public async Task MailFailure_StillCompletesCheckout()
    {
        var r = await ShopLiteFactory.PostCheckout(
            factory.NewClient(), 1, "SAVE10");
        Assert.Equal(HttpStatusCode.Redirect, r.StatusCode);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider
            .GetRequiredService<ShopLiteDbContext>();
        Assert.Equal(2, db.Orders.Single(o => o.Id == 1).Status);
    }
}
