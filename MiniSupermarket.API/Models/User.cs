using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public class User
{
    public int UserId { get; set; }
    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;
    [Required, StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;
    [Required, StringLength(20)]
    public string Role { get; set; } = string.Empty;
}
