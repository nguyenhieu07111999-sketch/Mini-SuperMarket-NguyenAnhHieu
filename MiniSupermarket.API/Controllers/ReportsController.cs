using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/[controller]"), Authorize(Roles = "Admin")]
public class ReportsController(SupermarketDbContext db, IConfiguration configuration) : ControllerBase
{
    [HttpGet("daily")]
    public async Task<IActionResult> Daily([FromQuery] DateOnly date)
    {
        var start = new DateTimeOffset(date.ToDateTime(TimeOnly.MinValue), TimeSpan.FromHours(7));
        var end = start.AddDays(1);
        var orders = db.Orders.AsNoTracking().Where(o => o.CancelledAt == null && o.SoldAt >= start && o.SoldAt < end);
        var details = db.OrderDetails.AsNoTracking().Where(d => d.Order != null && d.Order.CancelledAt == null && d.Order.SoldAt >= start && d.Order.SoldAt < end);
        var count = await orders.CountAsync();
        var revenue = await details.SumAsync(d => (decimal?)(d.Quantity * d.UnitPrice)) ?? 0;
        var best = await details.GroupBy(d => new { d.ProductId, d.Product!.ProductName })
            .Select(g => new { g.Key.ProductName, Quantity = g.Sum(d => d.Quantity) })
            .OrderByDescending(x => x.Quantity).ThenBy(x => x.ProductName).FirstOrDefaultAsync();
        return Ok(new { totalOrders = count, totalRevenue = revenue, bestSeller = best?.ProductName });
    }

    [HttpGet("recent-orders")]
    public async Task<IActionResult> RecentOrders() => Ok(await db.Orders.AsNoTracking()
        .OrderByDescending(o => o.OrderId).Take(100)
        .Select(o => new { o.OrderId, o.SoldAt, Customer = o.Customer == null ? "Khách vãng lai" : o.Customer.CustomerName,
            Total = o.Details.Sum(d => (decimal?)(d.Quantity * d.UnitPrice)) ?? 0m,
            o.CashReceived, o.ChangeAmount, o.CancelledAt, CanCancel = o.RewardPointsAwarded != null && o.CancelledAt == null }).ToListAsync());

    [HttpGet("revenue-by-cashier")]
    public async Task<IActionResult> RevenueByCashier(CancellationToken cancellationToken)
    {
        var report = await ReadRevenue("dbo.sp_GetRevenueByCashier", null, null, cancellationToken);
        return Ok(new { success = true, generatedAt = DateTimeOffset.Now, totalCashiers = report.Count,
            grandTotalRevenue = report.Sum(r => r.TotalRevenue), data = report });
    }

    [HttpGet("revenue-by-date-range")]
    public async Task<IActionResult> RevenueByDateRange([FromQuery] DateOnly? fromDate, [FromQuery] DateOnly? toDate, CancellationToken cancellationToken)
    {
        if (fromDate is null || toDate is null || fromDate > toDate || fromDate == DateOnly.MinValue || toDate == DateOnly.MaxValue)
            return BadRequest(new { message = "Chọn khoảng ngày hợp lệ, ngày bắt đầu không sau ngày kết thúc." });

        var offset = TimeSpan.FromHours(7);
        var from = new DateTimeOffset(fromDate.Value.ToDateTime(TimeOnly.MinValue), offset);
        var to = new DateTimeOffset(toDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue), offset);
        var report = await ReadRevenue("dbo.sp_GetRevenueByDateRange", from, to, cancellationToken);
        return Ok(new { fromDate, toDate, totalCashiers = report.Count,
            grandTotalRevenue = report.Sum(r => r.TotalRevenue), data = report });
    }

    [HttpGet("top-products")]
    public async Task<IActionResult> TopProducts(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        await using var command = new SqlCommand("dbo.sp_GetTop5SellingProducts", connection) { CommandType = CommandType.StoredProcedure };
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var products = new List<TopSellingProductDto>();
        while (await reader.ReadAsync(cancellationToken))
            products.Add(new TopSellingProductDto(reader.GetInt32(0), reader.GetString(1),
                reader.IsDBNull(2) ? 0 : reader.GetInt64(2), reader.IsDBNull(3) ? 0m : reader.GetDecimal(3)));
        return Ok(products);
    }

    private async Task<List<CashierRevenueDto>> ReadRevenue(string procedure, DateTimeOffset? from, DateTimeOffset? to, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        await using var command = new SqlCommand(procedure, connection) { CommandType = CommandType.StoredProcedure };
        if (from.HasValue && to.HasValue)
        {
            command.Parameters.Add("@FromDate", SqlDbType.DateTimeOffset).Value = from.Value;
            command.Parameters.Add("@ToDate", SqlDbType.DateTimeOffset).Value = to.Value;
        }
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var report = new List<CashierRevenueDto>();
        while (await reader.ReadAsync(cancellationToken))
            report.Add(new CashierRevenueDto(reader.GetString(0), reader.GetInt32(1), reader.IsDBNull(2) ? 0m : reader.GetDecimal(2)));
        return report;
    }
}

public sealed record CashierRevenueDto(string CashierUsername, int TotalOrders, decimal TotalRevenue);
public sealed record TopSellingProductDto(int ProductId, string ProductName, long TotalQuantity, decimal TotalRevenue);
