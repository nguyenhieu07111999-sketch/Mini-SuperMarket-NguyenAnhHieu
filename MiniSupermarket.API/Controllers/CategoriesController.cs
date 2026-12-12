using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/categories
    [ApiController]
    [Authorize] // Bắt buộc phải có Token hợp lệ mới được truy cập
    public class CategoriesController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public CategoriesController(SupermarketDbContext context) => _context = context;

        // 1. READ: Lấy toàn bộ danh sách nhóm hàng
        // GET /api/categories
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // Trả về mã 200 OK kèm theo danh sách JSON
            return Ok(await _context.Categories.AsNoTracking().ToListAsync());
        }

        // 2. READ: Lấy chi tiết một nhóm hàng theo ID
        // GET /api/categories/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cat = await _context.Categories.FindAsync(id);

            if (cat == null)
            {
                // Trả về mã lỗi 404 nếu không tìm thấy ID
                return NotFound(new
                {
                    message = "Không tìm thấy nhóm hàng!"
                });
            }

            return Ok(cat);
        }

        // 3. SEARCH: Tìm kiếm nhóm hàng theo từ khóa
        // GET /api/categories/search?keyword=...
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập từ khóa!"
                });
            }

            // Tìm kiếm không phân biệt chữ hoa/thường
            var result = await _context.Categories.AsNoTracking()
                .Where(c => c.CategoryName.Contains(keyword))
                .ToListAsync();

            return Ok(result);
        }

        // 4. CREATE: Thêm mới nhóm hàng
        // POST /api/categories
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Category newCat)
        {
            if (string.IsNullOrWhiteSpace(newCat.CategoryName))
            {
                return BadRequest(new
                {
                    message = "Tên không được trống!"
                });
            }

            _context.Categories.Add(newCat);

            // Trả về mã 201 Created
            await _context.SaveChangesAsync();
            return CreatedAtAction(
                nameof(GetById),
                new { id = newCat.CategoryId },
                newCat
            );
        }

        // 5. UPDATE: Cập nhật thông tin nhóm hàng
        // PUT /api/categories/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category updateCat)
        {
            var cat = await _context.Categories.FindAsync(id);

            if (cat == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhóm hàng cần sửa!"
                });
            }

            if (string.IsNullOrWhiteSpace(updateCat.CategoryName))
            {
                return BadRequest(new
                {
                    message = "Tên không được trống!"
                });
            }

            // Cập nhật giá trị mới
            cat.CategoryName = updateCat.CategoryName;
            cat.Description = updateCat.Description;

            // Trả về mã 204 NoContent
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Xóa nhóm hàng theo ID
        // DELETE /api/categories/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var cat = await _context.Categories.FindAsync(id);

            if (cat == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy nhóm hàng cần xóa!"
                });
            }

            if (await _context.Products.AnyAsync(p => p.CategoryId == id))
                return Conflict(new { message = "Không thể xóa nhóm hàng đang có sản phẩm!" });

            _context.Categories.Remove(cat);

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ==================================================
        // BUỔI 2 - XÁC THỰC VÀ PHÂN QUYỀN
        // ==================================================

        // 7. Kiểm tra quyền Admin
        // GET /api/categories/admin-dashboard
        // Chỉ tài khoản có Role = Admin mới được truy cập
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new
            {
                message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini."
            });
        }

        // 8. Kiểm tra quyền chung cho nhân viên
        // GET /api/categories/staff-pos
        // Cả Admin và Cashier đều được truy cập
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos()
        {
            return Ok(new
            {
                message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng."
            });
        }
    }
}
