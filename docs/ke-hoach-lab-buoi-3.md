# Kế hoạch thực hành buổi 3

## Mục tiêu nghiệm thu

Chuyển danh mục và khách hàng sang SQL Server bằng EF Core Code-First. Thao tác từ Swagger và WinForms phải được lưu sau khi khởi động lại API. Giữ đăng nhập JWT, phân quyền và các endpoint hiện có.

## Hiện trạng

- API .NET 8 có Category, Customer, CRUD và tìm kiếm, hiện dùng danh sách trong RAM. WinForms đã có hai màn hình và gọi API qua `https://localhost:7041/api/`.
- File project chưa khai báo ba gói EF Core. Máy có các SQL Server instance đã đăng ký, nhưng trạng thái dịch vụ và quyền kết nối chưa được xác nhận.
- Tài liệu quy định sáu bảng Users, Categories, Products, Customers, Orders, OrderDetails. Buổi 3 thực hiện Categories, Products và bài mở rộng Customers. Các bảng còn lại thuộc phát triển tiếp theo.
- Script SQLite trong `database/an-lac-demo.sql` là bản phác thảo độc lập. Cần chuyển đổi và thống nhất tên bảng với thiết kế của bài giảng trước khi dùng cho SQL Server.

## Thứ tự thực hiện

1. Xác nhận instance đang chạy và đăng nhập bằng Windows Authentication. Kiểm tra quyền tạo cơ sở dữ liệu và liệu `MiniSupermarketDb` đã tồn tại. Chọn cơ sở dữ liệu thực hành riêng nếu tên này đang chứa dữ liệu khác. Không thay đổi mật khẩu SQL Server.
2. Cài `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools` và `Microsoft.EntityFrameworkCore.Design` cùng phiên bản 8.0.x vào project API. Kiểm tra `PackageReference` và build thành công.
3. Tạo `SupermarketDbContext`, ánh xạ Category và Product, quan hệ một-nhiều, identity, độ dài chuỗi và giá decimal(18,2). Nạp 5 danh mục. Có thể dùng tên danh mục chay phù hợp đề tài và ghi rõ thay đổi khi báo cáo.
4. Khai báo connection string phù hợp instance thực tế và đăng ký `UseSqlServer` trong `Program.cs`. Chạy `Add-Migration InitialCreateDatabase`, kiểm tra migration rồi `Update-Database` trên cơ sở dữ liệu thực hành. Xác nhận hai bảng và 5 danh mục trong SSMS.
5. Chuyển CategoriesController sang EF Core async, giữ các route, JWT, quyền xóa Admin và kiểm tra đầu vào. Xử lý rõ trường hợp xóa danh mục đã có sản phẩm. Đối chiếu hành vi tìm kiếm hoa/thường theo collation SQL Server.
6. Mở rộng Customer, bổ sung DbSet và ba khách hàng mẫu theo bài giảng. Tạo `Add-Migration AddCustomersTable`, áp dụng và kiểm tra schema, dữ liệu. Điều chỉnh giới hạn Address hiện tại 250 ký tự theo bài giảng 200 ký tự, cân nhắc dữ liệu cũ trước migration.
7. Chuyển CustomersController sang EF Core async, giữ route, validation, tìm theo tên hoặc điện thoại, quyền xóa Admin và phản hồi 409 khi số điện thoại trùng. Ràng buộc duy nhất ở cơ sở dữ liệu để xử lý các yêu cầu đồng thời.
8. Build và kiểm thử Swagger, SSMS, WinForms theo bảng bên dưới. Cập nhật README bằng cách chạy, cấu hình, migrations và tài khoản demo. Chuẩn bị commit và push theo hướng dẫn môn học sau khi kiểm tra nội dung cần nộp.

## Bảng kiểm thử và minh chứng

| Phần | Thao tác | Kết quả |
|---|---|---|
| Migration | Kiểm tra lịch sử và bảng trong SSMS | Categories, Products, Customers cùng dữ liệu seed xuất hiện |
| Swagger danh mục | Đăng nhập, GET, tìm kiếm, POST, PUT, DELETE | Trả mã phù hợp, SQL Server phản ánh thay đổi |
| Swagger khách hàng | CRUD, tìm theo tên và số điện thoại, thử số trùng | Kết quả đúng, số trùng trả 409 |
| Phân quyền | Gọi không token, Cashier và Admin | 401 khi thiếu token, Cashier bị 403 khi xóa, Admin được xóa |
| WinForms | Thêm, sửa, tìm, xóa danh mục và khách hàng bằng Admin | Giao diện đồng bộ với SQL Server |
| Lưu bền vững | Đóng WinForms và API, khởi động lại | Thay đổi vẫn xuất hiện trong ứng dụng và SSMS |
| Bàn giao | Kiểm tra solution, migrations, README và GitHub | Clone và chạy được theo hướng dẫn |

Bài giảng phân bổ mỗi phần 2 điểm cho Swagger danh mục, WinForms danh mục, migration và Swagger khách hàng, WinForms khách hàng, và cập nhật GitHub/README.
