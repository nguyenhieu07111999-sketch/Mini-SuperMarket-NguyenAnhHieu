# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:** Buổi 2 – RESTful Web API, JWT Bearer, phân quyền Admin/Cashier & WinForms Client

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 8.0)
* **Backend:** ASP.NET Core Web API, JWT Bearer, role authorization, Data Annotations, In-Memory Data, LINQ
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
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết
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

## 🔐 4. Đăng nhập, phân quyền và kiểm thử Swagger

Tài khoản demo (chỉ dùng cho bài thực hành):
* Admin: `admin` / `123456`
* Thu ngân: `cashier` / `123456`

Trong Swagger, đăng nhập tại `POST /api/auth/login`, sao chép trường `token`, nhấn **Authorize** và dán token. Thử các kết quả:
* Không token gọi `GET /api/categories` hoặc `GET /api/customers` → `401 Unauthorized`.
* Token Cashier gọi `GET /api/categories/staff-pos` → `200`; gọi `GET /api/categories/admin-dashboard` → `403`.
* Token Admin gọi `GET /api/categories/admin-dashboard` → `200`.
* Token Cashier gọi `GET/POST/PUT /api/customers` → được phép; `DELETE /api/customers/{id}` → `403`.
* Token Admin gọi `DELETE /api/customers/{id}` → `204`; dữ liệu Customer sai Data Annotations → `400`.

Dữ liệu hiện lưu trong RAM, vì vậy thay đổi sẽ mất khi API khởi động lại. Tài khoản và khóa JWT là cấu hình demo, không sử dụng cho môi trường production.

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
