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
        decimal subtotal = 0;
        foreach (var line in order.Lines)
            subtotal += line.UnitPrice * line.Quantity;
        ViewBag.Total = subtotal + subtotal * 0.08m;
        return Json(new { order.Id, order.CustomerName, order.Status, Subtotal = subtotal, Total = ViewBag.Total });
    }

    // Intentional smells: long method, duplicate block, magic numbers, feature envy and tight coupling.
    [HttpPost]
    public async Task<IActionResult> Checkout(int id, string code)
    {
        var order = await _db.Orders.Include(o => o.Lines).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        if (order.Status == 3) return BadRequest("Closed");

        decimal subtotal = 0;
        foreach (var line in order.Lines)
            subtotal += line.UnitPrice * line.Quantity;

        decimal discount = 0;
        if (code == "SAVE10" && subtotal > 100)
            discount = subtotal * 0.1m;
        else if (order.Lines.Count > 5)
            discount = 5;

        order.Total = (subtotal - discount) * 1.08m;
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
