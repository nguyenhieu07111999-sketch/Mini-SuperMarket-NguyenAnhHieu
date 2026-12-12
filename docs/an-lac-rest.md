# RESTful Web API cho siêu thị mini thực phẩm chay An Lạc

**Câu hỏi nghiên cứu.** Làm thế nào để thu ngân bán nhiều mặt hàng trong một lần thanh toán, đồng thời bảo đảm tồn kho và lịch sử hóa đơn nhất quán khi giá bán thay đổi?

## Từ kiến trúc đến chức năng

Đồ án hiện có WinForms gọi ASP.NET Core qua HTTP, đăng nhập JWT với hai vai trò Admin/Cashier và quản lý danh mục, khách hàng trong RAM. Phần mở rộng đề xuất đặt nghiệp vụ tính tiền tại API để mọi máy thu ngân áp dụng cùng quy tắc. Mỗi yêu cầu mang token và thông tin cần để xử lý. API lưu trạng thái nghiệp vụ trong cơ sở dữ liệu. Đây là ứng dụng của ràng buộc client–server và giao tiếp phi trạng thái trong REST. [Fielding, chương 5](https://ics.uci.edu/~fielding/pubs/dissertation/rest_arch_style.htm)

| Nghiệp vụ | Bảng | Giao tiếp với WinForms | Trạng thái |
|---|---|---|---|
| Phân nhóm hàng | Categories | GET/POST /api/categories, PUT/DELETE theo ID | Đã có API |
| Quản lý thành viên | Customers | GET/POST /api/customers, PUT/DELETE theo ID | Đã có API |
| Tra giá và tồn theo quy cách đóng gói | Products | GET /api/products?categoryId=1 | Đề xuất |
| Xác định người bán | Employees | POST /api/auth/login đã có, đề xuất ánh xạ tên đăng nhập sang EmployeeId | Đề xuất bảng nhân viên |
| Thanh toán, tra cứu hóa đơn | Invoices | POST /api/invoices, GET /api/invoices/{id} | Đề xuất |
| Ghi số lượng và giá lúc bán | InvoiceItems | Mảng items trong yêu cầu tạo và phản hồi chi tiết hóa đơn | Đề xuất |

Một danh mục chứa nhiều sản phẩm. Mỗi hóa đơn thuộc một nhân viên và có thể gắn một thành viên. Khách vãng lai có CustomerId bằng NULL. Mỗi dòng hóa đơn liên kết một sản phẩm với một hóa đơn.

## Luồng thanh toán đề xuất

Ví dụ thu ngân gửi JSON dưới đây tới `POST /api/invoices` sau khi đăng nhập.

```json
{"customerId":2,"items":[{"productId":1,"quantity":2},{"productId":3,"quantity":1}]}
```

API lấy nhân viên từ danh tính đã xác thực, đọc giá sản phẩm và lưu giá vào từng dòng bán. Trong một giao dịch, API trừ kho với điều kiện tồn đủ, ghi hóa đơn và chi tiết. Nếu một dòng thiếu hàng, hoàn tác toàn bộ. Thành công trả về `201 Created` cùng `Location` trỏ đến hóa đơn. Đề xuất trả `400` cho số lượng sai, `409` khi tồn kho xung đột và `404` khi tra mã hóa đơn chưa tồn tại. [RFC 9110, phương thức và mã trạng thái HTTP](https://www.rfc-editor.org/rfc/rfc9110.html)

## Nạp và đối chiếu dữ liệu

Bộ seed độc lập dùng SQLite để trình diễn trước khi chọn hệ quản trị cho API. Từ thư mục gốc, mở một tệp demo mới bằng SQLite CLI và chạy lệnh sau trong phiên SQLite.

```text
.bail on
.read database/an-lac-demo.sql
```

Dữ liệu đã phản ánh tồn cuối sau hai hóa đơn. Tiền tính bằng đồng, mỗi đơn vị bán là một hộp, gói hoặc chai theo bảng Products. Giá nước tương hiện tại là 28.000 đồng, hóa đơn số 2 vẫn tính 26.000 đồng. Sữa đậu nành có tồn bằng 0 để thử tình huống từ chối bán thêm.

```sql
SELECT InvoiceId, SUM(Quantity * UnitPrice) AS TotalVnd
FROM InvoiceItems GROUP BY InvoiceId ORDER BY InvoiceId;
PRAGMA foreign_key_check;
```

Kết quả mong đợi là 46.000 đồng cho hóa đơn thành viên số 1 và 36.000 đồng cho hóa đơn vãng lai số 2. Kiểm tra khóa ngoại trả về tập rỗng. Bước phát triển tiếp theo là nối hai API hiện có với kho dữ liệu, bổ sung truy vấn sản phẩm, sau đó triển khai giao dịch thanh toán và chạy lại hai kịch bản từ WinForms.
