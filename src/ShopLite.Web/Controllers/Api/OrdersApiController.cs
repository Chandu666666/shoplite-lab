using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Web.Data;
using ShopLite.Web.Services;

namespace ShopLite.Web.Controllers.Api;

[ApiController]
[Route("api/orders")]
public class OrdersApiController(ShopLiteDbContext db) : ControllerBase
{
    private readonly ShopLiteDbContext _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rows = await _db.Orders.Include(x => x.Lines).AsNoTracking().ToListAsync();
        var result = rows.Select(order => new
        {
            order.Id,
            customerName = order.CustomerName,
            order.Status,
            order.Total,
            lineCount = order.Lines.Count
        });
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _db.Orders.Include(x => x.Lines).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (order == null) return NotFound();
        return Ok(new { order.Id, order.CustomerName, order.Status, order.Total, order.Lines });
    }

    [HttpPost("{id:int}/checkout")]
    public async Task<IActionResult> Checkout(int id, [FromQuery] string? code)
    {
        var order = await _db.Orders.Include(x => x.Lines).FirstOrDefaultAsync(x => x.Id == id);
        if (order == null) return NotFound();
        if (order.Status == 3) return BadRequest(new { message = "Order is closed." });

        decimal subtotal = 0;
        foreach (var line in order.Lines) subtotal += line.UnitPrice * line.Quantity;
        var discount = code == "SAVE10" && subtotal > 100 ? subtotal * 0.10m : 0;
        order.Total = (subtotal - discount) * 1.08m;
        order.Status = 2;
        await _db.SaveChangesAsync();
        var mailer = new SmtpMailer("smtp.example.test");
        await mailer.SendAsync(order.CustomerEmail, $"Order {order.Id} total: {order.Total:C}");
        return Ok(new { order.Id, order.Total, order.Status });
    }
}
