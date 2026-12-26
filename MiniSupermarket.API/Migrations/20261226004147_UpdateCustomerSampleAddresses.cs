using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCustomerSampleAddresses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 01, Phường Bến Thành, Thành phố Hồ Chí Minh", "Nguyễn Minh An" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 02, Phường Tân Định, Thành phố Hồ Chí Minh", "Trần Ngọc Bình" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 03, Phường Cầu Ông Lãnh, Thành phố Hồ Chí Minh", "Lê Hoàng Châu" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 04, Phường Cầu Kiệu, Thành phố Hồ Chí Minh", "Phạm Gia Hân" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6,
                column: "Address",
                value: "Địa chỉ mẫu 05, Phường Phú Nhuận, Thành phố Hồ Chí Minh");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 06, Phường Tân Sơn Hòa, Thành phố Hồ Chí Minh", "Võ Thanh Hà" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 07, Phường Tân Sơn Nhất, Thành phố Hồ Chí Minh", "Đặng Khánh Linh" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 08, Phường Tân Hòa, Thành phố Hồ Chí Minh", "Bùi Anh Khoa" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 09, Phường Bảy Hiền, Thành phố Hồ Chí Minh", "Đỗ Ngọc Mai" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 10, Phường Tây Thạnh, Thành phố Hồ Chí Minh", "Lý Phương Nam" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 11, Phường Tân Sơn Nhì, Thành phố Hồ Chí Minh", "Phan Thu Ngân" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 12, Phường Phú Thọ Hòa, Thành phố Hồ Chí Minh", "Vũ Quang Phúc" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 13, Phường Tân Phú, Thành phố Hồ Chí Minh", "Dương Bảo Trâm" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 14, Phường Hiệp Bình, Thành phố Hồ Chí Minh", "Trương Minh Tú" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 16,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Địa chỉ mẫu 15, Phường Thủ Đức, Thành phố Hồ Chí Minh", "Hồ Thảo Vy" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "1 Đường An Lạc, Phường 1, TP. Hồ Chí Minh", "Nguyễn Văn A" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "2 Đường An Lạc, Phường 2, TP. Hồ Chí Minh", "Trần Thị B" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "3 Đường An Lạc, Phường 3, TP. Hồ Chí Minh", "Lê Văn C" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "Phường PL , TP.HCM", "Phạm Minh An" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6,
                column: "Address",
                value: "5 Đường An Lạc, Phường 5, TP. Hồ Chí Minh");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "6 Đường An Lạc, Phường 6, TP. Hồ Chí Minh", "Khách mẫu 06" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "7 Đường An Lạc, Phường 7, TP. Hồ Chí Minh", "Khách mẫu 07" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "8 Đường An Lạc, Phường 8, TP. Hồ Chí Minh", "Khách mẫu 08" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "9 Đường An Lạc, Phường 9, TP. Hồ Chí Minh", "Khách mẫu 09" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "10 Đường An Lạc, Phường 10, TP. Hồ Chí Minh", "Khách mẫu 10" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "11 Đường An Lạc, Phường 11, TP. Hồ Chí Minh", "Khách mẫu 11" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "12 Đường An Lạc, Phường 12, TP. Hồ Chí Minh", "Khách mẫu 12" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "13 Đường An Lạc, Phường 13, TP. Hồ Chí Minh", "Khách mẫu 13" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "14 Đường An Lạc, Phường 14, TP. Hồ Chí Minh", "Khách mẫu 14" });

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 16,
                columns: new[] { "Address", "CustomerName" },
                values: new object[] { "15 Đường An Lạc, Phường 15, TP. Hồ Chí Minh", "Khách mẫu 15" });
        }
    }
}
