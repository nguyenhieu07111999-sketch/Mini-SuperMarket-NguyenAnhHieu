namespace MiniSupermarket.WinForms
{
    public sealed class FormLogin : Form
    {
        private readonly TextBox txtUser = new();
        private readonly TextBox txtPass = new();
        private readonly Button btnLogin = new();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            var title = new Label();
            var userLabel = new Label();
            var passwordLabel = new Label();
            var panel = new Panel();

            SuspendLayout();
            panel.BackColor = Color.White;
            panel.Size = new Size(420, 330);
            panel.Location = new Point(30, 25);
            panel.Anchor = AnchorStyles.None;

            title.AutoSize = true;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(31, 78, 64);
            title.Location = new Point(30, 25);
            title.Text = "Mini Supermarket";

            userLabel.AutoSize = true;
            userLabel.Location = new Point(35, 95);
            userLabel.Text = "Tài khoản";
            txtUser.Font = new Font("Segoe UI", 11F);
            txtUser.Location = new Point(35, 118);
            txtUser.Size = new Size(350, 32);
            txtUser.PlaceholderText = "Nhập tài khoản";

            passwordLabel.AutoSize = true;
            passwordLabel.Location = new Point(35, 165);
            passwordLabel.Text = "Mật khẩu";
            txtPass.Font = new Font("Segoe UI", 11F);
            txtPass.Location = new Point(35, 188);
            txtPass.Size = new Size(350, 32);
            txtPass.PlaceholderText = "Nhập mật khẩu";
            txtPass.UseSystemPasswordChar = true;

            btnLogin.BackColor = Color.FromArgb(31, 78, 64);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.Location = new Point(35, 245);
            btnLogin.Size = new Size(350, 42);
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.Click += btnLogin_Click;

            panel.Controls.Add(title);
            panel.Controls.Add(userLabel);
            panel.Controls.Add(txtUser);
            panel.Controls.Add(passwordLabel);
            panel.Controls.Add(txtPass);
            panel.Controls.Add(btnLogin);
            Controls.Add(panel);
            AcceptButton = btnLogin;
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(480, 380);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Mini Supermarket";
            ResumeLayout(false);
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            var username = txtUser.Text.Trim();
            var password = txtPass.Text;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(this, "Vui lòng nhập đầy đủ tài khoản và mật khẩu.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                if (!await ApiClientService.LoginAsync(username, password))
                {
                    MessageBox.Show(this, "Sai tài khoản hoặc mật khẩu.", "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(this, $"Đăng nhập thành công với quyền {SessionManager.CurrentRole}.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hide();
                using (var mainForm = new FormCategoryManagement())
                {
                    mainForm.ShowDialog(this);
                }

                if (string.IsNullOrEmpty(SessionManager.JwtToken))
                {
                    txtPass.Clear();
                    Show();
                    Activate();
                }
                else
                {
                    Close();
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(this, "Không thể kết nối API: " + ex.Message, "Lỗi kết nối",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (TaskCanceledException ex)
            {
                MessageBox.Show(this, "Yêu cầu đăng nhập hết thời gian chờ: " + ex.Message, "Lỗi kết nối",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLogin.Enabled = true;
                }
            }
        }
    }
}
