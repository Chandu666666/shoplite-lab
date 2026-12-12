using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopLite.Web.Data;

namespace ShopLite.Web.Controllers.Api;

[ApiController]
[Route("api/products")]
public class ProductsApiController(ShopLiteDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await db.Products.AsNoTracking().ToListAsync();
        return Ok(products);
    }
}
