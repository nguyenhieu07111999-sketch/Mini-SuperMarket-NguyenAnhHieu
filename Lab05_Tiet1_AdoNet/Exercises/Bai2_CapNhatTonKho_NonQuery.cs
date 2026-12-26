using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai2_CapNhatTonKho_NonQuery
{
    public static void Run(string connectionString)
    {
        Console.Write("Mã sản phẩm: ");
        if (!int.TryParse(Console.ReadLine(), out var productId) || productId <= 0)
        {
            Console.WriteLine("Mã sản phẩm phải là số nguyên dương.");
            return;
        }

        Console.Write("Số lượng tồn kho mới: ");
        if (!int.TryParse(Console.ReadLine(), out var stock) || stock < 0)
        {
            Console.WriteLine("Số lượng tồn kho phải là số nguyên không âm.");
            return;
        }

        using var connection = new SqlConnection(connectionString);
        using var command = new SqlCommand("UPDATE dbo.Products SET StockQuantity = @Stock WHERE ProductId = @Id", connection);
        command.Parameters.Add("@Stock", SqlDbType.Int).Value = stock;
        command.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
        connection.Open();
        var affected = command.ExecuteNonQuery();
        Console.WriteLine(affected == 0
            ? $"Không tìm thấy sản phẩm có mã {productId}."
            : $"Đã cập nhật tồn kho sản phẩm {productId} thành {stock} ({affected} dòng). ");
    }
}
