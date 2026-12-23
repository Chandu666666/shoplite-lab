using ShopLite.Web.Data;

namespace ShopLite.Web.Services;

public enum CheckoutOutcome
{
    Completed, NotFound, Closed,
    AlreadyPaid, Empty, InvalidCode
}

public interface IOrderService
{
    Task<CheckoutOutcome> CheckoutAsync(int id, string code);
}

public class OrderService : IOrderService
{
    private const int PaidStatus = 2;
    private const int ClosedStatus = 3;
    private const int MaxCodeLength = 20;
    private readonly ShopLiteDbContext _db;
    private readonly IOrderPricing _pricing;
    private readonly IMailer _mailer;
    private readonly ILogger<OrderService> _logger;

    public OrderService(ShopLiteDbContext db,
        IOrderPricing pricing, IMailer mailer,
        ILogger<OrderService> logger)
    {
        _db = db;
        _pricing = pricing;
        _mailer = mailer;
        _logger = logger;
    }

    public async Task<CheckoutOutcome> CheckoutAsync(
        int id, string code)
    {
        if (code != null && code.Length > MaxCodeLength)
            return CheckoutOutcome.InvalidCode;

        var order = await _db.FindWithLinesAsync(id);
        if (order == null) return CheckoutOutcome.NotFound;
        if (order.Status == ClosedStatus)
            return CheckoutOutcome.Closed;
        if (order.Status == PaidStatus)
            return CheckoutOutcome.AlreadyPaid;
        if (order.Lines.Count == 0)
            return CheckoutOutcome.Empty;

        decimal subtotal = _pricing.Subtotal(order);
        decimal discount = _pricing.Discount(
            subtotal, code, order.Lines.Count);
        order.Total = _pricing.TotalWithTax(
            subtotal, discount);
        order.Status = PaidStatus;
        await _db.SaveChangesAsync();

        try
        {
            await _mailer.SendAsync(order.CustomerEmail,
                $"Order {order.Id} total: {order.Total:C}");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "Receipt email failed for order {OrderId}",
                order.Id);
        }

        return CheckoutOutcome.Completed;
    }
}
