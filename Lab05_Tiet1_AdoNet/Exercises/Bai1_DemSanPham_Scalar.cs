using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai1_DemSanPham_Scalar
{
    public static void Run(string connectionString)
    {
        using var connection = new SqlConnection(connectionString);
        using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.Products", connection);
        connection.Open();
        var count = Convert.ToInt32(command.ExecuteScalar());
        Console.WriteLine($"Tổng số sản phẩm: {count}");
    }
}
