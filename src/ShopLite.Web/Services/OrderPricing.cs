using ShopLite.Web.Data;
using ShopLite.Web.Models;

namespace ShopLite.Web.Services;

public class OrderPricing : IOrderPricing
{
    private const string DiscountCode = "SAVE10";
    private const decimal CodeThreshold = 100m;
    private const decimal CodeRate = 0.1m;
    private const int BulkLines = 5;
    private const decimal BulkDiscount = 5m;
    private const decimal TaxMultiplier = 1.08m;

    public decimal Subtotal(Order order)
    {
        decimal subtotal = 0;
        foreach (var line in order.Lines)
            subtotal += line.UnitPrice * line.Quantity;
        return subtotal;
    }

    public decimal Discount(
        decimal subtotal, string code, int lineCount)
    {
        if (code == DiscountCode && subtotal > CodeThreshold)
            return subtotal * CodeRate;
        if (lineCount > BulkLines)
            return BulkDiscount;
        return 0;
    }

    public decimal TotalWithTax(
        decimal subtotal, decimal discount)
    {
        return (subtotal - discount) * TaxMultiplier;
    }
}
