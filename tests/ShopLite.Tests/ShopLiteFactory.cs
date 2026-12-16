using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using ShopLite.Web.Data;
using ShopLite.Web.Models;

namespace ShopLite.Tests;

public class ShopLiteFactory : WebApplicationFactory<Program>
{
    private readonly string _name = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(
        IWebHostBuilder b)
    {
        b.ConfigureServices(s =>
        {
            s.RemoveAll<DbContextOptions<ShopLiteDbContext>>();
            s.RemoveAll<DbContextOptions>();
            s.RemoveAll<
                IDbContextOptionsConfiguration<ShopLiteDbContext>>();

            s.AddDbContext<ShopLiteDbContext>(
                o => o.UseInMemoryDatabase(_name));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider
            .GetRequiredService<ShopLiteDbContext>();
        db.Orders.AddRange(
            NewOrder(1, "ava@example.com", 1, 60m, 50m),
            NewOrder(2, "ben@example.com", 3, 20m),
            NewOrder(3, "cara@example.com", 1,
                10m, 10m, 10m, 10m, 10m, 10m));
        db.SaveChanges();
        return host;
    }

    public HttpClient NewClient()
    {
        var o = new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost")
        };
        return CreateClient(o);
    }

    public static Task<HttpResponseMessage> PostCheckout(
        HttpClient client, int id, string code)
    {
        var form = new Dictionary<string, string>
        {
            ["id"] = id.ToString(),
            ["code"] = code
        };
        return client.PostAsync("/Orders/Checkout",
            new FormUrlEncodedContent(form));
    }

    private static Order NewOrder(
        int id, string email, int status,
        params decimal[] prices)
    {
        return new Order
        {
            Id = id,
            CustomerName = "Customer " + id,
            CustomerEmail = email,
            Status = status,
            Lines = prices.Select(p => new OrderLine
            { UnitPrice = p, Quantity = 1 }).ToList()
        };
    }
}
