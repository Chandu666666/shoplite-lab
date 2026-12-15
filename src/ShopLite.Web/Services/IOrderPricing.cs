using ShopLite.Web.Models;

namespace ShopLite.Web.Services
{
    public interface IOrderPricing
    {
        decimal Discount(decimal subtotal, string code, int lineCount);
        decimal Subtotal(Order order);
        decimal TotalWithTax(decimal subtotal, decimal discount);
    }
}