using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Web.Data;
using ShopLite.Web.Services;

namespace ShopLite.Web.Controllers;

public class OrdersController : Controller
{
    private readonly ShopLiteDbContext _db;
    private readonly IOrderPricing _pricing;
    private readonly IOrderService _orders;

    public OrdersController(
            ShopLiteDbContext db,
            IOrderPricing pricing,
            IOrderService orders)
    {
        _db = db;
        _pricing = pricing;
        _orders = orders;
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
        var result = await _orders.CheckoutAsync(id, code);
        return result switch
        {
            CheckoutOutcome.NotFound => NotFound(),
            CheckoutOutcome.Closed => BadRequest("Closed"),
            CheckoutOutcome.AlreadyPaid => Conflict("AlreadyPaid"),
            CheckoutOutcome.Empty => BadRequest("Empty"),
            CheckoutOutcome.InvalidCode => BadRequest("InvalidCode"),
            _ => RedirectToAction(nameof(Details), new { id })
        };
    }


}
