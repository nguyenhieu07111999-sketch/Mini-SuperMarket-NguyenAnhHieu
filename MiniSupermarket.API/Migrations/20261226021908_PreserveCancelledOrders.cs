using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class PreserveCancelledOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CancelledAt",
                table: "Orders",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.Sql("""
-- Chạy trong MiniSupermarketDb. Báo cáo tính tiền từ giá và số lượng tại thời điểm bán.
CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.Username AS CashierUsername,
           COUNT(*) AS TotalOrders,
           SUM(COALESCE(t.OrderAmount, CONVERT(decimal(38, 2), 0))) AS TotalRevenue
    FROM dbo.Orders AS o
    INNER JOIN dbo.Users AS u ON u.UserId = o.UserId
    OUTER APPLY (
        SELECT SUM(CONVERT(decimal(38, 2), d.Quantity) * d.UnitPrice) AS OrderAmount
        FROM dbo.OrderDetails AS d WHERE d.OrderId = o.OrderId
    ) AS t
    WHERE o.CancelledAt IS NULL
    GROUP BY u.UserId, u.Username
    ORDER BY TotalRevenue DESC, u.Username;
END;
""");
            migrationBuilder.Sql("""
-- Khoảng thời gian [FromDate, ToDate), dùng datetimeoffset để giữ múi giờ.
CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByDateRange
    @FromDate datetimeoffset,
    @ToDate datetimeoffset
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.Username AS CashierUsername,
           COUNT(*) AS TotalOrders,
           SUM(COALESCE(t.OrderAmount, CONVERT(decimal(38, 2), 0))) AS TotalRevenue
    FROM dbo.Orders AS o
    INNER JOIN dbo.Users AS u ON u.UserId = o.UserId
    OUTER APPLY (
        SELECT SUM(CONVERT(decimal(38, 2), d.Quantity) * d.UnitPrice) AS OrderAmount
        FROM dbo.OrderDetails AS d WHERE d.OrderId = o.OrderId
    ) AS t
    WHERE o.CancelledAt IS NULL AND o.SoldAt >= @FromDate AND o.SoldAt < @ToDate
    GROUP BY u.UserId, u.Username
    ORDER BY TotalRevenue DESC, u.Username;
END;
""");
            migrationBuilder.Sql("""
CREATE OR ALTER PROCEDURE dbo.sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (5) p.ProductId, p.ProductName,
           SUM(CONVERT(bigint, d.Quantity)) AS TotalQuantity,
           SUM(CONVERT(decimal(38, 2), d.Quantity) * d.UnitPrice) AS TotalRevenue
    FROM dbo.OrderDetails AS d
    INNER JOIN dbo.Orders AS o ON o.OrderId = d.OrderId AND o.CancelledAt IS NULL
    INNER JOIN dbo.Products AS p ON p.ProductId = d.ProductId
    GROUP BY p.ProductId, p.ProductName
    ORDER BY TotalQuantity DESC, p.ProductName, p.ProductId;
END;
""");















        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
-- Chạy trong MiniSupermarketDb. Báo cáo tính tiền từ giá và số lượng tại thời điểm bán.
CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByCashier
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.Username AS CashierUsername,
           COUNT(*) AS TotalOrders,
           SUM(COALESCE(t.OrderAmount, CONVERT(decimal(38, 2), 0))) AS TotalRevenue
    FROM dbo.Orders AS o
    INNER JOIN dbo.Users AS u ON u.UserId = o.UserId
    OUTER APPLY (
        SELECT SUM(CONVERT(decimal(38, 2), d.Quantity) * d.UnitPrice) AS OrderAmount
        FROM dbo.OrderDetails AS d WHERE d.OrderId = o.OrderId
    ) AS t
    GROUP BY u.UserId, u.Username
    ORDER BY TotalRevenue DESC, u.Username;
END;
""");
            migrationBuilder.Sql("""
-- Khoảng thời gian [FromDate, ToDate), dùng datetimeoffset để giữ múi giờ.
CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByDateRange
    @FromDate datetimeoffset,
    @ToDate datetimeoffset
AS
BEGIN
    SET NOCOUNT ON;
    SELECT u.Username AS CashierUsername,
           COUNT(*) AS TotalOrders,
           SUM(COALESCE(t.OrderAmount, CONVERT(decimal(38, 2), 0))) AS TotalRevenue
    FROM dbo.Orders AS o
    INNER JOIN dbo.Users AS u ON u.UserId = o.UserId
    OUTER APPLY (
        SELECT SUM(CONVERT(decimal(38, 2), d.Quantity) * d.UnitPrice) AS OrderAmount
        FROM dbo.OrderDetails AS d WHERE d.OrderId = o.OrderId
    ) AS t
    WHERE o.SoldAt >= @FromDate AND o.SoldAt < @ToDate
    GROUP BY u.UserId, u.Username
    ORDER BY TotalRevenue DESC, u.Username;
END;
""");
            migrationBuilder.Sql("""
CREATE OR ALTER PROCEDURE dbo.sp_GetTop5SellingProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (5) p.ProductId, p.ProductName,
           SUM(CONVERT(bigint, d.Quantity)) AS TotalQuantity,
           SUM(CONVERT(decimal(38, 2), d.Quantity) * d.UnitPrice) AS TotalRevenue
    FROM dbo.OrderDetails AS d
    INNER JOIN dbo.Products AS p ON p.ProductId = d.ProductId
    GROUP BY p.ProductId, p.ProductName
    ORDER BY TotalQuantity DESC, p.ProductName, p.ProductId;
END;
""");

            migrationBuilder.DropColumn(
                name: "CancelledAt",
                table: "Orders");
        }
    }
}
