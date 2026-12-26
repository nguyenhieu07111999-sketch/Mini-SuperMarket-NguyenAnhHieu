using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises;

public static class Bai3_DocDanhSach_DataReader
{
    public static void Run(string connectionString)
    {
        const string sql = "SELECT ProductId, Barcode, ProductName, Price, StockQuantity FROM dbo.Products ORDER BY ProductId";
        using var connection = new SqlConnection(connectionString);
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();

        Console.WriteLine($"{ "Mã",-5} | { "Mã vạch",-12} | { "Tên sản phẩm",-30} | { "Giá",12} | { "Tồn",5}");
        var count = 0;
        while (reader.Read())
        {
            var id = reader.GetInt32(0);
            var barcode = reader.IsDBNull(1) ? "" : reader.GetString(1);
            var name = reader.IsDBNull(2) ? "" : reader.GetString(2);
            var price = reader.IsDBNull(3) ? 0m : reader.GetDecimal(3);
            var stock = reader.IsDBNull(4) ? 0 : reader.GetInt32(4);
            Console.WriteLine($"{id,-5} | {barcode,-12} | {name,-30} | {price,12:N0} | {stock,5}");
            count++;
        }
        Console.WriteLine($"Đã đọc {count} sản phẩm.");
    }
}
