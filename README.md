# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Nội dung:** Xây dựng Web API, ứng dụng WinForms và thực hành ADO.NET đến Buổi 5

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, JWT Bearer, EF Core 8, SQL Server, Data Annotations, LINQ bất đồng bộ
* **Frontend:** Windows Forms App (.NET 8.0), đăng nhập JWT, quản lý token dùng chung và `System.Net.Http.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore`) với nút Authorize cho Bearer JWT
* **Môi trường phát triển:** Visual Studio 2022 / 2026

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-hotensinhvien/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   ├── Customer.cs                 # Thực thể Khách hàng thân thiết
│   │   └── Product.cs                  # Thực thể sản phẩm
│   ├── Data/                           # DbContext và dữ liệu mẫu
│   ├── Migrations/                     # Migration tạo bảng SQL Server
│   ├── Controllers/
│   │   ├── AuthController.cs           # Đăng nhập và cấp JWT cho Admin/Cashier
│   │   ├── CategoriesController.cs     # API CRUD, yêu cầu JWT và endpoint thử role
│   │   └── CustomersController.cs      # CRUD, validation; chỉ Admin được xóa
│   └── Program.cs                      # JWT Bearer, authorization middleware & Swagger
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── FormLogin.cs                    # Màn hình đăng nhập
│   ├── SessionManager.cs               # Lưu token/role và HttpClient dùng chung
│   ├── FormCategoryManagement.cs       # CRUD danh mục có Bearer token
│   └── FormCustomerManagement.cs       # CRUD khách hàng, khóa nút xóa với Cashier
│
└── README.md                           # Tài liệu mô tả dự án
```

## 🗄️ 4. Cơ sở dữ liệu SQL Server và EF Core


API dùng SQL Server tại `localhost` với Windows Authentication và cơ sở dữ liệu `MiniSupermarketDb`. Sửa `ConnectionStrings:DefaultConnection` trong `MiniSupermarket.API/appsettings.json` nếu tên instance khác. Trong Package Manager Console, chọn project `MiniSupermarket.API` và chạy `Update-Database` để áp dụng migration. Migration tạo ba bảng Categories, Products, Customers cùng năm danh mục chay và ba khách hàng mẫu. Các thao tác danh mục và khách hàng dùng truy vấn EF Core bất đồng bộ, dữ liệu được giữ khi khởi động lại API.

`Data/DemoDataSeeder.cs` khai báo dữ liệu mẫu cho sáu bảng bằng `HasData`. Migration `SeedSixTables` chứa các lệnh thêm dữ liệu. Trên cơ sở dữ liệu mới, chạy `Update-Database` trong Package Manager Console để áp dụng các migration. Trên cơ sở dữ liệu đã nạp dữ liệu mẫu bằng seeder cũ, migration này cần được xử lý trùng khóa trước khi áp dụng.

Migration `AddSalesTables` tạo thêm `Users`, `Orders` và `OrderDetails`. Dữ liệu `HasData` có 15 nhân viên mẫu, 15 hóa đơn mẫu và 15 dòng chi tiết. Các hóa đơn là dữ liệu minh họa và tồn kho trong Products là tồn hiện tại. Tài khoản thực hành trong AuthController dùng cho kiểm thử vai trò. Tài khoản mới được quản trị viên tạo qua API dùng mật khẩu băm trong bảng Users.

## 🚀 5. Hướng dẫn chạy dự án

Cách chạy đồng thời hai project trên Visual Studio:

1. Mở tệp `.sln`, nhấp chuột phải vào Solution và chọn **Properties**.
2. Chọn **Startup Project** → **Multiple startup projects**.
3. Đặt **Action** là **Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
4. Chọn **Apply** → **OK**, sau đó nhấn **F5** để chạy API và WinForms.

API mặc định dùng `https://localhost:7041` theo `MiniSupermarket.API/Properties/launchSettings.json`; WinForms gọi `https://localhost:7041/api/`. Nếu cổng HTTPS thay đổi, cập nhật `ApiClientService` trong `SessionManager.cs`.

## 🔐 6. Đăng nhập, phân quyền và kiểm thử Swagger


Tài khoản demo (chỉ dùng cho bài thực hành):
* Admin: `admin01` / `123456`
* Thu ngân: `cashier01` / `123456`
* Thủ kho: `ware01` / `123456`

Trong Swagger, đăng nhập tại `POST /api/auth/login`, sao chép trường `token`, nhấn **Authorize** và dán token. Thử các kết quả:
* Không token gọi `GET /api/categories` hoặc `GET /api/customers` → `401 Unauthorized`.
* Token Cashier gọi `GET /api/products/barcode/AL0001` → `200`; gọi `GET /api/categories` hoặc `GET /api/reports/daily?date=2026-01-01` → `403`.
* Token Admin gọi `GET /api/categories/admin-dashboard` → `200`.
* Token Cashier gọi `DELETE /api/categories/{id}` hoặc `DELETE /api/customers/{id}` → `403`; giao diện WinForms khóa cả hai nút Xóa.
* Token Admin gọi `DELETE /api/categories/{id}` hoặc `DELETE /api/customers/{id}` → `204`.
* Token Cashier gọi `GET/POST/PUT /api/customers` → được phép; dữ liệu Customer sai Data Annotations → `400`.
* Trong WinForms, chọn **Đăng xuất** trên màn hình quản lý để xóa phiên và trở về màn hình đăng nhập.

Dữ liệu danh mục và khách hàng lưu trong SQL Server qua EF Core. Tài khoản và khóa JWT là cấu hình demo, không sử dụng cho môi trường production.

## 🖥️ 7. Giao diện và chức năng


Sau khi đăng nhập, `FormMainShell` hiển thị sidebar và nhúng từng màn hình vào vùng làm việc. Admin có sáu mục, Cashier có POS và Khách hàng, Warehouse có Danh mục và Sản phẩm. API cũng kiểm tra vai trò cho dữ liệu tương ứng. Màn hình sản phẩm cho phép tải, thêm, sửa và xóa. POS hỗ trợ tìm theo mã vạch, lập giỏ, tra khách hàng, tính tiền thừa và thanh toán. Báo cáo nhanh chỉ dành cho Admin, tính theo ngày tại múi giờ UTC+7. Khóa tài khoản chưa được triển khai.

Khi sửa sản phẩm, nếu tồn kho đã thay đổi kể từ lúc tải danh sách, API từ chối cập nhật và yêu cầu tải lại để tránh ghi đè số lượng vừa bán. Điểm và hạng khách hàng do hệ thống quản lý, không chỉnh trực tiếp trên màn hình khách hàng.

Để nghiệm thu, đăng nhập Swagger, thử CRUD và tìm kiếm trên `/api/categories` và `/api/customers`, sau đó đối chiếu trong SSMS. Trên WinForms, thử thêm, sửa, tìm và xóa bằng Admin, khởi động lại API và ứng dụng rồi tải lại danh sách. Cashier không có quyền xóa. Danh mục có sản phẩm sẽ trả về 409 khi xóa.

## 🧪 8. Thực hành Buổi 5

### Buổi 5 — Tiết 1: ADO.NET


Project `Lab05_Tiet1_AdoNet` là ứng dụng console thực hành SQL Server qua `Microsoft.Data.SqlClient`. Từ thư mục solution, chạy `dotnet run --project Lab05_Tiet1_AdoNet` rồi chọn một bài:

1. Đếm sản phẩm bằng `ExecuteScalar()`.
2. Cập nhật tồn kho theo mã sản phẩm bằng `ExecuteNonQuery()` và `SqlParameter`. Bài này ghi trực tiếp vào bảng `Products`.
3. Đọc danh sách sản phẩm bằng `SqlDataReader` và `ExecuteReader()`.

Mặc định chương trình dùng Windows Authentication với `localhost` và `MiniSupermarketDb`. Có thể đặt biến môi trường `ANLAC_SQL_CONNECTION` nếu cần dùng instance hoặc cơ sở dữ liệu khác. Khi kết thúc, chọn `0`. Các bài tập dùng `using` để giải phóng kết nối và đối tượng đọc.

### Buổi 5 — Tiết 2: Tra cứu sản phẩm bằng ADO.NET


Trong Swagger, đăng nhập qua `POST /api/auth/login` rồi dùng nút **Authorize** với token nhận được. Controller `AdoProduct` có các API sau:

| Phương thức | Chức năng | Vai trò |
|---|---|---|
| `GET /api/ado-products/barcode/AL0001` | Tìm một sản phẩm bằng `SqlDataReader`; mã không tồn tại trả `404` | Admin, Cashier, Warehouse |
| `GET /api/ado-products/disconnected-cache` | Dùng `SqlDataAdapter` nạp `DataTable` rồi trả bản chụp danh sách | Admin, Warehouse |
| `GET /api/ado-products/filter-stock?minStock=15` | Tìm sản phẩm có tồn kho nhỏ hơn hoặc bằng 15 | Admin, Warehouse |
| `GET /api/ado-products/count-by-category` | Đếm sản phẩm theo danh mục bằng `DataTable` | Admin, Warehouse |

Màn hình POS dùng API ADO.NET để tra mã vạch; API sản phẩm EF Core vẫn phục vụ màn hình quản lý. `disconnected-cache` tạo bản chụp mới cho mỗi yêu cầu, và không tự đồng bộ khi dữ liệu sau đó thay đổi.

POS hiển thị danh sách sản phẩm qua `GET /api/ado-products/pos-catalog` cho Admin và Cashier. Nhấp đúp một sản phẩm trong danh sách, hoặc nhập mã vạch rồi nhấn Enter hay **Thêm theo mã vạch**, để đưa hàng vào giỏ. Nút **Tải lại** làm mới danh sách, và mỗi lần thêm hàng ứng dụng tra lại giá cùng tồn kho từ API mã vạch.

Trong giỏ hàng, nhấn **−** hoặc **+** ở dòng sản phẩm để điều chỉnh số lượng. Số lượng tối thiểu là 1; dùng **Bỏ sản phẩm đã chọn** để xóa dòng. Khi tăng, ứng dụng kiểm tra lại giá và tồn kho; khi thanh toán, API tiếp tục kiểm tra tồn kho để xử lý trường hợp dữ liệu thay đổi đồng thời.

### Buổi 5 — Tiết 3: Stored procedure và báo cáo


Trong SSMS, kết nối SQL Server, chọn `MiniSupermarketDb` và chạy `database/lab05_tiet3_reports.sql` để tạo ba stored procedure. Script dùng `CREATE OR ALTER`, có thể chạy lại sau khi cập nhật thủ tục. Sau khi đăng nhập Admin trên Swagger, kiểm tra:

| API | Nội dung |
|---|---|
| `GET /api/reports/revenue-by-cashier` | Tổng số hóa đơn và doanh thu theo nhân viên lập đơn |
| `GET /api/reports/revenue-by-date-range?fromDate=2026-01-01&toDate=2026-01-15` | Báo cáo theo ngày bắt đầu và ngày kết thúc, tính cả hai ngày theo UTC+7 |
| `GET /api/reports/top-products` | Năm sản phẩm có số lượng bán cao nhất |

API dùng `SqlCommand` với `CommandType.StoredProcedure` và `SqlDataReader`. Doanh thu tính từ `Quantity * UnitPrice` tại các dòng `OrderDetails`; hóa đơn có nhiều dòng vẫn được đếm một lần. Báo cáo gồm người lập đơn có trong dữ liệu, kể cả Admin. Báo cáo hiện chưa thống kê điểm thưởng đã cấp theo từng đơn. Màn hình **Báo cáo doanh thu** của Admin cũng có các nút tra cứu tương ứng. 15 hóa đơn ban đầu là dữ liệu minh họa.

### Buổi 5 — Tiết 4: Giao dịch SQL


Chạy `dotnet run --project Lab05_Tiet1_AdoNet` và chọn `4`. Bài thực hành minh họa `Commit` bằng một bảng tạm trong phiên kết nối, sau đó tạm trừ 5 đơn vị của sản phẩm 1 và giả lập lỗi để gọi `Rollback`. Chương trình đọc lại tồn kho sau khi hoàn tác. Bài thử cần sản phẩm 1 có ít nhất 5 đơn vị.

Trong SSMS, đối chiếu bằng `SELECT ProductId, StockQuantity FROM dbo.Products WHERE ProductId = 1;` trước và sau khi chạy. Mỗi lệnh tham gia giao dịch đều được gắn với `SqlTransaction` tương ứng. Thanh toán POS đa bảng thuộc tiết 5.

### Buổi 5 — Tiết 5: Thanh toán và giao dịch


- Đăng nhập bằng tài khoản Admin hoặc Cashier, mở **Bán hàng**, nhập mã vạch rồi nhấn Enter để thêm sản phẩm. Nếu khách muốn tích điểm, hỏi số điện thoại, nhập số và nhấn **Tìm khách hàng** để xác nhận. Nếu khách không muốn tích điểm, để trống số điện thoại để bán cho khách vãng lai. Nhập đủ tiền khách đưa và nhấn **Thanh toán** hoặc F9.
- `POST /api/checkout` dùng ADO.NET `SqlTransaction` để tạo hóa đơn và chi tiết, trừ tồn kho và cộng 1 điểm cho mỗi 10.000 đồng nếu có khách hàng. Yêu cầu thanh toán mới cần có `cashReceived` là tiền khách đưa; API kiểm tra đủ tiền và lưu `CashReceived`, `ChangeAmount` trên hóa đơn. Giá và tồn kho được kiểm tra lại trên máy chủ; nếu một bước thất bại, toàn bộ giao dịch được hoàn tác.
- Trước khi thanh toán, POS hiển thị tổng tiền, tiền khách đưa và tiền trả khách để xác nhận; sau khi hoàn tất, thông báo hiển thị các số tiền theo mã hóa đơn. Admin xem lại trong **Báo cáo doanh thu → Danh sách hóa đơn**. Hóa đơn cũ chưa lưu số tiền này sẽ hiển thị trống, vì không có dữ liệu để khôi phục.
- Quy ước hạng để thực hành: dưới 50 điểm là Chuẩn, từ 50 là Bạc, từ 100 là Vàng và từ 200 là Bạch Kim. Thanh toán và hủy đơn đều tính lại hạng theo điểm sau giao dịch. Khách mới có 0 điểm.
- Nếu mất kết nối khi đang thanh toán, đăng nhập lại bằng cùng tài khoản và nhấn **Kiểm tra lại thanh toán**. Ứng dụng gửi lại cùng mã yêu cầu để tránh lập trùng hóa đơn; yêu cầu của hóa đơn đã hủy sẽ bị từ chối.
- Admin mở **Báo cáo doanh thu** → **Danh sách hóa đơn**, chọn một dòng rồi nhấn **Hủy hóa đơn đã chọn**. API `DELETE /api/checkout/cancel/{orderId}` hoàn tồn kho, trừ điểm và đánh dấu thời gian hủy trong một giao dịch. Hóa đơn và chi tiết vẫn được giữ để tra cứu, nhưng không tính vào báo cáo doanh thu. Hóa đơn mẫu/cũ không lưu điểm đã cộng nên không được phép hủy.
- Với máy khác, sau khi cấu hình chuỗi kết nối SQL Server trong API, chạy `Update-Database` trong Package Manager Console với Default project là `MiniSupermarket.API`, rồi khởi động lại API và WinForms. Lệnh `Add-Migration` chỉ tạo migration, `Update-Database` mới áp dụng lên cơ sở dữ liệu.

Kiểm tra bằng SSMS: trước khi thanh toán, xem `SELECT ProductId, ProductName, StockQuantity FROM dbo.Products;` và `SELECT CustomerId, CustomerName, RewardPoints FROM dbo.Customers;`. Sau khi thanh toán, nhấn **Refresh** nếu cần và chạy thêm `SELECT TOP (20) * FROM dbo.Orders ORDER BY OrderId DESC;` cùng `SELECT * FROM dbo.OrderDetails WHERE OrderId = <mã_hóa_đơn>;` (thay `<mã_hóa_đơn>` bằng số hiển thị). Đối chiếu tồn kho giảm, số điểm tăng và chi tiết hóa đơn. Thử mua vượt tồn kho để xác nhận không tạo hóa đơn và các số liệu không đổi.

## 👨‍💻 9. Tác giả

Họ tên sinh viên: [Nguyễn Anh Hiếu]
Mã sinh viên: [2124110324]
Lớp học phần: [Lớp E]
