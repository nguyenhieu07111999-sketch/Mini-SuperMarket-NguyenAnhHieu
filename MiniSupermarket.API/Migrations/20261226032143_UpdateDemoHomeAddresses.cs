using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations;

public partial class UpdateDemoHomeAddresses : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Preserve addresses that have been edited since the original seed.
        migrationBuilder.Sql("""
UPDATE dbo.Customers SET Address = N'Số 12, Đường Nguyễn Du, Phường Bến Thành, Thành phố Hồ Chí Minh' WHERE CustomerId = 1 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 01, Phường Bến Thành, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 28, Đường Hai Bà Trưng, Phường Tân Định, Thành phố Hồ Chí Minh' WHERE CustomerId = 2 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 02, Phường Tân Định, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 45, Đường Nguyễn Thái Học, Phường Cầu Ông Lãnh, Thành phố Hồ Chí Minh' WHERE CustomerId = 3 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 03, Phường Cầu Ông Lãnh, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 16, Đường Phan Đình Phùng, Phường Cầu Kiệu, Thành phố Hồ Chí Minh' WHERE CustomerId = 5 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 04, Phường Cầu Kiệu, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 73, Đường Phan Xích Long, Phường Phú Nhuận, Thành phố Hồ Chí Minh' WHERE CustomerId = 6 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 05, Phường Phú Nhuận, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 22, Đường Cộng Hòa, Phường Tân Sơn Hòa, Thành phố Hồ Chí Minh' WHERE CustomerId = 7 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 06, Phường Tân Sơn Hòa, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 36, Đường Trường Chinh, Phường Tân Sơn Nhất, Thành phố Hồ Chí Minh' WHERE CustomerId = 8 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 07, Phường Tân Sơn Nhất, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 81, Đường Âu Cơ, Phường Tân Hòa, Thành phố Hồ Chí Minh' WHERE CustomerId = 9 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 08, Phường Tân Hòa, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 19, Đường Lạc Long Quân, Phường Bảy Hiền, Thành phố Hồ Chí Minh' WHERE CustomerId = 10 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 09, Phường Bảy Hiền, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 54, Đường Tây Thạnh, Phường Tây Thạnh, Thành phố Hồ Chí Minh' WHERE CustomerId = 11 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 10, Phường Tây Thạnh, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 37, Đường Tân Sơn Nhì, Phường Tân Sơn Nhì, Thành phố Hồ Chí Minh' WHERE CustomerId = 12 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 11, Phường Tân Sơn Nhì, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 68, Đường Thoại Ngọc Hầu, Phường Phú Thọ Hòa, Thành phố Hồ Chí Minh' WHERE CustomerId = 13 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 12, Phường Phú Thọ Hòa, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 92, Đường Lũy Bán Bích, Phường Tân Phú, Thành phố Hồ Chí Minh' WHERE CustomerId = 14 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 13, Phường Tân Phú, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 24, Đường Hiệp Bình, Phường Hiệp Bình, Thành phố Hồ Chí Minh' WHERE CustomerId = 15 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 14, Phường Hiệp Bình, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Số 58, Đường Võ Văn Ngân, Phường Thủ Đức, Thành phố Hồ Chí Minh' WHERE CustomerId = 16 AND Address COLLATE Latin1_General_100_BIN2 = N'Địa chỉ mẫu 15, Phường Thủ Đức, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
""");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 01, Phường Bến Thành, Thành phố Hồ Chí Minh' WHERE CustomerId = 1 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 12, Đường Nguyễn Du, Phường Bến Thành, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 02, Phường Tân Định, Thành phố Hồ Chí Minh' WHERE CustomerId = 2 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 28, Đường Hai Bà Trưng, Phường Tân Định, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 03, Phường Cầu Ông Lãnh, Thành phố Hồ Chí Minh' WHERE CustomerId = 3 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 45, Đường Nguyễn Thái Học, Phường Cầu Ông Lãnh, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 04, Phường Cầu Kiệu, Thành phố Hồ Chí Minh' WHERE CustomerId = 5 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 16, Đường Phan Đình Phùng, Phường Cầu Kiệu, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 05, Phường Phú Nhuận, Thành phố Hồ Chí Minh' WHERE CustomerId = 6 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 73, Đường Phan Xích Long, Phường Phú Nhuận, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 06, Phường Tân Sơn Hòa, Thành phố Hồ Chí Minh' WHERE CustomerId = 7 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 22, Đường Cộng Hòa, Phường Tân Sơn Hòa, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 07, Phường Tân Sơn Nhất, Thành phố Hồ Chí Minh' WHERE CustomerId = 8 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 36, Đường Trường Chinh, Phường Tân Sơn Nhất, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 08, Phường Tân Hòa, Thành phố Hồ Chí Minh' WHERE CustomerId = 9 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 81, Đường Âu Cơ, Phường Tân Hòa, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 09, Phường Bảy Hiền, Thành phố Hồ Chí Minh' WHERE CustomerId = 10 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 19, Đường Lạc Long Quân, Phường Bảy Hiền, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 10, Phường Tây Thạnh, Thành phố Hồ Chí Minh' WHERE CustomerId = 11 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 54, Đường Tây Thạnh, Phường Tây Thạnh, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 11, Phường Tân Sơn Nhì, Thành phố Hồ Chí Minh' WHERE CustomerId = 12 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 37, Đường Tân Sơn Nhì, Phường Tân Sơn Nhì, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 12, Phường Phú Thọ Hòa, Thành phố Hồ Chí Minh' WHERE CustomerId = 13 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 68, Đường Thoại Ngọc Hầu, Phường Phú Thọ Hòa, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 13, Phường Tân Phú, Thành phố Hồ Chí Minh' WHERE CustomerId = 14 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 92, Đường Lũy Bán Bích, Phường Tân Phú, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 14, Phường Hiệp Bình, Thành phố Hồ Chí Minh' WHERE CustomerId = 15 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 24, Đường Hiệp Bình, Phường Hiệp Bình, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
UPDATE dbo.Customers SET Address = N'Địa chỉ mẫu 15, Phường Thủ Đức, Thành phố Hồ Chí Minh' WHERE CustomerId = 16 AND Address COLLATE Latin1_General_100_BIN2 = N'Số 58, Đường Võ Văn Ngân, Phường Thủ Đức, Thành phố Hồ Chí Minh' COLLATE Latin1_General_100_BIN2;
""");
    }
}
