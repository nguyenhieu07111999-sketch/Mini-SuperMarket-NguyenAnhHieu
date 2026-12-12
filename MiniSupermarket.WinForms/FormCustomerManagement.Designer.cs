namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvCustomers = new DataGridView();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            txtKeyword = new TextBox();
            cboMembershipRank = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnBackToCategories = new Button();
            btnLogout = new Button();
            var layout = new TableLayoutPanel();
            var header = new Panel();
            var navigationPanel = new FlowLayoutPanel();
            var title = new Label();
            var subtitle = new Label();
            var searchPanel = new Panel();
            var searchLabel = new Label();
            var editorPanel = new Panel();
            var sectionTitle = new Label();
            var idLabel = new Label();
            var nameLabel = new Label();
            var phoneLabel = new Label();
            var rankLabel = new Label();
            var addressLabel = new Label();
            var pointsLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            layout.ColumnCount = 1;
            layout.RowCount = 4;
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(24);
            layout.BackColor = Color.FromArgb(245, 247, 250);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 270F));

            header.Dock = DockStyle.Fill;
            title.AutoSize = true;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(31, 41, 55);
            title.Location = new Point(0, 0);
            title.Text = "Quản lý khách hàng";
            subtitle.AutoSize = true;
            subtitle.Font = new Font("Segoe UI", 9F);
            subtitle.ForeColor = Color.FromArgb(107, 114, 128);
            subtitle.Location = new Point(3, 43);
            subtitle.Text = "Quản lý hồ sơ, hạng thành viên và điểm thưởng";
            navigationPanel.Dock = DockStyle.Right;
            navigationPanel.Width = 340;
            navigationPanel.FlowDirection = FlowDirection.RightToLeft;
            navigationPanel.WrapContents = false;
            navigationPanel.BackColor = Color.Transparent;
            btnBackToCategories.BackColor = Color.FromArgb(31, 78, 64);
            btnBackToCategories.FlatStyle = FlatStyle.Flat;
            btnBackToCategories.FlatAppearance.BorderSize = 0;
            btnBackToCategories.ForeColor = Color.White;
            btnBackToCategories.Size = new Size(205, 40);
            btnBackToCategories.Margin = new Padding(5, 15, 5, 15);
            btnBackToCategories.Text = "Quay lại danh mục";
            btnBackToCategories.Click += btnBackToCategories_Click;
            btnLogout.BackColor = Color.FromArgb(220, 38, 38);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.ForeColor = Color.White;
            btnLogout.Size = new Size(110, 40);
            btnLogout.Margin = new Padding(5, 15, 5, 15);
            btnLogout.Text = "Đăng xuất";
            btnLogout.Click += btnLogout_Click;
            navigationPanel.Controls.Add(btnLogout);
            navigationPanel.Controls.Add(btnBackToCategories);
            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            header.Controls.Add(navigationPanel);

            searchPanel.Dock = DockStyle.Fill;
            searchLabel.AutoSize = true;
            searchLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            searchLabel.ForeColor = Color.FromArgb(55, 65, 81);
            searchLabel.Location = new Point(3, 19);
            searchLabel.Text = "Tìm khách hàng";
            txtKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyword.Font = new Font("Segoe UI", 10F);
            txtKeyword.Location = new Point(125, 13);
            txtKeyword.Size = new Size(505, 30);
            txtKeyword.PlaceholderText = "Nhập tên hoặc số điện thoại...";
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(640, 11);
            btnSearch.Size = new Size(105, 34);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            btnLoad.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoad.BackColor = Color.White;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnLoad.Location = new Point(755, 11);
            btnLoad.Size = new Size(105, 34);
            btnLoad.Text = "Làm mới";
            btnLoad.Click += btnLoad_Click;
            searchPanel.Controls.Add(searchLabel);
            searchPanel.Controls.Add(txtKeyword);
            searchPanel.Controls.Add(btnSearch);
            searchPanel.Controls.Add(btnLoad);

            dgvCustomers.AccessibleDescription = "Danh sách khách hàng";
            dgvCustomers.AccessibleName = "dgvCustomers";
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;
            dgvCustomers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCustomers.ColumnHeadersHeight = 42;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 78, 64);
            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCustomers.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvCustomers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCustomers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvCustomers.RowTemplate.Height = 34;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            editorPanel.Dock = DockStyle.Fill;
            editorPanel.BackColor = Color.White;
            sectionTitle.AutoSize = true;
            sectionTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sectionTitle.ForeColor = Color.FromArgb(31, 41, 55);
            sectionTitle.Location = new Point(18, 12);
            sectionTitle.Text = "Thông tin khách hàng";
            idLabel.AutoSize = true;
            idLabel.Location = new Point(20, 52);
            idLabel.Text = "Mã khách hàng";
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(145, 52);
            nameLabel.Text = "Họ và tên *";
            phoneLabel.AutoSize = true;
            phoneLabel.Location = new Point(425, 52);
            phoneLabel.Text = "Số điện thoại *";
            rankLabel.AutoSize = true;
            rankLabel.Location = new Point(650, 52);
            rankLabel.Text = "Hạng thành viên";
            txtCustomerId.Location = new Point(20, 76);
            txtCustomerId.Size = new Size(105, 27);
            txtCustomerId.ReadOnly = true;
            txtCustomerId.BackColor = Color.FromArgb(243, 244, 246);
            txtCustomerId.PlaceholderText = "Tự động";
            txtCustomerName.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtCustomerName.Location = new Point(145, 76);
            txtCustomerName.Size = new Size(255, 27);
            txtCustomerName.PlaceholderText = "Nhập họ và tên";
            txtPhoneNumber.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtPhoneNumber.Location = new Point(425, 76);
            txtPhoneNumber.Size = new Size(205, 27);
            txtPhoneNumber.PlaceholderText = "Nhập số điện thoại";
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(650, 76);
            cboMembershipRank.Size = new Size(210, 27);
            cboMembershipRank.SelectedIndex = 0;
            addressLabel.AutoSize = true;
            addressLabel.Location = new Point(20, 119);
            addressLabel.Text = "Địa chỉ";
            pointsLabel.AutoSize = true;
            pointsLabel.Location = new Point(650, 119);
            pointsLabel.Text = "Điểm thưởng";
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.Location = new Point(20, 143);
            txtAddress.Size = new Size(610, 27);
            txtAddress.PlaceholderText = "Nhập địa chỉ khách hàng";
            txtRewardPoints.Location = new Point(650, 143);
            txtRewardPoints.Size = new Size(210, 27);
            txtRewardPoints.Text = "0";
            txtRewardPoints.PlaceholderText = "0";
            btnAdd.BackColor = Color.FromArgb(22, 163, 74);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(20, 205);
            btnAdd.Size = new Size(115, 38);
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.BackColor = Color.FromArgb(37, 99, 235);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(147, 205);
            btnUpdate.Size = new Size(115, 38);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(274, 205);
            btnDelete.Size = new Size(105, 38);
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            editorPanel.Controls.Add(sectionTitle);
            editorPanel.Controls.Add(idLabel);
            editorPanel.Controls.Add(nameLabel);
            editorPanel.Controls.Add(phoneLabel);
            editorPanel.Controls.Add(rankLabel);
            editorPanel.Controls.Add(addressLabel);
            editorPanel.Controls.Add(pointsLabel);
            editorPanel.Controls.Add(txtCustomerId);
            editorPanel.Controls.Add(txtCustomerName);
            editorPanel.Controls.Add(txtPhoneNumber);
            editorPanel.Controls.Add(cboMembershipRank);
            editorPanel.Controls.Add(txtAddress);
            editorPanel.Controls.Add(txtRewardPoints);
            editorPanel.Controls.Add(btnAdd);
            editorPanel.Controls.Add(btnUpdate);
            editorPanel.Controls.Add(btnDelete);

            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(searchPanel, 0, 1);
            layout.Controls.Add(dgvCustomers, 0, 2);
            layout.Controls.Add(editorPanel, 0, 3);
            Controls.Add(layout);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1100, 800);
            MinimumSize = new Size(980, 700);
            Font = new Font("Segoe UI", 9F);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng - Mini Supermarket";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCustomers;
        private TextBox txtCustomerId;
        private TextBox txtCustomerName;
        private TextBox txtPhoneNumber;
        private TextBox txtAddress;
        private TextBox txtRewardPoints;
        private TextBox txtKeyword;
        private ComboBox cboMembershipRank;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnBackToCategories;
        private Button btnLogout;
    }
}