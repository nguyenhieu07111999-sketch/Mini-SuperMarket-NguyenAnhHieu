using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormUserManagement : Form
{
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly TextBox username = new(), fullName = new(), password = new() { UseSystemPasswordChar = true };
    private readonly ComboBox role = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label status = new() { AutoSize = true, MaximumSize = new Size(230, 0), Text = "Đang tải tài khoản..." };

    public FormUserManagement()
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 280, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(15), AutoScroll = true, BackColor = Color.White };
        ShellLayout.StyleGrid(grid);
        grid.AutoGenerateColumns = false;
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(UserDto.UserId), HeaderText = "Mã", FillWeight = 45 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(UserDto.Username), HeaderText = "Tài khoản" });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(UserDto.FullName), HeaderText = "Họ tên", FillWeight = 130 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(UserDto.Role), HeaderText = "Vai trò" });
        role.Items.AddRange(["Admin", "Cashier", "Warehouse"]);
        role.SelectedIndex = 1;
        AddField(panel, "Tên đăng nhập", username);
        AddField(panel, "Họ tên", fullName);
        AddField(panel, "Mật khẩu", password);
        AddField(panel, "Vai trò", role);
        var add = new Button { Text = "Thêm tài khoản", Width = 230, Height = 36 };
        add.Click += async (_, _) => await AddUser();
        var reset = new Button { Text = "Đổi mật khẩu tài khoản đã chọn", Width = 230, Height = 40 };
        reset.Click += async (_, _) => await ResetPassword();
        panel.Controls.Add(add);
        panel.Controls.Add(reset);
        var reload = new Button { Text = "Tải lại danh sách", Width = 230, Height = 36 };
        reload.Click += async (_, _) => await LoadUsers();
        panel.Controls.Add(reload);
        panel.Controls.Add(status);
        Controls.Add(grid);
        Controls.Add(panel);
        Load += async (_, _) => await LoadUsers();
    }

    private static void AddField(FlowLayoutPanel panel, string name, Control control)
    {
        panel.Controls.Add(new Label { Text = name, AutoSize = true });
        control.Width = 230;
        panel.Controls.Add(control);
    }

    private async Task LoadUsers()
    {
        try
        {
            var users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users") ?? new List<UserDto>();
            if (IsDisposed) return;
            grid.DataSource = users;
            status.Text = users.Count == 0 ? "Chưa có tài khoản trong cơ sở dữ liệu." : $"Có {users.Count} tài khoản.";
        }
        catch (Exception ex)
        {
            if (!IsDisposed) status.Text = "Không tải được tài khoản. Kiểm tra API rồi nhấn Tải lại.\n" + ex.Message;
        }
    }

    private async Task AddUser()
    {
        try
        {
            using var response = await ApiClientService.Client.PostAsJsonAsync("users", new { Username = username.Text, FullName = fullName.Text, Password = password.Text, Role = role.SelectedItem?.ToString() });
            if (!response.IsSuccessStatusCode) { MessageBox.Show(await response.Content.ReadAsStringAsync(), "Không tạo được tài khoản"); return; }
            password.Clear();
            await LoadUsers();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi kết nối"); }
    }

    private async Task ResetPassword()
    {
        if (grid.CurrentRow?.DataBoundItem is not UserDto user || string.IsNullOrWhiteSpace(password.Text)) { MessageBox.Show("Chọn tài khoản và nhập mật khẩu mới."); return; }
        try
        {
            using var response = await ApiClientService.Client.PutAsJsonAsync($"users/{user.UserId}/password", new { Password = password.Text });
            if (!response.IsSuccessStatusCode) { MessageBox.Show("Không đổi được mật khẩu."); return; }
            password.Clear();
            MessageBox.Show("Đã đổi mật khẩu.");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi kết nối"); }
    }

    private sealed class UserDto { public UserDto() { } public int UserId { get; set; } public string Username { get; set; } = ""; public string FullName { get; set; } = ""; public string Role { get; set; } = ""; }
}
