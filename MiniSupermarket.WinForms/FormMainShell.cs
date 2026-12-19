namespace MiniSupermarket.WinForms;

public sealed class FormMainShell : Form
{
    private readonly Panel content = new() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(244, 245, 247) };
    private readonly Label title = new() { AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(20, 18) };
    private readonly List<Button> navigation = new();
    private Form? activeForm;
    private FormPOS? posForm;

    public FormMainShell()
    {
        Text = "Siêu thị chay An Lạc";
        Size = new Size(1280, 720);
        MinimumSize = new Size(1000, 650);
        StartPosition = FormStartPosition.CenterScreen;
        var sidebar = new FlowLayoutPanel { Dock = DockStyle.Left, Width = 230, BackColor = Color.FromArgb(24, 30, 48), FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true };
        var header = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
        var user = new Label { Text = $"{SessionManager.CurrentUsername}  •  {SessionManager.CurrentRole}", AutoSize = true, Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(650, 22) };
        header.Controls.Add(title);
        header.Controls.Add(user);
        sidebar.Controls.Add(new Label { Text = "AN LẠC", ForeColor = Color.White, Font = new Font("Segoe UI", 17, FontStyle.Bold), Width = 220, Height = 70, TextAlign = ContentAlignment.MiddleCenter });
        var role = SessionManager.CurrentRole;
        Button? defaultButton = null;
        if (role is "Admin" or "Cashier")
            defaultButton = AddNavigation(sidebar, "Bán hàng (POS)", () => posForm ??= new FormPOS());
        if (role is "Admin" or "Warehouse")
        {
            var category = AddNavigation(sidebar, "Danh mục", () => new FormCategoryManagement());
            var product = AddNavigation(sidebar, "Sản phẩm", () => new FormProductManagement());
            defaultButton = role == "Admin" ? category : product;
        }
        if (role is "Admin" or "Cashier") AddNavigation(sidebar, "Khách hàng", () => new FormCustomerManagement());
        if (role == "Admin")
        {
            AddNavigation(sidebar, "Báo cáo doanh thu", () => new FormQuickReport());
            AddNavigation(sidebar, "Quản trị tài khoản", () => new FormUserManagement());
        }
        var logout = new Button { Text = "Đăng xuất", Width = 215, Height = 45, FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
        logout.Click += (_, _) => { SessionManager.End(); Close(); };
        sidebar.Controls.Add(logout);
        Controls.Add(content);
        Controls.Add(header);
        Controls.Add(sidebar);
        FormClosed += (_, _) => posForm?.Dispose();
        if (defaultButton is null)
            Load += (_, _) => { MessageBox.Show("Vai trò không hợp lệ."); SessionManager.End(); Close(); };
        else
            Shown += (_, _) => defaultButton.PerformClick();
    }

    private Button AddNavigation(FlowLayoutPanel sidebar, string text, Func<Form> createForm)
    {
        var button = new Button { Text = text, Width = 215, Height = 45, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleLeft };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) =>
        {
            if (activeForm is FormPOS)
            {
                activeForm.Hide();
                content.Controls.Remove(activeForm);
            }
            else
            {
                activeForm?.Close();
                activeForm?.Dispose();
            }
            foreach (var item in navigation) item.BackColor = sidebar.BackColor;
            button.BackColor = Color.FromArgb(41, 100, 180);
            activeForm = createForm();
            activeForm.TopLevel = false;
            activeForm.FormBorderStyle = FormBorderStyle.None;
            activeForm.MinimumSize = Size.Empty;
            activeForm.Dock = DockStyle.Fill;
            if (activeForm is FormCategoryManagement categories) categories.PrepareForShell();
            if (activeForm is FormCustomerManagement customers) customers.PrepareForShell();
            content.Controls.Clear();
            content.Controls.Add(activeForm);
            title.Text = text;
            activeForm.Show();
        };
        navigation.Add(button);
        sidebar.Controls.Add(button);
        return button;
    }
}
