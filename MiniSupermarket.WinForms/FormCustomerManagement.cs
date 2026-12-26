using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        private static readonly HttpClient _client = ApiClientService.Client;
        private readonly Label loadStatus = new() { Text = "Đang tải khách hàng..." };
        private int customerRequestVersion;

        public FormCustomerManagement()
        {
            InitializeComponent();
            txtRewardPoints.ReadOnly = true;
            cboMembershipRank.Enabled = false;
            dgvCustomers.DataBindingComplete += (_, _) =>
            {
                if (dgvCustomers.Columns.Contains("CustomerId")) dgvCustomers.Columns["CustomerId"].HeaderText = "Mã khách hàng";
                if (dgvCustomers.Columns.Contains("CustomerName")) dgvCustomers.Columns["CustomerName"].HeaderText = "Họ và tên";
                if (dgvCustomers.Columns.Contains("PhoneNumber")) dgvCustomers.Columns["PhoneNumber"].HeaderText = "Số điện thoại";
                if (dgvCustomers.Columns.Contains("Address")) dgvCustomers.Columns["Address"].HeaderText = "Địa chỉ";
                if (dgvCustomers.Columns.Contains("RewardPoints")) dgvCustomers.Columns["RewardPoints"].HeaderText = "Điểm thưởng";
                if (dgvCustomers.Columns.Contains("MembershipRank")) dgvCustomers.Columns["MembershipRank"].HeaderText = "Hạng thành viên";
            };
        }

        internal void PrepareForShell()
        {
            btnBackToCategories.Visible = false;
            btnLogout.Visible = false;
            var original = Controls[0];
            var layout = ShellLayout.CreatePage("Quản lý khách hàng", txtKeyword, btnSearch, btnLoad, dgvCustomers, loadStatus, 235);
            var editor = ShellLayout.CreateEditor(4);
            ShellLayout.AddField(editor, 0, 0, "Mã khách hàng", txtCustomerId);
            ShellLayout.AddField(editor, 1, 0, "Họ và tên *", txtCustomerName);
            ShellLayout.AddField(editor, 2, 0, "Số điện thoại *", txtPhoneNumber);
            ShellLayout.AddField(editor, 3, 0, "Hạng thành viên", cboMembershipRank);
            var addressField = ShellLayout.AddField(editor, 0, 1, "Địa chỉ", txtAddress);
            editor.SetColumnSpan(addressField, 3);
            ShellLayout.AddField(editor, 3, 1, "Điểm thưởng", txtRewardPoints);
            var actions = ShellLayout.CreateActions(btnAdd, btnUpdate, btnDelete);
            editor.Controls.Add(actions, 0, 2);
            editor.SetColumnSpan(actions, 4);
            layout.Controls.Add(editor, 0, 4);
            Controls.Clear();
            Controls.Add(layout);
            original.Dispose();
        }

        private void btnBackToCategories_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            SessionManager.End();
            DialogResult = DialogResult.Abort;
            Close();
        }

        // Tự động tải danh sách khách hàng khi mở Form
        private async void FormCustomerManagement_Load(object sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            Text = $"Quản lý khách hàng - Quyền: {SessionManager.CurrentRole}";
            await LoadCustomersAsync();
        }

        // Hàm dùng chung: Gọi API GET lấy danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            var requestVersion = ++customerRequestVersion;
            try
            {
                loadStatus.Text = "Đang tải khách hàng...";
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
                var customers = await _client.GetFromJsonAsync<List<CustomerDto>>("customers", timeout.Token) ?? new List<CustomerDto>();
                if (IsDisposed || requestVersion != customerRequestVersion) return;
                dgvCustomers.DataSource = customers;
                loadStatus.Text = customers.Count == 0 ? "Chưa có khách hàng." : $"Có {customers.Count} khách hàng.";
            }
            catch (Exception ex)
            {
                if (!IsDisposed && requestVersion == customerRequestVersion) loadStatus.Text = CustomerLoadError(ex);
            }
        }

        // Nút Tải lại danh sách
        private async void btnLoad_Click(object sender, EventArgs e)
        {
            txtKeyword.Clear();
            await LoadCustomersAsync();
        }

        // Khi click vào một dòng trên DataGridView: Hiển thị dữ liệu lên các ô nhập liệu
        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString() ?? string.Empty;
                txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? string.Empty;
                txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? string.Empty;
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;
                txtRewardPoints.Text = row.Cells["RewardPoints"].Value?.ToString() ?? "0";
                cboMembershipRank.Text = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
            }
        }

        // Nút THÊM MỚI (CREATE)
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            int.TryParse(txtRewardPoints.Text, out int points);

            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            using var response = await ApiRequest.SendAsync(this, () => _client.PostAsJsonAsync("customers", newCustomer));
            if (response is null)
            {
                return;
            }

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Thêm mới thất bại! Kiểm tra lại thông tin hoặc số điện thoại bị trùng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Nút CẬP NHẬT (UPDATE)
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            int.TryParse(txtRewardPoints.Text, out int points);

            var updateCustomer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            using var response = await ApiRequest.SendAsync(this, () => _client.PutAsJsonAsync($"customers/{id}", updateCustomer));
            if (response is null)
            {
                return;
            }

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Nút XÓA (DELETE)
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerId.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtCustomerId.Text);
            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                using var response = await ApiRequest.SendAsync(this, () => _client.DeleteAsync($"customers/{id}"));
                if (response is null)
                {
                    return;
                }

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    ApiError? detail = null;
                    if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                    {
                        try { detail = await response.Content.ReadFromJsonAsync<ApiError>(); }
                        catch (System.Text.Json.JsonException) { }
                    }
                    MessageBox.Show(detail?.Message ?? "Xóa thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // Nút TÌM KIẾM (SEARCH theo Tên hoặc Số điện thoại)
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            var requestVersion = ++customerRequestVersion;
            try
            {
                loadStatus.Text = "Đang tìm khách hàng...";
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
                var result = await _client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(keyword)}", timeout.Token) ?? new List<CustomerDto>();
                if (IsDisposed || requestVersion != customerRequestVersion) return;
                dgvCustomers.DataSource = result;
                loadStatus.Text = result.Count == 0 ? "Không tìm thấy khách hàng." : $"Tìm thấy {result.Count} khách hàng.";
            }
            catch (Exception ex)
            {
                if (!IsDisposed && requestVersion == customerRequestVersion) loadStatus.Text = CustomerLoadError(ex);
            }
        }

        private static string CustomerLoadError(Exception error)
        {
            if (error is HttpRequestException { StatusCode: System.Net.HttpStatusCode.Unauthorized })
                return "Phiên đăng nhập đã hết hạn. Vui lòng đăng xuất và đăng nhập lại.";
            if (error is HttpRequestException { StatusCode: System.Net.HttpStatusCode.Forbidden })
                return "Tài khoản không có quyền xem khách hàng.";
            if (error is OperationCanceledException)
                return "API phản hồi quá lâu. Kiểm tra SQL Server rồi nhấn Làm mới.";
            if (error is HttpRequestException { StatusCode: not null } requestError)
                return $"API trả lỗi {(int)requestError.StatusCode.Value}. Danh sách có thể cũ; nhấn Làm mới.";
            return "Không tải được khách hàng. Kiểm tra kết nối API rồi nhấn Làm mới.";
        }

        // Hàm phụ trợ: Xóa trắng các ô nhập liệu
        private void ClearInputs()
        {
            txtCustomerId.Text = "";
            txtCustomerName.Text = "";
            txtPhoneNumber.Text = "";
            txtAddress.Text = "";
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
        }
    }

    // Lớp DTO trung gian tại Client hứng dữ liệu JSON trả về từ Server
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }

    internal sealed class ApiError { public string? Message { get; set; } }
}
