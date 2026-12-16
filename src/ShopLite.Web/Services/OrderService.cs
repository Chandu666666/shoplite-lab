using ShopLite.Web.Data;

namespace ShopLite.Web.Services;

public enum CheckoutOutcome
{
    Completed,
    NotFound,
    Closed
}

public interface IOrderService
{
    Task<CheckoutOutcome> CheckoutAsync(int id, string code);
}

public class OrderService : IOrderService
{
    private const int PaidStatus = 2;
    private const int ClosedStatus = 3;

    private readonly ShopLiteDbContext _db;
    private readonly IOrderPricing _pricing;
    private readonly IMailer _mailer;

    public OrderService(
        ShopLiteDbContext db,
        IOrderPricing pricing,
        IMailer mailer)
    {
        _db = db;
        _pricing = pricing;
        _mailer = mailer;
    }

    public async Task<CheckoutOutcome> CheckoutAsync(
        int id, string code)
    {
        var order = await _db.FindWithLinesAsync(id);
        if (order == null) return CheckoutOutcome.NotFound;
        if (order.Status == ClosedStatus)
            return CheckoutOutcome.Closed;

        decimal subtotal = _pricing.Subtotal(order);
        decimal discount = _pricing.Discount(
            subtotal, code, order.Lines.Count);

        order.Total = _pricing.TotalWithTax(
            subtotal, discount);
        order.Status = PaidStatus;
        await _db.SaveChangesAsync();

        await _mailer.SendAsync(order.CustomerEmail,
            $"Order {order.Id} total: {order.Total:C}");
        return CheckoutOutcome.Completed;
    }
}
