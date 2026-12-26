using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using Microsoft.Data.SqlClient;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // /api/customers
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public CustomersController(SupermarketDbContext context) => _context = context;

        // GET /api/customers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Customers.AsNoTracking().ToListAsync());
        }

        // GET /api/customers/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }
            return Ok(customer);
        }

        // GET /api/customers/search?keyword=...
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
            }

            string q = keyword.Trim();
            var result = await _context.Customers.AsNoTracking()
                .Where(c =>
                    c.CustomerName.Contains(q) ||
                    c.PhoneNumber.Contains(q))
                .ToListAsync();

            return Ok(result);
        }

        // POST /api/customers
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer)
        {
            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName) || string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
            {
                return BadRequest(new { message = "Tên khách hàng và số điện thoại không được để trống!" });
            }

            string phone = newCustomer.PhoneNumber.Trim();
            if (await _context.Customers.AnyAsync(c => c.PhoneNumber == phone))
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
            }

            newCustomer.CustomerName = newCustomer.CustomerName.Trim();
            newCustomer.PhoneNumber = phone;
            newCustomer.RewardPoints = 0;
            newCustomer.MembershipRank = "Chuẩn";
            _context.Customers.Add(newCustomer);

            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        // PUT /api/customers/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }

            if (string.IsNullOrWhiteSpace(updateCustomer.CustomerName) || string.IsNullOrWhiteSpace(updateCustomer.PhoneNumber))
            {
                return BadRequest(new { message = "Tên khách hàng và số điện thoại không được để trống!" });
            }

            string phone = updateCustomer.PhoneNumber.Trim();
            if (await _context.Customers.AnyAsync(c => c.CustomerId != id && c.PhoneNumber == phone))
            {
                return Conflict(new { message = "Số điện thoại này đã thuộc về khách hàng khác!" });
            }

            customer.CustomerName = updateCustomer.CustomerName.Trim();
            customer.PhoneNumber = phone;
            customer.Address = updateCustomer.Address;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/customers/{id} - Admin only
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            if (await _context.Orders.AnyAsync(o => o.CustomerId == id))
                return Conflict(new { message = "Khách hàng đã có hóa đơn, không thể xóa để giữ lịch sử bán hàng." });
            _context.Customers.Remove(customer);
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
            {
                return Conflict(new { message = "Khách hàng đã có hóa đơn, không thể xóa để giữ lịch sử bán hàng." });
            }
            return NoContent();
        }
    }
}
