using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai4_GiaoDich_SqlTransaction
{
    public static void Run(string connectionString)
    {
        using var connection = new SqlConnection(connectionString);
        connection.Open();

        // Bảng tạm chỉ tồn tại trong phiên kết nối này, dùng để minh họa Commit.
        using (var createTable = new SqlCommand("CREATE TABLE #CommitDemo (Value int NOT NULL)", connection))
        {
            createTable.ExecuteNonQuery();
        }
        using (var transaction = connection.BeginTransaction())
        {
            try
            {
                using var insert = new SqlCommand("INSERT INTO #CommitDemo (Value) VALUES (@Value)", connection, transaction);
                insert.Parameters.Add("@Value", SqlDbType.Int).Value = 1;
                insert.ExecuteNonQuery();
                transaction.Commit();
            }
            catch (Exception ex)
            {
                try
                {
                    transaction.Rollback();
                }
                catch (Exception rollbackError)
                {
                    throw new InvalidOperationException("Không thể xác nhận Rollback bảng tạm.", new AggregateException(ex, rollbackError));
                }
                throw;
            }
        }
        using (var count = new SqlCommand("SELECT COUNT(*) FROM #CommitDemo", connection))
        {
            Console.WriteLine($"Commit: bảng tạm có {count.ExecuteScalar()} dòng trong phiên hiện tại.");
        }

        const int productId = 1;
        const int quantity = 5;
        int originalStock;
        using (var transaction = connection.BeginTransaction())
        {
            try
            {
                using var read = new SqlCommand("SELECT StockQuantity FROM dbo.Products WITH (UPDLOCK, ROWLOCK) WHERE ProductId = @Id", connection, transaction);
                read.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
                var currentStock = read.ExecuteScalar();
                if (currentStock is null || currentStock is DBNull)
                    throw new InvalidOperationException($"Không tìm thấy sản phẩm {productId}.");
                originalStock = Convert.ToInt32(currentStock);

                using var update = new SqlCommand(
                    "UPDATE dbo.Products SET StockQuantity = StockQuantity - @Quantity WHERE ProductId = @Id AND StockQuantity >= @Quantity",
                    connection, transaction);
                update.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
                update.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
                if (update.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException($"Sản phẩm {productId} không đủ {quantity} đơn vị để thử nghiệm.");

                Console.WriteLine($"Trong giao dịch: sản phẩm {productId} tạm giảm từ {originalStock} xuống {originalStock - quantity}.");
                throw new InvalidOperationException("Giả lập sản phẩm thứ hai không đủ tồn kho.");
            }
            catch (Exception ex)
            {
                try
                {
                    transaction.Rollback();
                    Console.WriteLine($"Đã Rollback: {ex.Message}");
                }
                catch (Exception rollbackError)
                {
                    throw new InvalidOperationException("Không thể xác nhận Rollback giao dịch.", new AggregateException(ex, rollbackError));
                }
            }
        }

        using var verify = new SqlCommand("SELECT StockQuantity FROM dbo.Products WHERE ProductId = @Id", connection);
        verify.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
        var remaining = verify.ExecuteScalar();
        Console.WriteLine(remaining is null or DBNull
            ? $"Không tìm thấy sản phẩm {productId} để đối chiếu."
            : $"Sau Rollback: tồn kho sản phẩm {productId} = {remaining}.");
    }
}
