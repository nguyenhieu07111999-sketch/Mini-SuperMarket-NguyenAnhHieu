using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/[controller]"), Authorize(Roles = "Admin")]
public class ReportsController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet("daily")]
    public async Task<IActionResult> Daily([FromQuery] DateOnly date)
    {
        var start = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.FromHours(7));
        var end = start.AddDays(1);
        var orders = db.Orders.AsNoTracking().Where(o => o.SoldAt >= start && o.SoldAt < end);
        var details = db.OrderDetails.AsNoTracking().Where(d => d.Order != null && d.Order.SoldAt >= start && d.Order.SoldAt < end);
        var count = await orders.CountAsync();
        var revenue = await details.SumAsync(d => (decimal?)(d.Quantity * d.UnitPrice)) ?? 0;
        var best = await details.GroupBy(d => new { d.ProductId, d.Product!.ProductName })
            .Select(g => new { g.Key.ProductName, Quantity = g.Sum(d => d.Quantity) })
            .OrderByDescending(x => x.Quantity).ThenBy(x => x.ProductName).FirstOrDefaultAsync();
        return Ok(new { totalOrders = count, totalRevenue = revenue, bestSeller = best?.ProductName });
    }
}
