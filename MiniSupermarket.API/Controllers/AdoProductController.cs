using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/ado-products")]
[Authorize]
public class AdoProductController(IConfiguration configuration) : ControllerBase
{
    private const string ProductColumns = "ProductId, Barcode, ProductName, Price, StockQuantity";

    [HttpGet("pos-catalog")]
    [Authorize(Roles = "Admin,Cashier")]
    public async Task<IActionResult> GetPosCatalog(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        await using var command = new SqlCommand($"SELECT {ProductColumns} FROM dbo.Products ORDER BY ProductName, ProductId", connection);
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var products = new List<ProductLookupDto>();
        while (await reader.ReadAsync(cancellationToken)) products.Add(ReadProduct(reader));
        return Ok(products);
    }

    [HttpGet("barcode/{barcode}")]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public async Task<IActionResult> GetByBarcode(string barcode, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(barcode) || barcode.Trim().Length > 50)
            return BadRequest(new { message = "Mã vạch phải có từ 1 đến 50 ký tự." });

        await using var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        await using var command = new SqlCommand($"SELECT {ProductColumns} FROM dbo.Products WHERE Barcode = @Barcode", connection);
        command.Parameters.Add("@Barcode", SqlDbType.NVarChar, 50).Value = barcode.Trim();
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            return NotFound(new { message = "Không tìm thấy sản phẩm theo mã vạch." });

        return Ok(ReadProduct(reader));
    }

    [HttpGet("disconnected-cache")]
    [Authorize(Roles = "Admin,Warehouse")]
    public IActionResult GetDisconnectedSnapshot()
    {
        using var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        using var command = new SqlCommand($"SELECT {ProductColumns} FROM dbo.Products ORDER BY ProductId", connection);
        using var adapter = new SqlDataAdapter(command);
        using var table = new DataTable("Products");
        adapter.Fill(table);

        var products = new List<ProductLookupDto>();
        foreach (DataRow row in table.Rows)
        {
            products.Add(new ProductLookupDto(
                row.Field<int>("ProductId"), row.Field<string>("Barcode")!, row.Field<string>("ProductName")!,
                row.Field<decimal>("Price"), row.Field<int>("StockQuantity")));
        }
        return Ok(new { totalLoaded = products.Count, cachedAt = DateTimeOffset.Now, data = products });
    }

    [HttpGet("filter-stock")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> FilterStock([FromQuery] int? minStock, CancellationToken cancellationToken)
    {
        if (minStock is null || minStock < 0)
            return BadRequest(new { message = "minStock phải là số nguyên không âm." });

        await using var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        await using var command = new SqlCommand($"SELECT {ProductColumns} FROM dbo.Products WHERE StockQuantity <= @MinStock ORDER BY ProductId", connection);
        command.Parameters.Add("@MinStock", SqlDbType.Int).Value = minStock.Value;
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var products = new List<ProductLookupDto>();
        while (await reader.ReadAsync(cancellationToken)) products.Add(ReadProduct(reader));
        return Ok(products);
    }

    [HttpGet("count-by-category")]
    [Authorize(Roles = "Admin,Warehouse")]
    public IActionResult CountByCategory()
    {
        using var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        using var command = new SqlCommand("SELECT CategoryId, COUNT(*) AS Total FROM dbo.Products GROUP BY CategoryId ORDER BY CategoryId", connection);
        using var adapter = new SqlDataAdapter(command);
        using var table = new DataTable("ProductCounts");
        adapter.Fill(table);

        var counts = new List<CategoryProductCountDto>();
        foreach (DataRow row in table.Rows)
            counts.Add(new CategoryProductCountDto(row.Field<int>("CategoryId"), row.Field<int>("Total")));
        return Ok(counts);
    }

    private static ProductLookupDto ReadProduct(SqlDataReader reader) => new(
        reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetDecimal(3), reader.GetInt32(4));
}

public sealed record ProductLookupDto(int ProductId, string Barcode, string ProductName, decimal Price, int StockQuantity);
public sealed record CategoryProductCountDto(int CategoryId, int Total);
