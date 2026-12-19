# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 4 – WinForms Shell, phân quyền và các màn hình nghiệp vụ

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

## 🔐 4. Đăng nhập, phân quyền và kiểm thử Swagger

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

### SQL Server và EF Core

API dùng SQL Server tại `localhost` với Windows Authentication và cơ sở dữ liệu `MiniSupermarketDb`. Sửa `ConnectionStrings:DefaultConnection` trong `MiniSupermarket.API/appsettings.json` nếu tên instance khác. Trong Package Manager Console, chọn project `MiniSupermarket.API` và chạy `Update-Database` để áp dụng migration. Migration tạo ba bảng Categories, Products, Customers cùng năm danh mục chay và ba khách hàng mẫu. Các thao tác danh mục và khách hàng dùng truy vấn EF Core bất đồng bộ, dữ liệu được giữ khi khởi động lại API.

`Data/DemoDataSeeder.cs` khai báo dữ liệu mẫu cho sáu bảng bằng `HasData`. Migration `SeedSixTables` chứa các lệnh thêm dữ liệu. Trên cơ sở dữ liệu mới, chạy `Update-Database` trong Package Manager Console để áp dụng các migration. Trên cơ sở dữ liệu đã nạp dữ liệu mẫu bằng seeder cũ, migration này cần được xử lý trùng khóa trước khi áp dụng.

Migration `AddSalesTables` tạo thêm `Users`, `Orders` và `OrderDetails`. Dữ liệu `HasData` có 15 nhân viên mẫu, 15 hóa đơn mẫu và 15 dòng chi tiết. Các hóa đơn là dữ liệu minh họa và tồn kho trong Products là tồn hiện tại. Tài khoản thực hành trong AuthController dùng cho kiểm thử vai trò. Tài khoản mới được quản trị viên tạo qua API dùng mật khẩu băm trong bảng Users.

### Giao diện buổi 4

Sau khi đăng nhập, `FormMainShell` hiển thị sidebar và nhúng từng màn hình vào vùng làm việc. Admin có sáu mục, Cashier có POS và Khách hàng, Warehouse có Danh mục và Sản phẩm. API cũng kiểm tra vai trò cho dữ liệu tương ứng. Màn hình sản phẩm cho phép tải, thêm, sửa và xóa. POS hỗ trợ tìm theo mã vạch, lập giỏ, tra khách hàng và tính tiền thừa. Báo cáo nhanh chỉ dành cho Admin, tính theo ngày tại múi giờ UTC+7. Thanh toán POS và khóa tài khoản chưa được triển khai; chức năng thanh toán được bài giảng đặt ở buổi 5.

Để nghiệm thu, đăng nhập Swagger, thử CRUD và tìm kiếm trên `/api/categories` và `/api/customers`, sau đó đối chiếu trong SSMS. Trên WinForms, thử thêm, sửa, tìm và xóa bằng Admin, khởi động lại API và ứng dụng rồi tải lại danh sách. Cashier không có quyền xóa. Danh mục có sản phẩm sẽ trả về 409 khi xóa.

## 🚀 5. Hướng dẫn Chạy dự án
Cách chạy đồng thời cả 2 Project trên Visual Studio
Mở tệp .sln bằng Visual Studio.
Nhấp chuột phải vào tên Solution (trên cùng)  chọn Properties.
Chọn mục Startup Project  tích chọn Multiple startup projects.
Thiết lập cột Action cho cả 2 project thành Start:
MiniSupermarket.API  Start
MiniSupermarket.WinForms  Start
Nhấn Apply  OK, sau đó nhấn F5 để khởi chạy Web API (Swagger UI) và màn hình đăng nhập WinForms.
API mặc định dùng `https://localhost:7041` theo `MiniSupermarket.API/Properties/launchSettings.json`; WinForms gọi `https://localhost:7041/api/`. Nếu cổng HTTPS thay đổi, cập nhật `ApiClientService` trong `SessionManager.cs`.

## 👨‍💻 6. Tác giả
Họ tên sinh viên: [Nguyễn Anh Hiếu]
Mã sinh viên: [2124110324]
Lớp học phần: [Lớp E]
