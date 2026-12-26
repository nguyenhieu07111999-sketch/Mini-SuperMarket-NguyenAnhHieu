using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public static class DemoDataSeeder
{
    public static void ConfigureInitialData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Đậu và chế phẩm", Description = "Sản phẩm từ đậu" },
            new Category { CategoryId = 2, CategoryName = "Nấm tươi", Description = "Các loại nấm" },
            new Category { CategoryId = 3, CategoryName = "Thực phẩm chay chế biến", Description = "Món chay chế biến sẵn" },
            new Category { CategoryId = 4, CategoryName = "Đồ uống thực vật", Description = "Sữa hạt và trà" },
            new Category { CategoryId = 5, CategoryName = "Gia vị chay", Description = "Gia vị cho món chay" },
            new Category { CategoryId = 7, CategoryName = "Rau củ tươi", Description = "Rau và củ dùng trong món chay" },
            new Category { CategoryId = 8, CategoryName = "Trái cây tươi", Description = "Trái cây theo mùa" },
            new Category { CategoryId = 9, CategoryName = "Gạo và ngũ cốc", Description = "Gạo, yến mạch và ngũ cốc" },
            new Category { CategoryId = 10, CategoryName = "Các loại đậu khô", Description = "Đậu xanh, đậu đỏ và đậu đen" },
            new Category { CategoryId = 11, CategoryName = "Hạt dinh dưỡng", Description = "Hạt điều, hạnh nhân và óc chó" },
            new Category { CategoryId = 12, CategoryName = "Mì và bún chay", Description = "Mì, bún và phở dành cho món chay" },
            new Category { CategoryId = 13, CategoryName = "Đồ hộp chay", Description = "Thực phẩm chay đóng hộp" },
            new Category { CategoryId = 14, CategoryName = "Đồ đông lạnh chay", Description = "Thực phẩm chay bảo quản đông lạnh" },
            new Category { CategoryId = 15, CategoryName = "Bánh và đồ ăn vặt chay", Description = "Bánh và món ăn vặt có thành phần chay" },
            new Category { CategoryId = 16, CategoryName = "Trà và thảo mộc", Description = "Trà và thảo mộc pha uống" });

        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, Barcode = "AL0001", ProductName = "Đậu hũ trắng 300g", Price = 12000.0m, StockQuantity = 30, CategoryId = 1 },
            new Product { ProductId = 2, Barcode = "AL0002", ProductName = "Tàu hũ ky khô 100g", Price = 35000.0m, StockQuantity = 20, CategoryId = 1 },
            new Product { ProductId = 3, Barcode = "AL0003", ProductName = "Nấm bào ngư 200g", Price = 22000.0m, StockQuantity = 25, CategoryId = 2 },
            new Product { ProductId = 4, Barcode = "AL0004", ProductName = "Nấm đông cô tươi 200g", Price = 38000.0m, StockQuantity = 15, CategoryId = 2 },
            new Product { ProductId = 5, Barcode = "AL0005", ProductName = "Chả lụa chay 250g", Price = 45000.0m, StockQuantity = 18, CategoryId = 3 },
            new Product { ProductId = 6, Barcode = "AL0006", ProductName = "Viên chay rau củ 300g", Price = 42000.0m, StockQuantity = 20, CategoryId = 3 },
            new Product { ProductId = 7, Barcode = "AL0007", ProductName = "Sữa đậu nành 330ml", Price = 10000.0m, StockQuantity = 36, CategoryId = 4 },
            new Product { ProductId = 8, Barcode = "AL0008", ProductName = "Sữa hạt óc chó 1 lít", Price = 48000.0m, StockQuantity = 12, CategoryId = 4 },
            new Product { ProductId = 9, Barcode = "AL0009", ProductName = "Nước tương nấm 250ml", Price = 28000.0m, StockQuantity = 24, CategoryId = 5 },
            new Product { ProductId = 10, Barcode = "AL0010", ProductName = "Hạt nêm chay 400g", Price = 39000.0m, StockQuantity = 16, CategoryId = 5 },
            new Product { ProductId = 11, Barcode = "AL0011", ProductName = "Rau cải xanh 500g", Price = 18000.0m, StockQuantity = 20, CategoryId = 7 },
            new Product { ProductId = 12, Barcode = "AL0012", ProductName = "Chuối chín 1kg", Price = 25000.0m, StockQuantity = 15, CategoryId = 8 },
            new Product { ProductId = 13, Barcode = "AL0013", ProductName = "Gạo lứt 1kg", Price = 42000.0m, StockQuantity = 20, CategoryId = 9 },
            new Product { ProductId = 14, Barcode = "AL0014", ProductName = "Đậu xanh 500g", Price = 35000.0m, StockQuantity = 20, CategoryId = 10 },
            new Product { ProductId = 15, Barcode = "AL0015", ProductName = "Hạt điều rang 200g", Price = 65000.0m, StockQuantity = 12, CategoryId = 11 });

        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Minh An", PhoneNumber = "0901122334", Address = "Số 12, Đường Nguyễn Du, Phường Bến Thành, Thành phố Hồ Chí Minh", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Ngọc Bình", PhoneNumber = "0918877665", Address = "Số 28, Đường Hai Bà Trưng, Phường Tân Định, Thành phố Hồ Chí Minh", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Hoàng Châu", PhoneNumber = "0983344556", Address = "Số 45, Đường Nguyễn Thái Học, Phường Cầu Ông Lãnh, Thành phố Hồ Chí Minh", RewardPoints = 10, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 5, CustomerName = "Phạm Gia Hân", PhoneNumber = "0000000001", Address = "Số 16, Đường Phan Đình Phùng, Phường Cầu Kiệu, Thành phố Hồ Chí Minh", RewardPoints = 20, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 6, CustomerName = "Nguyễn Thanh Bình", PhoneNumber = "0000000002", Address = "Số 73, Đường Phan Xích Long, Phường Phú Nhuận, Thành phố Hồ Chí Minh", RewardPoints = 80, MembershipRank = "Bạc" },
            new Customer { CustomerId = 7, CustomerName = "Võ Thanh Hà", PhoneNumber = "0000000003", Address = "Số 22, Đường Cộng Hòa, Phường Tân Sơn Hòa, Thành phố Hồ Chí Minh", RewardPoints = 0, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 8, CustomerName = "Đặng Khánh Linh", PhoneNumber = "0000000004", Address = "Số 36, Đường Trường Chinh, Phường Tân Sơn Nhất, Thành phố Hồ Chí Minh", RewardPoints = 10, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 9, CustomerName = "Bùi Anh Khoa", PhoneNumber = "0000000005", Address = "Số 81, Đường Âu Cơ, Phường Tân Hòa, Thành phố Hồ Chí Minh", RewardPoints = 20, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 10, CustomerName = "Đỗ Ngọc Mai", PhoneNumber = "0000000006", Address = "Số 19, Đường Lạc Long Quân, Phường Bảy Hiền, Thành phố Hồ Chí Minh", RewardPoints = 30, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 11, CustomerName = "Lý Phương Nam", PhoneNumber = "0000000007", Address = "Số 54, Đường Tây Thạnh, Phường Tây Thạnh, Thành phố Hồ Chí Minh", RewardPoints = 40, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 12, CustomerName = "Phan Thu Ngân", PhoneNumber = "0000000008", Address = "Số 37, Đường Tân Sơn Nhì, Phường Tân Sơn Nhì, Thành phố Hồ Chí Minh", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 13, CustomerName = "Vũ Quang Phúc", PhoneNumber = "0000000009", Address = "Số 68, Đường Thoại Ngọc Hầu, Phường Phú Thọ Hòa, Thành phố Hồ Chí Minh", RewardPoints = 60, MembershipRank = "Bạc" },
            new Customer { CustomerId = 14, CustomerName = "Dương Bảo Trâm", PhoneNumber = "0000000010", Address = "Số 92, Đường Lũy Bán Bích, Phường Tân Phú, Thành phố Hồ Chí Minh", RewardPoints = 70, MembershipRank = "Bạc" },
            new Customer { CustomerId = 15, CustomerName = "Trương Minh Tú", PhoneNumber = "0000000011", Address = "Số 24, Đường Hiệp Bình, Phường Hiệp Bình, Thành phố Hồ Chí Minh", RewardPoints = 80, MembershipRank = "Bạc" },
            new Customer { CustomerId = 16, CustomerName = "Hồ Thảo Vy", PhoneNumber = "0000000012", Address = "Số 58, Đường Võ Văn Ngân, Phường Thủ Đức, Thành phố Hồ Chí Minh", RewardPoints = 100, MembershipRank = "Vàng" });

        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Username = "demo01", FullName = "Nhân viên mẫu 01", PasswordHash = "AQAAAAIAAYagAAAAEL/ztDv0D2FaPsICHrJexBtYujO4BtNAzacb/9PdtrdJ+tGU0jqt0LuKxr7BMiQutw==", Role = "Admin" },
            new User { UserId = 2, Username = "demo02", FullName = "Nhân viên mẫu 02", PasswordHash = "AQAAAAIAAYagAAAAENu2fexeK66DMWHY/yxUydJVRPpRpg73MSatvVKNDQchNxCv+CzwOq9N2OaSHbh+pw==", Role = "Cashier" },
            new User { UserId = 3, Username = "demo03", FullName = "Nhân viên mẫu 03", PasswordHash = "AQAAAAIAAYagAAAAEPZ4uuSTsazme2T/TDxd/qaPNa1nKFZBqdqFKbKuxgzA9YgDaq7Kakm4q6v2VwC37g==", Role = "Cashier" },
            new User { UserId = 4, Username = "demo04", FullName = "Nhân viên mẫu 04", PasswordHash = "AQAAAAIAAYagAAAAENUL/CG1SscIn4c2aqR2SoLFJgGYMzjpbgN28sSDkYlRh6u0q4iPjBDXKALkBWEkQQ==", Role = "Cashier" },
            new User { UserId = 5, Username = "demo05", FullName = "Nhân viên mẫu 05", PasswordHash = "AQAAAAIAAYagAAAAEINXsPQgxtd6rNYmtqnqsGTYl0cigVzwYRVFPgEla1WhQLwrjjHglpaI9rrrwUJg5Q==", Role = "Cashier" },
            new User { UserId = 6, Username = "demo06", FullName = "Nhân viên mẫu 06", PasswordHash = "AQAAAAIAAYagAAAAELpT3iEfTfghskC2BZ3tCzudih9valUyhmXsiM2j48TtuxSi+5s1Ms+V9vCbI/7cmA==", Role = "Cashier" },
            new User { UserId = 7, Username = "demo07", FullName = "Nhân viên mẫu 07", PasswordHash = "AQAAAAIAAYagAAAAENQLFn8H5q9B+ieKVGpkDK1/FT1A87X1pv/oXxcgKfjHOug0fWyNWaG+bJkjYK9YKQ==", Role = "Cashier" },
            new User { UserId = 8, Username = "demo08", FullName = "Nhân viên mẫu 08", PasswordHash = "AQAAAAIAAYagAAAAEF0t7NfFkUBPuF8AaEF2dsj44J1XYF7wmW+7r9PvaHPV1WKn7dlwX69xXGWIIlI8wg==", Role = "Cashier" },
            new User { UserId = 9, Username = "demo09", FullName = "Nhân viên mẫu 09", PasswordHash = "AQAAAAIAAYagAAAAEN9Q1N3Z1FgF7kBA7dXWVE/PscpCV0agi4kUIQ5vJaHmyd4QCC7IObXtSepa5f+oPg==", Role = "Cashier" },
            new User { UserId = 10, Username = "demo10", FullName = "Nhân viên mẫu 10", PasswordHash = "AQAAAAIAAYagAAAAEG/4ZO12S46pd3QJHFQhVG4wA3I7LDDYoEBKv6rlxJ7Bp34NYcnEpjMcIQGiPJkLjQ==", Role = "Cashier" },
            new User { UserId = 11, Username = "demo11", FullName = "Nhân viên mẫu 11", PasswordHash = "AQAAAAIAAYagAAAAEOhDGJcn3cKB82zsfWZDkS2QMJ8DageHrJ+/MVcvHrUjD5id3Usq6qTObr7yV85Z4A==", Role = "Cashier" },
            new User { UserId = 12, Username = "demo12", FullName = "Nhân viên mẫu 12", PasswordHash = "AQAAAAIAAYagAAAAEJvfGKMDd8zEqyRJVofhQjO06IJFA79mNh4mTv6Wu6f3kG2hH8b2Zg9ZjbyR51TTiA==", Role = "Cashier" },
            new User { UserId = 13, Username = "demo13", FullName = "Nhân viên mẫu 13", PasswordHash = "AQAAAAIAAYagAAAAEAv4Tr/kGy14+MslaRfzbZo7z/tqXZrudi/mxoIykq0Oc1cFxiZB97A732gwQ/3LQg==", Role = "Cashier" },
            new User { UserId = 14, Username = "demo14", FullName = "Nhân viên mẫu 14", PasswordHash = "AQAAAAIAAYagAAAAEEdpwyey4PyABgUS3R2X/zbgQU4fLPxtj/61LzUCfi71fZw5aeBTtgcV2ADGiKUZkg==", Role = "Cashier" },
            new User { UserId = 15, Username = "demo15", FullName = "Nhân viên mẫu 15", PasswordHash = "AQAAAAIAAYagAAAAEAXv67zJX6+pn1E4IG1LmbgQNiV4yglGZZTlGq727kMuHZCG7vUzvE+DqbXqv/2krw==", Role = "Cashier" });

        modelBuilder.Entity<Order>().HasData(
            new Order { OrderId = 1, UserId = 1, CustomerId = 1, SoldAt = DateTimeOffset.Parse("2026-01-01T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 2, UserId = 2, CustomerId = 2, SoldAt = DateTimeOffset.Parse("2026-01-02T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 3, UserId = 3, CustomerId = 3, SoldAt = DateTimeOffset.Parse("2026-01-03T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 4, UserId = 4, CustomerId = 5, SoldAt = DateTimeOffset.Parse("2026-01-04T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 5, UserId = 5, CustomerId = 6, SoldAt = DateTimeOffset.Parse("2026-01-05T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 6, UserId = 6, CustomerId = 7, SoldAt = DateTimeOffset.Parse("2026-01-06T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 7, UserId = 7, CustomerId = 8, SoldAt = DateTimeOffset.Parse("2026-01-07T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 8, UserId = 8, CustomerId = 9, SoldAt = DateTimeOffset.Parse("2026-01-08T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 9, UserId = 9, CustomerId = 10, SoldAt = DateTimeOffset.Parse("2026-01-09T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 10, UserId = 10, CustomerId = 11, SoldAt = DateTimeOffset.Parse("2026-01-10T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 11, UserId = 11, CustomerId = 12, SoldAt = DateTimeOffset.Parse("2026-01-11T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 12, UserId = 12, CustomerId = 13, SoldAt = DateTimeOffset.Parse("2026-01-12T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 13, UserId = 13, CustomerId = 14, SoldAt = DateTimeOffset.Parse("2026-01-13T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 14, UserId = 14, CustomerId = 15, SoldAt = DateTimeOffset.Parse("2026-01-14T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) },
            new Order { OrderId = 15, UserId = 15, CustomerId = 16, SoldAt = DateTimeOffset.Parse("2026-01-15T10:00:00+07:00", System.Globalization.CultureInfo.InvariantCulture) });

        modelBuilder.Entity<OrderDetail>().HasData(
            new OrderDetail { OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 12000.0m },
            new OrderDetail { OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 35000.0m },
            new OrderDetail { OrderId = 3, ProductId = 3, Quantity = 1, UnitPrice = 22000.0m },
            new OrderDetail { OrderId = 4, ProductId = 4, Quantity = 1, UnitPrice = 38000.0m },
            new OrderDetail { OrderId = 5, ProductId = 5, Quantity = 1, UnitPrice = 45000.0m },
            new OrderDetail { OrderId = 6, ProductId = 6, Quantity = 1, UnitPrice = 42000.0m },
            new OrderDetail { OrderId = 7, ProductId = 7, Quantity = 1, UnitPrice = 10000.0m },
            new OrderDetail { OrderId = 8, ProductId = 8, Quantity = 1, UnitPrice = 48000.0m },
            new OrderDetail { OrderId = 9, ProductId = 9, Quantity = 1, UnitPrice = 28000.0m },
            new OrderDetail { OrderId = 10, ProductId = 10, Quantity = 1, UnitPrice = 39000.0m },
            new OrderDetail { OrderId = 11, ProductId = 11, Quantity = 1, UnitPrice = 18000.0m },
            new OrderDetail { OrderId = 12, ProductId = 12, Quantity = 1, UnitPrice = 25000.0m },
            new OrderDetail { OrderId = 13, ProductId = 13, Quantity = 1, UnitPrice = 42000.0m },
            new OrderDetail { OrderId = 14, ProductId = 14, Quantity = 1, UnitPrice = 35000.0m },
            new OrderDetail { OrderId = 15, ProductId = 15, Quantity = 1, UnitPrice = 65000.0m });

    }
}
