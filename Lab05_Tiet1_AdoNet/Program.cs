using System.Text;
using Lab05_Tiet1_AdoNet.Exercises;
using Microsoft.Data.SqlClient;

Console.OutputEncoding = Encoding.UTF8;
var connectionString = Environment.GetEnvironmentVariable("ANLAC_SQL_CONNECTION")
    ?? "Server=localhost;Database=MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;";

while (true)
{
    Console.WriteLine("\n--- THỰC HÀNH ADO.NET - BUỔI 5 ---");
    Console.WriteLine("1. Đếm sản phẩm (ExecuteScalar)");
    Console.WriteLine("2. Cập nhật tồn kho (ExecuteNonQuery)");
    Console.WriteLine("3. Xem danh sách sản phẩm (SqlDataReader)");
    Console.WriteLine("4. Minh họa Commit và Rollback (SqlTransaction)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn bài: ");
    var choice = Console.ReadLine()?.Trim();
    if (choice is null or "0") break;

    try
    {
        switch (choice)
        {
            case "1": Bai1_DemSanPham_Scalar.Run(connectionString); break;
            case "2": Bai2_CapNhatTonKho_NonQuery.Run(connectionString); break;
            case "3": Bai3_DocDanhSach_DataReader.Run(connectionString); break;
            case "4": Bai4_GiaoDich_SqlTransaction.Run(connectionString); break;
            default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
        }
    }
    catch (SqlException ex)
    {
        Console.WriteLine($"Không thể thực hiện thao tác SQL Server: {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Không thể hoàn tất bài thực hành: {ex.Message}");
    }
}
