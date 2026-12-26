using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/checkout"), Authorize(Roles = "Admin,Cashier")]
public class CheckoutController(IConfiguration configuration, ILogger<CheckoutController> logger) : ControllerBase
{
    [HttpPost]
    public IActionResult Checkout(CheckoutRequest request)
    {
        if (request.RequestId == Guid.Empty || request.CustomerId is <= 0 || request.Items is null ||
            request.Items.Count is < 1 or > 100 || request.Items.Any(i => i is null || i.ProductId <= 0 || i.Quantity <= 0 ||
                i.ExpectedUnitPrice <= 0 || i.ExpectedUnitPrice > 9999999999999999.99m || decimal.Round(i.ExpectedUnitPrice, 2) != i.ExpectedUnitPrice) ||
            request.Items.Select(i => i.ProductId).Distinct().Count() != request.Items.Count)
            return BadRequest(new { message = "Mã yêu cầu, khách hàng hoặc giỏ hàng không hợp lệ." });

        var username = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(username)) return Unauthorized();
        using var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            using var findExisting = new SqlCommand("SELECT OrderId, UserId, CustomerId, RewardPointsAwarded, CancelledAt, CashReceived, ChangeAmount FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK) WHERE CheckoutRequestId=@RequestId", connection, transaction);
            findExisting.Parameters.Add("@RequestId", SqlDbType.UniqueIdentifier).Value = request.RequestId;
            int? existingOrder = null, existingUser = null, existingCustomer = null, existingPoints = null;
            bool cancelled = false;
            decimal? existingCashReceived = null, existingChangeAmount = null;
            using (var reader = findExisting.ExecuteReader())
            {
                if (reader.Read())
                {
                    existingOrder = reader.GetInt32(0);
                    existingUser = reader.GetInt32(1);
                    existingCustomer = reader.IsDBNull(2) ? null : reader.GetInt32(2);
                    existingPoints = reader.IsDBNull(3) ? null : reader.GetInt32(3);
                    cancelled = !reader.IsDBNull(4);
                    existingCashReceived = reader.IsDBNull(5) ? null : reader.GetDecimal(5);
                    existingChangeAmount = reader.IsDBNull(6) ? null : reader.GetDecimal(6);
                }
            }

            using var findUser = new SqlCommand("SELECT UserId FROM dbo.Users WITH (UPDLOCK, HOLDLOCK) WHERE Username=@Username", connection, transaction);
            findUser.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
            var userResult = findUser.ExecuteScalar();
            int userId;
            if (userResult is null)
            {
                if (existingOrder.HasValue) throw new CheckoutConflictException("Không thể xác nhận nhân viên của hóa đơn.");
                var user = new User { Username = username, FullName = username, Role = User.FindFirstValue(ClaimTypes.Role) ?? "Cashier" };
                user.PasswordHash = new PasswordHasher<User>().HashPassword(user, Guid.NewGuid().ToString("N"));
                using var createUser = new SqlCommand("INSERT INTO dbo.Users (Username, FullName, PasswordHash, Role) OUTPUT INSERTED.UserId VALUES (@Username,@FullName,@PasswordHash,@Role)", connection, transaction);
                createUser.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = user.Username;
                createUser.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = user.FullName;
                createUser.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = user.PasswordHash;
                createUser.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = user.Role;
                userId = (int)createUser.ExecuteScalar()!;
            }
            else userId = (int)userResult;

            if (existingOrder.HasValue)
            {
                if (existingUser != userId || existingCustomer != request.CustomerId || existingPoints is null)
                    throw new CheckoutConflictException("Mã yêu cầu đã được dùng cho hóa đơn khác.");
                if (cancelled) throw new CheckoutConflictException("Hóa đơn của yêu cầu này đã được hủy.");
                if (existingCashReceived != request.CashReceived)
                    throw new CheckoutConflictException("Mã yêu cầu đã được dùng với số tiền khách đưa khác.");
                using var details = new SqlCommand("SELECT ProductId, Quantity, UnitPrice FROM dbo.OrderDetails WHERE OrderId=@Id ORDER BY ProductId", connection, transaction);
                details.Parameters.Add("@Id", SqlDbType.Int).Value = existingOrder.Value;
                var actual = new List<(int Id, int Quantity, decimal Price)>();
                using (var reader = details.ExecuteReader())
                    while (reader.Read()) actual.Add((reader.GetInt32(0), reader.GetInt32(1), reader.GetDecimal(2)));
                var expected = request.Items.OrderBy(i => i.ProductId).Select(i => (i.ProductId, i.Quantity, i.ExpectedUnitPrice)).ToList();
                if (!actual.SequenceEqual(expected)) throw new CheckoutConflictException("Mã yêu cầu đã được dùng với giỏ hàng khác.");
                var existingTotal = actual.Sum(i => i.Quantity * i.Price);
                transaction.Commit();
                return Ok(new { success = true, orderId = existingOrder.Value, finalAmount = existingTotal,
                    totalItems = actual.Sum(i => (long)i.Quantity), rewardPointsAdded = existingPoints.Value,
                    cashReceived = existingCashReceived, changeAmount = existingChangeAmount, alreadyProcessed = true });
            }

            if (request.CashReceived is null || request.CashReceived < 0 || request.CashReceived > 9999999999999999.99m || decimal.Round(request.CashReceived.Value, 2) != request.CashReceived)
            {
                transaction.Rollback();
                return BadRequest(new { message = "Cần nhập số tiền khách đưa hợp lệ trước khi thanh toán." });
            }
            decimal total = 0;
            foreach (var item in request.Items.OrderBy(i => i.ProductId))
            {
                using var update = new SqlCommand("UPDATE dbo.Products SET StockQuantity=StockQuantity-@Quantity OUTPUT INSERTED.Price WHERE ProductId=@Id AND StockQuantity>=@Quantity AND Price=@Price", connection, transaction);
                update.Parameters.Add("@Id", SqlDbType.Int).Value = item.ProductId;
                update.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                var price = update.Parameters.Add("@Price", SqlDbType.Decimal);
                price.Precision = 18; price.Scale = 2; price.Value = item.ExpectedUnitPrice;
                var actualPrice = update.ExecuteScalar();
                if (actualPrice is null) throw new CheckoutConflictException($"Sản phẩm {item.ProductId} không tồn tại, không đủ tồn kho hoặc đã đổi giá. Hãy tải lại giỏ hàng.");
                total = checked(total + item.Quantity * (decimal)actualPrice);
            }

            if (request.CashReceived.Value < total)
                throw new CheckoutConflictException("Tiền khách đưa chưa đủ thanh toán.");
            var changeAmount = request.CashReceived.Value - total;

            var points = request.CustomerId.HasValue ? decimal.Floor(total / 10000m) : 0m;
            if (points > 1000000) throw new CheckoutConflictException("Điểm thưởng vượt giới hạn cho phép.");
            var awarded = (int)points;
            if (request.CustomerId.HasValue)
            {
                using var updateCustomer = new SqlCommand("UPDATE dbo.Customers SET RewardPoints=RewardPoints+@Points, MembershipRank=CASE WHEN RewardPoints+@Points>=200 THEN N'Bạch Kim' WHEN RewardPoints+@Points>=100 THEN N'Vàng' WHEN RewardPoints+@Points>=50 THEN N'Bạc' ELSE N'Chuẩn' END WHERE CustomerId=@Id AND RewardPoints <= 1000000-@Points", connection, transaction);
                updateCustomer.Parameters.Add("@Id", SqlDbType.Int).Value = request.CustomerId.Value;
                updateCustomer.Parameters.Add("@Points", SqlDbType.Int).Value = awarded;
                if (updateCustomer.ExecuteNonQuery() != 1) throw new CheckoutConflictException("Khách hàng không tồn tại hoặc điểm thưởng vượt giới hạn.");
            }

            using var insertOrder = new SqlCommand("INSERT INTO dbo.Orders (UserId,CustomerId,SoldAt,RewardPointsAwarded,CheckoutRequestId,CashReceived,ChangeAmount) OUTPUT INSERTED.OrderId VALUES (@UserId,@CustomerId,@SoldAt,@Points,@RequestId,@CashReceived,@ChangeAmount)", connection, transaction);
            insertOrder.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
            insertOrder.Parameters.Add("@CustomerId", SqlDbType.Int).Value = (object?)request.CustomerId ?? DBNull.Value;
            insertOrder.Parameters.Add("@SoldAt", SqlDbType.DateTimeOffset).Value = DateTimeOffset.UtcNow;
            insertOrder.Parameters.Add("@Points", SqlDbType.Int).Value = awarded;
            insertOrder.Parameters.Add("@RequestId", SqlDbType.UniqueIdentifier).Value = request.RequestId;
            var cashParameter = insertOrder.Parameters.Add("@CashReceived", SqlDbType.Decimal);
            cashParameter.Precision = 18; cashParameter.Scale = 2; cashParameter.Value = request.CashReceived.Value;
            var changeParameter = insertOrder.Parameters.Add("@ChangeAmount", SqlDbType.Decimal);
            changeParameter.Precision = 18; changeParameter.Scale = 2; changeParameter.Value = changeAmount;
            var orderId = (int)insertOrder.ExecuteScalar()!;
            foreach (var item in request.Items.OrderBy(i => i.ProductId))
            {
                using var detail = new SqlCommand("INSERT INTO dbo.OrderDetails(OrderId,ProductId,Quantity,UnitPrice) VALUES (@OrderId,@ProductId,@Quantity,@Price)", connection, transaction);
                detail.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                detail.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                detail.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                var price = detail.Parameters.Add("@Price", SqlDbType.Decimal);
                price.Precision = 18; price.Scale = 2; price.Value = item.ExpectedUnitPrice;
                detail.ExecuteNonQuery();
            }
            transaction.Commit();
            return Ok(new { success = true, orderId, finalAmount = total, totalItems = request.Items.Sum(i => (long)i.Quantity), rewardPointsAdded = awarded, cashReceived = request.CashReceived.Value, changeAmount, alreadyProcessed = false });
        }
        catch (CheckoutConflictException ex)
        {
            transaction.Rollback();
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            try { transaction.Rollback(); } catch (Exception rollbackError) { logger.LogError(rollbackError, "Checkout rollback failed"); }
            logger.LogError(ex, "Checkout failed for request {RequestId}", request.RequestId);
            return StatusCode(500, new { message = "Không xác nhận được kết quả. Hãy thử lại với cùng mã yêu cầu." });
        }
    }

    [HttpDelete("cancel/{orderId:int}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Cancel(int orderId)
    {
        if (orderId <= 0) return BadRequest(new { message = "Mã hóa đơn không hợp lệ." });
        using var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            using var find = new SqlCommand("SELECT CustomerId,RewardPointsAwarded,CancelledAt FROM dbo.Orders WITH (UPDLOCK,HOLDLOCK) WHERE OrderId=@Id", connection, transaction);
            find.Parameters.Add("@Id", SqlDbType.Int).Value = orderId;
            int? customerId = null, points = null;
            var exists = false;
            var alreadyCancelled = false;
            using (var reader = find.ExecuteReader())
            {
                if (reader.Read())
                {
                    exists = true;
                    customerId = reader.IsDBNull(0) ? null : reader.GetInt32(0);
                    points = reader.IsDBNull(1) ? null : reader.GetInt32(1);
                    alreadyCancelled = !reader.IsDBNull(2);
                }
            }
            if (!exists) { transaction.Rollback(); return NotFound(new { message = "Không tìm thấy hóa đơn." }); }
            if (alreadyCancelled) { transaction.Commit(); return Ok(new { success = true, message = "Hóa đơn đã được hủy trước đó.", alreadyCancelled = true }); }
            if (points is null) throw new CheckoutConflictException("Hóa đơn cũ không có thông tin điểm và tồn kho để hoàn tác an toàn.");

            using var selectDetails = new SqlCommand("SELECT ProductId,Quantity FROM dbo.OrderDetails WHERE OrderId=@Id ORDER BY ProductId", connection, transaction);
            selectDetails.Parameters.Add("@Id", SqlDbType.Int).Value = orderId;
            var details = new List<(int ProductId, int Quantity)>();
            using (var reader = selectDetails.ExecuteReader())
                while (reader.Read()) details.Add((reader.GetInt32(0), reader.GetInt32(1)));
            if (details.Count == 0) throw new CheckoutConflictException("Hóa đơn không có chi tiết sản phẩm.");

            foreach (var item in details)
            {
                using var restore = new SqlCommand("UPDATE dbo.Products SET StockQuantity=StockQuantity+@Quantity WHERE ProductId=@Id AND StockQuantity <= 2147483647-@Quantity", connection, transaction);
                restore.Parameters.Add("@Id", SqlDbType.Int).Value = item.ProductId;
                restore.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                if (restore.ExecuteNonQuery() != 1) throw new CheckoutConflictException("Không thể hoàn tồn kho sản phẩm.");
            }
            if (customerId.HasValue)
            {
                using var deduct = new SqlCommand("UPDATE dbo.Customers SET RewardPoints=RewardPoints-@Points, MembershipRank=CASE WHEN RewardPoints-@Points>=200 THEN N'Bạch Kim' WHEN RewardPoints-@Points>=100 THEN N'Vàng' WHEN RewardPoints-@Points>=50 THEN N'Bạc' ELSE N'Chuẩn' END WHERE CustomerId=@Id AND RewardPoints>=@Points", connection, transaction);
                deduct.Parameters.Add("@Id", SqlDbType.Int).Value = customerId.Value;
                deduct.Parameters.Add("@Points", SqlDbType.Int).Value = points.Value;
                if (deduct.ExecuteNonQuery() != 1) throw new CheckoutConflictException("Không đủ điểm thưởng để hoàn tác hóa đơn.");
            }
            using var markCancelled = new SqlCommand("UPDATE dbo.Orders SET CancelledAt=@CancelledAt WHERE OrderId=@Id", connection, transaction);
            markCancelled.Parameters.Add("@Id", SqlDbType.Int).Value = orderId;
            markCancelled.Parameters.Add("@CancelledAt", SqlDbType.DateTimeOffset).Value = DateTimeOffset.UtcNow;
            markCancelled.ExecuteNonQuery();
            transaction.Commit();
            return Ok(new { success = true, message = "Đã hủy hóa đơn và hoàn tồn kho." });
        }
        catch (CheckoutConflictException ex)
        {
            transaction.Rollback();
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            try { transaction.Rollback(); } catch (Exception rollbackError) { logger.LogError(rollbackError, "Cancellation rollback failed"); }
            logger.LogError(ex, "Cancellation failed for order {OrderId}", orderId);
            return StatusCode(500, new { message = "Không thể hủy hóa đơn. Hãy kiểm tra trạng thái trước khi thử lại." });
        }
    }

    private sealed class CheckoutConflictException(string message) : Exception(message);
}
