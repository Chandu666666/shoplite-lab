using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Web.Data;
using ShopLite.Web.Services;

namespace ShopLite.Web.Controllers;

public class OrdersController(ShopLiteDbContext db) : Controller
{
    private readonly ShopLiteDbContext _db = db;

    // Intentional smell: duplicate subtotal loop and feature envy.
    public async Task<IActionResult> Details(int id)
    {
        var order = await _db.Orders.Include(o => o.Lines).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        decimal subtotal = CalculateSubtotal(order);
        ViewBag.Total = subtotal + subtotal * 0.08m;
        return Json(new { order.Id, order.CustomerName, order.Status, Subtotal = subtotal, Total = ViewBag.Total });
    }

    private static decimal CalculateSubtotal(Models.Order order)
    {
        decimal subtotal = 0;
        foreach (var line in order.Lines)
            subtotal += line.UnitPrice * line.Quantity;
        return subtotal;
    }

    private static decimal CalculateDiscount(
        decimal subtotal, string code, int lineCount)
    {
        if (code == "SAVE10" && subtotal > 100)
            return subtotal * 0.1m;
        if (lineCount > 5)
            return 5;
        return 0;
    }


    // Intentional smells: long method, duplicate block, magic numbers, feature envy and tight coupling.
    [HttpPost]
    public async Task<IActionResult> Checkout(int id, string code)
    {
        var order = await _db.Orders.Include(o => o.Lines).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        if (order.Status == 3) return BadRequest("Closed");

        decimal subtotal = CalculateSubtotal(order);

        decimal discountAmount = CalculateDiscount(subtotal, code, order.Lines.Count);

        order.Total = (subtotal - discountAmount) * 1.08m;
        order.Status = 2;
        await _db.SaveChangesAsync();

        var mailer = new SmtpMailer("smtp.example.test");
        await mailer.SendAsync(order.CustomerEmail, $"Order {order.Id} total: {order.Total:C}");
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _db.Orders.AsNoTracking().ToListAsync();
        return Json(orders);
    }
}
