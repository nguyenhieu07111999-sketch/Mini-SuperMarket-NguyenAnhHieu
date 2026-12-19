using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedSixTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 7, "Rau củ tươi", "Rau và củ dùng trong món chay" },
                    { 8, "Trái cây tươi", "Trái cây theo mùa" },
                    { 9, "Gạo và ngũ cốc", "Gạo, yến mạch và ngũ cốc" },
                    { 10, "Các loại đậu khô", "Đậu xanh, đậu đỏ và đậu đen" },
                    { 11, "Hạt dinh dưỡng", "Hạt điều, hạnh nhân và óc chó" },
                    { 12, "Mì và bún chay", "Mì, bún và phở dành cho món chay" },
                    { 13, "Đồ hộp chay", "Thực phẩm chay đóng hộp" },
                    { 14, "Đồ đông lạnh chay", "Thực phẩm chay bảo quản đông lạnh" },
                    { 15, "Bánh và đồ ăn vặt chay", "Bánh và món ăn vặt có thành phần chay" },
                    { 16, "Trà và thảo mộc", "Trà và thảo mộc pha uống" }
                });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "1 Đường An Lạc, Phường 1, TP. Hồ Chí Minh");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "2 Đường An Lạc, Phường 2, TP. Hồ Chí Minh");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "3 Đường An Lạc, Phường 3, TP. Hồ Chí Minh");

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 5, "Phường PL , TP.HCM", "Phạm Minh An", "Chuẩn", "0000000001", 20 },
                    { 6, "5 Đường An Lạc, Phường 5, TP. Hồ Chí Minh", "Nguyễn Thanh Bình", "Bạc", "0000000002", 80 }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber" },
                values: new object[] { 7, "6 Đường An Lạc, Phường 6, TP. Hồ Chí Minh", "Khách mẫu 06", "Chuẩn", "0000000003" });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 8, "7 Đường An Lạc, Phường 7, TP. Hồ Chí Minh", "Khách mẫu 07", "Chuẩn", "0000000004", 10 },
                    { 9, "8 Đường An Lạc, Phường 8, TP. Hồ Chí Minh", "Khách mẫu 08", "Chuẩn", "0000000005", 20 },
                    { 10, "9 Đường An Lạc, Phường 9, TP. Hồ Chí Minh", "Khách mẫu 09", "Chuẩn", "0000000006", 30 },
                    { 11, "10 Đường An Lạc, Phường 10, TP. Hồ Chí Minh", "Khách mẫu 10", "Chuẩn", "0000000007", 40 },
                    { 12, "11 Đường An Lạc, Phường 11, TP. Hồ Chí Minh", "Khách mẫu 11", "Bạc", "0000000008", 50 },
                    { 13, "12 Đường An Lạc, Phường 12, TP. Hồ Chí Minh", "Khách mẫu 12", "Bạc", "0000000009", 60 },
                    { 14, "13 Đường An Lạc, Phường 13, TP. Hồ Chí Minh", "Khách mẫu 13", "Bạc", "0000000010", 70 },
                    { 15, "14 Đường An Lạc, Phường 14, TP. Hồ Chí Minh", "Khách mẫu 14", "Bạc", "0000000011", 80 },
                    { 16, "15 Đường An Lạc, Phường 15, TP. Hồ Chí Minh", "Khách mẫu 15", "Vàng", "0000000012", 100 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "AL0001", 1, 12000.0m, "Đậu hũ trắng 300g", 30 },
                    { 2, "AL0002", 1, 35000.0m, "Tàu hũ ky khô 100g", 20 },
                    { 3, "AL0003", 2, 22000.0m, "Nấm bào ngư 200g", 25 },
                    { 4, "AL0004", 2, 38000.0m, "Nấm đông cô tươi 200g", 15 },
                    { 5, "AL0005", 3, 45000.0m, "Chả lụa chay 250g", 18 },
                    { 6, "AL0006", 3, 42000.0m, "Viên chay rau củ 300g", 20 },
                    { 7, "AL0007", 4, 10000.0m, "Sữa đậu nành 330ml", 36 },
                    { 8, "AL0008", 4, 48000.0m, "Sữa hạt óc chó 1 lít", 12 },
                    { 9, "AL0009", 5, 28000.0m, "Nước tương nấm 250ml", 24 },
                    { 10, "AL0010", 5, 39000.0m, "Hạt nêm chay 400g", 16 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nhân viên mẫu 01", "AQAAAAIAAYagAAAAEL/ztDv0D2FaPsICHrJexBtYujO4BtNAzacb/9PdtrdJ+tGU0jqt0LuKxr7BMiQutw==", "Admin", "demo01" },
                    { 2, "Nhân viên mẫu 02", "AQAAAAIAAYagAAAAENu2fexeK66DMWHY/yxUydJVRPpRpg73MSatvVKNDQchNxCv+CzwOq9N2OaSHbh+pw==", "Cashier", "demo02" },
                    { 3, "Nhân viên mẫu 03", "AQAAAAIAAYagAAAAEPZ4uuSTsazme2T/TDxd/qaPNa1nKFZBqdqFKbKuxgzA9YgDaq7Kakm4q6v2VwC37g==", "Cashier", "demo03" },
                    { 4, "Nhân viên mẫu 04", "AQAAAAIAAYagAAAAENUL/CG1SscIn4c2aqR2SoLFJgGYMzjpbgN28sSDkYlRh6u0q4iPjBDXKALkBWEkQQ==", "Cashier", "demo04" },
                    { 5, "Nhân viên mẫu 05", "AQAAAAIAAYagAAAAEINXsPQgxtd6rNYmtqnqsGTYl0cigVzwYRVFPgEla1WhQLwrjjHglpaI9rrrwUJg5Q==", "Cashier", "demo05" },
                    { 6, "Nhân viên mẫu 06", "AQAAAAIAAYagAAAAELpT3iEfTfghskC2BZ3tCzudih9valUyhmXsiM2j48TtuxSi+5s1Ms+V9vCbI/7cmA==", "Cashier", "demo06" },
                    { 7, "Nhân viên mẫu 07", "AQAAAAIAAYagAAAAENQLFn8H5q9B+ieKVGpkDK1/FT1A87X1pv/oXxcgKfjHOug0fWyNWaG+bJkjYK9YKQ==", "Cashier", "demo07" },
                    { 8, "Nhân viên mẫu 08", "AQAAAAIAAYagAAAAEF0t7NfFkUBPuF8AaEF2dsj44J1XYF7wmW+7r9PvaHPV1WKn7dlwX69xXGWIIlI8wg==", "Cashier", "demo08" },
                    { 9, "Nhân viên mẫu 09", "AQAAAAIAAYagAAAAEN9Q1N3Z1FgF7kBA7dXWVE/PscpCV0agi4kUIQ5vJaHmyd4QCC7IObXtSepa5f+oPg==", "Cashier", "demo09" },
                    { 10, "Nhân viên mẫu 10", "AQAAAAIAAYagAAAAEG/4ZO12S46pd3QJHFQhVG4wA3I7LDDYoEBKv6rlxJ7Bp34NYcnEpjMcIQGiPJkLjQ==", "Cashier", "demo10" },
                    { 11, "Nhân viên mẫu 11", "AQAAAAIAAYagAAAAEOhDGJcn3cKB82zsfWZDkS2QMJ8DageHrJ+/MVcvHrUjD5id3Usq6qTObr7yV85Z4A==", "Cashier", "demo11" },
                    { 12, "Nhân viên mẫu 12", "AQAAAAIAAYagAAAAEJvfGKMDd8zEqyRJVofhQjO06IJFA79mNh4mTv6Wu6f3kG2hH8b2Zg9ZjbyR51TTiA==", "Cashier", "demo12" },
                    { 13, "Nhân viên mẫu 13", "AQAAAAIAAYagAAAAEAv4Tr/kGy14+MslaRfzbZo7z/tqXZrudi/mxoIykq0Oc1cFxiZB97A732gwQ/3LQg==", "Cashier", "demo13" },
                    { 14, "Nhân viên mẫu 14", "AQAAAAIAAYagAAAAEEdpwyey4PyABgUS3R2X/zbgQU4fLPxtj/61LzUCfi71fZw5aeBTtgcV2ADGiKUZkg==", "Cashier", "demo14" },
                    { 15, "Nhân viên mẫu 15", "AQAAAAIAAYagAAAAEAXv67zJX6+pn1E4IG1LmbgQNiV4yglGZZTlGq727kMuHZCG7vUzvE+DqbXqv/2krw==", "Cashier", "demo15" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "SoldAt", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTimeOffset(new DateTime(2026, 1, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 1 },
                    { 2, 2, new DateTimeOffset(new DateTime(2026, 1, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 2 },
                    { 3, 3, new DateTimeOffset(new DateTime(2026, 1, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 3 },
                    { 4, 5, new DateTimeOffset(new DateTime(2026, 1, 4, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 4 },
                    { 5, 6, new DateTimeOffset(new DateTime(2026, 1, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 5 },
                    { 6, 7, new DateTimeOffset(new DateTime(2026, 1, 6, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 6 },
                    { 7, 8, new DateTimeOffset(new DateTime(2026, 1, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 7 },
                    { 8, 9, new DateTimeOffset(new DateTime(2026, 1, 8, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 8 },
                    { 9, 10, new DateTimeOffset(new DateTime(2026, 1, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 9 },
                    { 10, 11, new DateTimeOffset(new DateTime(2026, 1, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 10 },
                    { 11, 12, new DateTimeOffset(new DateTime(2026, 1, 11, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 11 },
                    { 12, 13, new DateTimeOffset(new DateTime(2026, 1, 12, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 12 },
                    { 13, 14, new DateTimeOffset(new DateTime(2026, 1, 13, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 13 },
                    { 14, 15, new DateTimeOffset(new DateTime(2026, 1, 14, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 14 },
                    { 15, 16, new DateTimeOffset(new DateTime(2026, 1, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 15 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 11, "AL0011", 7, 18000.0m, "Rau cải xanh 500g", 20 },
                    { 12, "AL0012", 8, 25000.0m, "Chuối chín 1kg", 15 },
                    { 13, "AL0013", 9, 42000.0m, "Gạo lứt 1kg", 20 },
                    { 14, "AL0014", 10, 35000.0m, "Đậu xanh 500g", 20 },
                    { 15, "AL0015", 11, 65000.0m, "Hạt điều rang 200g", 12 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 12000.0m },
                    { 2, 2, 1, 35000.0m },
                    { 3, 3, 1, 22000.0m },
                    { 4, 4, 1, 38000.0m },
                    { 5, 5, 1, 45000.0m },
                    { 6, 6, 1, 42000.0m },
                    { 7, 7, 1, 10000.0m },
                    { 8, 8, 1, 48000.0m },
                    { 9, 9, 1, 28000.0m },
                    { 10, 10, 1, 39000.0m },
                    { 11, 11, 1, 18000.0m },
                    { 12, 12, 1, 25000.0m },
                    { 13, 13, 1, 42000.0m },
                    { 14, 14, 1, 35000.0m },
                    { 15, 15, 1, 65000.0m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 4, 4 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 5, 5 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 6, 6 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 7, 7 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 8, 8 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 9, 9 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 10, 10 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 11, 11 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 12, 12 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 13, 13 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 14, 14 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 15, 15 });

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: null);
        }
    }
}
