using Microsoft.EntityFrameworkCore;
using ShopLite.Web.Models;

namespace ShopLite.Web.Data;

public static class OrderQueries
{
    public static Task<Order?> FindWithLinesAsync(
        this ShopLiteDbContext db, int id)
    {
        return db.Orders
            .Include(o => o.Lines)
            .FirstOrDefaultAsync(o => o.Id == id);
    }
}
