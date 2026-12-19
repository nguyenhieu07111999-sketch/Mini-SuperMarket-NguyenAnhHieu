using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> GetAll() => Ok(await db.Products.AsNoTracking()
        .Include(p => p.Category).OrderBy(p => p.ProductId).ToListAsync());

    [HttpGet("barcode/{barcode}")]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public async Task<IActionResult> GetByBarcode(string barcode)
    {
        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Barcode == barcode);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Create(Product product)
    {
        var error = await ValidateProduct(product, 0);
        if (error is not null) return error;
        product.ProductId = 0;
        product.Category = null;
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return StatusCode(201, product);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Update(int id, Product input)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        var error = await ValidateProduct(input, id);
        if (error is not null) return error;
        product.Barcode = input.Barcode.Trim();
        product.ProductName = input.ProductName.Trim();
        product.Price = input.Price;
        product.StockQuantity = input.StockQuantity;
        product.CategoryId = input.CategoryId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await db.Products.FindAsync(id);
        if (product is null) return NotFound();
        if (await db.OrderDetails.AnyAsync(d => d.ProductId == id))
            return Conflict(new { message = "Sản phẩm đã có trong hóa đơn." });
        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<IActionResult?> ValidateProduct(Product product, int id)
    {
        if (string.IsNullOrWhiteSpace(product.Barcode) || string.IsNullOrWhiteSpace(product.ProductName) || product.Price <= 0 || product.StockQuantity < 0)
            return BadRequest(new { message = "Kiểm tra mã vạch, tên, giá và tồn kho." });
        product.Barcode = product.Barcode.Trim();
        product.ProductName = product.ProductName.Trim();
        if (!await db.Categories.AnyAsync(c => c.CategoryId == product.CategoryId)) return BadRequest(new { message = "Danh mục không tồn tại." });
        if (await db.Products.AnyAsync(p => p.Barcode == product.Barcode && p.ProductId != id)) return Conflict(new { message = "Mã vạch đã tồn tại." });
        return null;
    }
}
