using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Web.Data;
using ShopLite.Web.Services;

namespace ShopLite.Web.Controllers;

public class OrdersController : Controller
{
    private readonly ShopLiteDbContext _db;
    private readonly IOrderPricing _pricing;

    public OrdersController(
        ShopLiteDbContext db, IOrderPricing pricing)
    {
        _db = db;
        _pricing = pricing;
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _db.FindWithLinesAsync(id);
        if (order == null) return NotFound();

        decimal subtotal = _pricing.Subtotal(order);
        ViewBag.Total = _pricing.TotalWithTax(subtotal, 0);
        return Json(new
        {
            order.Id,
            order.CustomerName,
            order.Status,
            Subtotal = subtotal,
            Total = ViewBag.Total
        });
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(
        int id, string code)
    {
        var order = await _db.FindWithLinesAsync(id);
        if (order == null) return NotFound();
        if (order.Status == 3) return BadRequest("Closed");

        decimal subtotal = _pricing.Subtotal(order);
        decimal discountAmount = _pricing.Discount(
            subtotal, code, order.Lines.Count);

        order.Total = _pricing.TotalWithTax(
            subtotal, discountAmount);
        order.Status = 2;
        await _db.SaveChangesAsync();

        var mailer = new SmtpMailer("smtp.example.com");
        await mailer.SendAsync(order.CustomerEmail,
            $"Order {order.Id} total: {order.Total:C}");
        return RedirectToAction(nameof(Details), new { id });
    }
}
