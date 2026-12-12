using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().Property(c => c.CategoryName).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<Category>().Property(c => c.Description).HasMaxLength(255);
        modelBuilder.Entity<Product>().HasOne(p => p.Category).WithMany()
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Customer>().Property(c => c.PhoneNumber).HasMaxLength(15).IsUnicode(false);
        modelBuilder.Entity<Customer>().Property(c => c.Address).HasMaxLength(200);
        modelBuilder.Entity<Customer>().Property(c => c.MembershipRank).HasMaxLength(50).HasDefaultValue("Chuẩn");
        modelBuilder.Entity<Customer>().Property(c => c.RewardPoints).HasDefaultValue(0);
        modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Đậu và chế phẩm", Description = "Sản phẩm từ đậu" },
            new Category { CategoryId = 2, CategoryName = "Nấm tươi", Description = "Các loại nấm" },
            new Category { CategoryId = 3, CategoryName = "Thực phẩm chay chế biến", Description = "Món chay chế biến sẵn" },
            new Category { CategoryId = 4, CategoryName = "Đồ uống thực vật", Description = "Sữa hạt và trà" },
            new Category { CategoryId = 5, CategoryName = "Gia vị chay", Description = "Gia vị cho món chay" });
        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", MembershipRank = "Vàng", RewardPoints = 150 },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", MembershipRank = "Bạc", RewardPoints = 50 },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", MembershipRank = "Chuẩn", RewardPoints = 10 });
    }
}
