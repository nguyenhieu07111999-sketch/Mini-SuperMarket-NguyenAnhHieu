using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<Order>().HasOne(o => o.User).WithMany().HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Order>().HasIndex(o => o.CheckoutRequestId).IsUnique();
        modelBuilder.Entity<Order>().Property(o => o.CashReceived).HasPrecision(18, 2);
        modelBuilder.Entity<Order>().Property(o => o.ChangeAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Order>().HasOne(o => o.Customer).WithMany().HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderDetail>().HasKey(d => new { d.OrderId, d.ProductId });
        modelBuilder.Entity<OrderDetail>().HasOne(d => d.Order).WithMany(o => o.Details).HasForeignKey(d => d.OrderId);
        modelBuilder.Entity<OrderDetail>().HasOne(d => d.Product).WithMany().HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderDetail>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_OrderDetails_Quantity", "[Quantity] > 0");
            t.HasCheckConstraint("CK_OrderDetails_UnitPrice", "[UnitPrice] > 0");
        });
        modelBuilder.Entity<Category>().Property(c => c.CategoryName).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<Category>().Property(c => c.Description).HasMaxLength(255);
        modelBuilder.Entity<Product>().HasOne(p => p.Category).WithMany()
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Customer>().Property(c => c.PhoneNumber).HasMaxLength(15).IsUnicode(false);
        modelBuilder.Entity<Customer>().Property(c => c.Address).HasMaxLength(200);
        modelBuilder.Entity<Customer>().Property(c => c.MembershipRank).HasMaxLength(50).HasDefaultValue("Chuẩn");
        modelBuilder.Entity<Customer>().Property(c => c.RewardPoints).HasDefaultValue(0);
        modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
        DemoDataSeeder.ConfigureInitialData(modelBuilder);
    }
}
