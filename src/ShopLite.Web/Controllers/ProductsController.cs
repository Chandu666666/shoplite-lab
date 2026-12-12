using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Web.Data;

namespace ShopLite.Web.Controllers;

public class ProductsController(ShopLiteDbContext db) : Controller
{
    // Practice file: inspect this controller on the s1-practice branch.
    public async Task<IActionResult> Index(string? category)
    {
        var products = await db.Products.AsNoTracking().ToListAsync();
        if (!string.IsNullOrWhiteSpace(category))
            products = products.Where(p => p.Category == category).ToList();
        return Json(products);
    }

    public async Task<IActionResult> Featured()
    {
        var products = await db.Products.AsNoTracking().Where(p => p.Stock > 10 && p.Price < 100).ToListAsync();
        return Json(products);
    }
}
