using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        private static readonly HttpClient _client = ApiClientService.Client;
        private readonly Label loadStatus = new() { Text = "Đang tải danh mục..." };

        public FormCategoryManagement()
        {
            InitializeComponent();
            dgvCategories.DataBindingComplete += (_, _) =>
            {
                if (dgvCategories.Columns.Contains("CategoryId")) dgvCategories.Columns["CategoryId"].HeaderText = "Mã danh mục";
                if (dgvCategories.Columns.Contains("CategoryName")) dgvCategories.Columns["CategoryName"].HeaderText = "Tên danh mục";
                if (dgvCategories.Columns.Contains("Description")) dgvCategories.Columns["Description"].HeaderText = "Mô tả";
            };
        }

        internal void PrepareForShell()
        {
            btnViewCustomers.Visible = false;
            btnLogout.Visible = false;
            var original = Controls[0];
            txtKeyword.PlaceholderText = "Nhập tên danh mục...";
            var layout = ShellLayout.CreatePage("Quản lý danh mục", txtKeyword, btnSearch, btnLoad, dgvCategories, loadStatus, 175);
            var editor = ShellLayout.CreateEditor(3);
            ShellLayout.AddField(editor, 0, 0, "Mã danh mục", txtId);
            ShellLayout.AddField(editor, 1, 0, "Tên danh mục *", txtCategoryName);
            ShellLayout.AddField(editor, 2, 0, "Mô tả", txtDescription);
            var actions = ShellLayout.CreateActions(btnAdd, btnUpdate, btnDelete);
            editor.Controls.Add(actions, 0, 1);
            editor.SetColumnSpan(actions, 3);
            layout.Controls.Add(editor, 0, 4);
            Controls.Clear();
            Controls.Add(layout);
            original.Dispose();
        }

        private void btnViewCustomers_Click(object sender, EventArgs e)
        {
            using var customerForm = new FormCustomerManagement();
            if (customerForm.ShowDialog(this) == DialogResult.Abort)
            {
                Close();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            SessionManager.End();
            Close();
        }

        // Sự kiện Form vừa bật lên: Tự động tải dữ liệu từ API lên bảng
        private async void FormCategoryManagement_Load(object sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            Text = $"Quản lý danh mục - Quyền: {SessionManager.CurrentRole}";
            await LoadDataAsync();
        }

        // Hàm dùng chung: Gọi API GET lấy danh sách và đổ lên DataGridView
        private async Task LoadDataAsync()
        {
            try
            {
                loadStatus.Text = "Đang tải danh mục...";
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                var categories = await _client.GetFromJsonAsync<List<CategoryDto>>("categories", timeout.Token) ?? new List<CategoryDto>();
                if (IsDisposed) return;
                dgvCategories.DataSource = categories;
                loadStatus.Text = categories.Count == 0 ? "Chưa có danh mục." : $"Có {categories.Count} danh mục.";
            }
            catch (Exception)
            {
                if (!IsDisposed) loadStatus.Text = "Không tải được danh mục. Kiểm tra API và SQL Server, sau đó nhấn Làm mới.";
            }
        }

        // Nút Tải lại dữ liệu (Refresh)
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            txtKeyword.Clear();
            await LoadDataAsync();
        }

        // Sự kiện khi click vào một dòng trên DataGridView: Đưa dữ liệu lên các ô nhập (TextBox) để chuẩn bị Sửa/Xóa
        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                txtId.Text = row.Cells["CategoryId"].Value?.ToString() ?? string.Empty;
                txtCategoryName.Text = row.Cells["CategoryName"].Value?.ToString() ?? string.Empty;
                txtDescription.Text = row.Cells["Description"]?.Value?.ToString() ?? string.Empty;
            }
        }

        // Nút THÊM MỚI (CREATE): Gửi dữ liệu POST lên Web API
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var newCat = new
            {
                CategoryName = txtCategoryName.Text,
                Description = txtDescription.Text
            };
            // Gửi request POST kèm theo đối tượng dạng JSON
            using var response = await ApiRequest.SendAsync(this, () => _client.PostAsJsonAsync("categories", newCat));
            if (response is null)
            {
                return;
            }

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadDataAsync(); // Tải lại danh sách mới
                ClearInputs();         // Xóa sạch ô nhập
            }
            else
            {
                MessageBox.Show("Thêm mới thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Nút CẬP NHẬT (UPDATE): Gửi dữ liệu PUT lên Web API theo ID
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = int.Parse(txtId.Text);
            var updateCat = new
            {
                CategoryId = id,
                CategoryName = txtCategoryName.Text,
                Description = txtDescription.Text
            };
            // Gửi request PUT kèm ID trên đường dẫn URI
            using var response = await ApiRequest.SendAsync(this, () => _client.PutAsJsonAsync($"categories/{id}", updateCat));
            if (response is null)
            {
                return;
            }

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadDataAsync();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Nút XÓA (DELETE): Gửi request DELETE lên Web API theo ID
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra quyền: Chỉ Admin được phép xóa
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show(
                    "Bạn không có quyền xóa dữ liệu!",
                    "Cảnh báo phân quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // 2. Kiểm tra đã chọn nhóm hàng chưa
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn nhóm hàng cần xóa!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // 3. Lấy ID nhóm hàng
            int id = int.Parse(txtId.Text);

            // 4. Xác nhận trước khi xóa
            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa nhóm hàng ID = {id}?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                // 5. Gửi yêu cầu DELETE đến Backend
                using var response = await ApiRequest.SendAsync(
                    this,
                    () => _client.DeleteAsync($"categories/{id}"));

                if (response is null)
                {
                    return;
                }

                // 6. Kiểm tra kết quả
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        "Xóa thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(
                        "Xóa thất bại!",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }

        // Nút TÌM KIẾM (SEARCH): Gọi API lọc danh mục theo từ khóa Query String
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadDataAsync(); // Nếu ô tìm kiếm trống thì tải lại toàn bộ
                return;
            }
            try
            {
                // Gọi API dạng: GET /api/categories/search?keyword=abc
                loadStatus.Text = "Đang tìm danh mục...";
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                var result = await _client.GetFromJsonAsync<List<CategoryDto>>($"categories/search?keyword={Uri.EscapeDataString(keyword)}", timeout.Token) ?? new List<CategoryDto>();
                if (IsDisposed) return;
                dgvCategories.DataSource = result;
                loadStatus.Text = result.Count == 0 ? "Không tìm thấy danh mục." : $"Tìm thấy {result.Count} danh mục.";
            }
            catch (Exception)
            {
                if (!IsDisposed) loadStatus.Text = "Không tìm được danh mục. Kiểm tra kết nối và thử lại.";
            }
        }

        // Hàm phụ trợ: Xóa trắng các ô nhập liệu sau khi thao tác xong
        private void ClearInputs()
        {
            txtId.Text = "";
            txtCategoryName.Text = "";
            txtDescription.Text = "";
        }
    }

    // Lớp DTO trung gian tại Client hứng dữ liệu JSON trả về từ Server
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
