using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/[controller]"), Authorize(Roles = "Admin")]
public class UsersController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await db.Users.AsNoTracking()
        .Select(u => new { u.UserId, u.Username, u.FullName, u.Role }).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        var username = request.Username.Trim();
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Password) || request.Role is not ("Admin" or "Cashier" or "Warehouse")) return BadRequest();
        string[] reserved = ["admin", "admin01", "admin02", "admin_backup", "supervisor", "cashier", "cashier01", "cashier02", "cashier03", "cashier04", "cashier05", "cashier06", "ware01", "ware02", "ware03", "ware04", "ware05"];
        if (reserved.Contains(username, StringComparer.OrdinalIgnoreCase)) return Conflict(new { message = "Tên đăng nhập được dành cho tài khoản thực hành." });
        if (await db.Users.AnyAsync(u => u.Username == username)) return Conflict(new { message = "Tên đăng nhập đã tồn tại." });
        var user = new User { Username = username, FullName = request.FullName.Trim(), Role = request.Role };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return StatusCode(201, new { user.UserId, user.Username, user.FullName, user.Role });
    }

    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> ResetPassword(int id, ResetPasswordRequest request)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        if (string.IsNullOrWhiteSpace(request.Password)) return BadRequest();
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.Password);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

public sealed class CreateUserRequest
{
    [Required, StringLength(50)] public string Username { get; set; } = string.Empty;
    [Required, StringLength(100)] public string FullName { get; set; } = string.Empty;
    [Required, StringLength(128)] public string Password { get; set; } = string.Empty;
    [Required] public string Role { get; set; } = string.Empty;
}

public sealed class ResetPasswordRequest { [Required, StringLength(128)] public string Password { get; set; } = string.Empty; }
