# Kế hoạch triển khai đề tài siêu thị chay An Lạc

## Mục tiêu

Xây dựng ứng dụng WinForms cho nhân viên siêu thị, giao tiếp với ASP.NET Core Web API và lưu dữ liệu trên SQL Server. Luồng nghiệm thu chính là đăng nhập, tìm sản phẩm, lập hóa đơn nhiều mặt hàng, kiểm tra tồn kho và tra cứu hóa đơn sau khi khởi động lại.

## Hiện trạng và phạm vi

- Đã có API và giao diện danh mục, khách hàng, đăng nhập JWT với tài khoản demo, SQL Server và EF Core migration.
- Đã có bảng Products và dữ liệu mẫu. Chưa có API sản phẩm, màn hình bán hàng hoặc các bảng Users, Orders, OrderDetails.
- Lab 3 đã kiểm tra build và một số thao tác API. Nghiệm thu CRUD trên WinForms và kiểm tra sau khởi động lại vẫn cần hoàn tất.
- Sáu bảng trong bài giảng là Users, Categories, Products, Customers, Orders, OrderDetails. Script SQLite cũ dùng tên khác và chỉ phục vụ phác thảo. Đề tài tiếp tục trên SQL Server và giữ dữ liệu hiện có thông qua migrations.

## Mô hình dữ liệu dự kiến

| Bảng | Nội dung | Quan hệ và trạng thái |
|---|---|---|
| Users | Tên đăng nhập, mật khẩu băm, họ tên, vai trò | Một nhân viên có nhiều đơn. Cần tạo và kết nối xác thực |
| Categories | Mã, tên và mô tả nhóm hàng | Một danh mục có nhiều sản phẩm. Đã có |
| Products | Mã vạch, tên, đơn giá, tồn kho, danh mục | Một sản phẩm có nhiều dòng bán. Đã có bảng |
| Customers | Tên, số điện thoại, địa chỉ, điểm, hạng | Một khách hàng có nhiều đơn. Khách vãng lai để trống CustomerId |
| Orders | Nhân viên, khách hàng tùy chọn, thời gian bán | Một đơn có nhiều dòng chi tiết. Cần tạo |
| OrderDetails | Đơn, sản phẩm, số lượng, đơn giá lúc bán | Lưu giá lịch sử. Cần tạo |

Số tiền dùng decimal. Đơn giá và số lượng trên dòng bán phải dương. Tồn kho không âm. Giá bán trong chi tiết được chụp tại lúc thanh toán. Quy tắc tích điểm, giảm giá và hủy đơn cần được thống nhất trước khi triển khai các chức năng đó.

## Các giai đoạn triển khai

1. **Nghiệm thu nền tảng**. Chạy lại Swagger và WinForms với quyền Admin/Cashier, xác nhận CRUD và dữ liệu tồn tại sau khởi động lại. Đối chiếu seed SQL Server, README và các cảnh báo build.
2. **Sản phẩm và tồn kho**. Thêm API CRUD, tra cứu theo mã vạch, tên, danh mục và màn hình sản phẩm. Quản lý giá, tồn kho, kiểm tra mã vạch trùng và chặn xóa danh mục đang có sản phẩm. Kiểm thử dữ liệu 10 sản phẩm sẵn có.
3. **Nhân viên**. Thêm Users bằng migration, lưu mật khẩu băm, chuyển đăng nhập demo sang truy vấn SQL Server và phát hành JWT với định danh người dùng, vai trò. Giữ các quyền hiện có. Chuẩn bị tài khoản demo bằng cách an toàn cho môi trường thực hành.
4. **Bán hàng**. Thêm Orders, OrderDetails và API tạo đơn. Máy khách gửi sản phẩm và số lượng, API lấy giá và người bán từ dữ liệu đã xác thực. Trong một giao dịch, kiểm tra từng sản phẩm, trừ kho có điều kiện và lưu toàn bộ đơn. Nếu bất kỳ dòng thiếu tồn, hoàn tác tất cả. Gộp hoặc từ chối sản phẩm trùng trong giỏ một cách nhất quán.
5. **Giao diện quầy**. Chọn sản phẩm, số lượng và khách hàng tùy chọn, hiển thị giỏ, tổng và thông báo lỗi. Thanh toán thành công hiển thị mã đơn. Tránh gửi lặp khi yêu cầu đang xử lý.
6. **Tra cứu và báo cáo**. Xem danh sách đơn, chi tiết và doanh thu theo ngày. Quy định múi giờ cho ngày bán và đối chiếu tổng tiền với từng dòng. Tính năng hủy đơn và giảm giá triển khai khi có quy tắc cụ thể.
7. **Bàn giao**. Viết README tạo database và dữ liệu mẫu, đặc tả API, ERD, sơ đồ luồng, kết quả kiểm thử, báo cáo và slide. Kiểm tra chạy trên cơ sở dữ liệu mới trước khi nộp.

## Kiểm thử nghiệm thu

| Tình huống | Kết quả mong đợi |
|---|---|
| Tìm sản phẩm theo mã vạch | Hiển thị đúng tên, giá và tồn kho |
| Bán nhiều sản phẩm cho khách vãng lai | Đơn và các dòng được lưu, tồn kho giảm đúng |
| Một sản phẩm trong giỏ không đủ hàng | Không có đơn mới, mọi tồn kho giữ nguyên |
| Hai yêu cầu cùng mua đơn vị cuối | Tối đa một yêu cầu thành công, tồn kho không âm |
| Đổi giá sau khi bán | Hóa đơn cũ giữ nguyên đơn giá và tổng |
| Khởi động lại API và WinForms | Tra lại được sản phẩm, khách hàng và hóa đơn |
| Tài khoản thiếu quyền | API từ chối đúng quyền ngay cả khi gọi trực tiếp |

## Dữ liệu mẫu

Migration hiện tạo 5 danh mục và 3 khách hàng. Sau migration, chạy `dotnet run --project MiniSupermarket.API -- --seed-data` từ thư mục solution để bổ sung dữ liệu mẫu C# cho đủ 15 danh mục, 15 sản phẩm và 15 khách hàng. Dữ liệu Users, Orders và OrderDetails sẽ được chuẩn bị sau khi thống nhất schema và nghiệp vụ bán hàng.

## Mốc bắt đầu

Hoàn thành phân hệ sản phẩm trước. Sau mốc này người dùng có thể thêm, sửa, tìm sản phẩm trên WinForms, xem tồn kho và xác nhận dữ liệu trong SQL Server sau khi khởi động lại. Tiếp đó triển khai nhân viên và thanh toán.
