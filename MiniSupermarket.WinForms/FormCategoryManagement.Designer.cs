namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            dgvCategories = new DataGridView();
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnViewCustomers = new Button();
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
            var descriptionLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            layout.ColumnCount = 1;
            layout.RowCount = 4;
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(24);
            layout.BackColor = Color.FromArgb(245, 247, 250);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 230F));

            header.Dock = DockStyle.Fill;
            title.AutoSize = true;
            title.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(31, 41, 55);
            title.Location = new Point(0, 0);
            title.Text = "Quản lý danh mục";
            subtitle.AutoSize = true;
            subtitle.Font = new Font("Segoe UI", 9F);
            subtitle.ForeColor = Color.FromArgb(107, 114, 128);
            subtitle.Location = new Point(3, 43);
            subtitle.Text = "Theo dõi và cập nhật các nhóm hàng trong cửa hàng";
            navigationPanel.Dock = DockStyle.Right;
            navigationPanel.Width = 340;
            navigationPanel.FlowDirection = FlowDirection.RightToLeft;
            navigationPanel.WrapContents = false;
            navigationPanel.BackColor = Color.Transparent;
            btnViewCustomers.BackColor = Color.FromArgb(31, 78, 64);
            btnViewCustomers.FlatStyle = FlatStyle.Flat;
            btnViewCustomers.FlatAppearance.BorderSize = 0;
            btnViewCustomers.ForeColor = Color.White;
            btnViewCustomers.Size = new Size(205, 40);
            btnViewCustomers.Margin = new Padding(5, 15, 5, 15);
            btnViewCustomers.Text = "Danh sách khách hàng";
            btnViewCustomers.Click += btnViewCustomers_Click;
            btnLogout.BackColor = Color.FromArgb(220, 38, 38);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.ForeColor = Color.White;
            btnLogout.Size = new Size(110, 40);
            btnLogout.Margin = new Padding(5, 15, 5, 15);
            btnLogout.Text = "Đăng xuất";
            btnLogout.Click += btnLogout_Click;
            navigationPanel.Controls.Add(btnLogout);
            navigationPanel.Controls.Add(btnViewCustomers);
            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            header.Controls.Add(navigationPanel);

            searchPanel.Dock = DockStyle.Fill;
            searchLabel.AutoSize = true;
            searchLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            searchLabel.ForeColor = Color.FromArgb(55, 65, 81);
            searchLabel.Location = new Point(3, 19);
            searchLabel.Text = "Tìm danh mục";
            txtKeyword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtKeyword.Font = new Font("Segoe UI", 10F);
            txtKeyword.Location = new Point(110, 13);
            txtKeyword.Size = new Size(520, 30);
            txtKeyword.PlaceholderText = "Nhập tên danh mục hoặc mô tả...";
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

            dgvCategories.AccessibleDescription = "Danh sách danh mục";
            dgvCategories.AccessibleName = "dgvCategories";
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.BackgroundColor = Color.White;
            dgvCategories.BorderStyle = BorderStyle.None;
            dgvCategories.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCategories.ColumnHeadersHeight = 42;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCategories.EnableHeadersVisualStyles = false;
            dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 78, 64);
            dgvCategories.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCategories.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCategories.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvCategories.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCategories.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dgvCategories.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvCategories.RowTemplate.Height = 34;
            dgvCategories.ReadOnly = true;
            dgvCategories.MultiSelect = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.CellClick += dgvCategories_CellClick;

            editorPanel.Dock = DockStyle.Fill;
            editorPanel.BackColor = Color.White;
            sectionTitle.AutoSize = true;
            sectionTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            sectionTitle.ForeColor = Color.FromArgb(31, 41, 55);
            sectionTitle.Location = new Point(18, 12);
            sectionTitle.Text = "Thông tin danh mục";
            idLabel.AutoSize = true;
            idLabel.Location = new Point(20, 52);
            idLabel.Text = "Mã danh mục";
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(165, 52);
            nameLabel.Text = "Tên danh mục *";
            descriptionLabel.AutoSize = true;
            descriptionLabel.Location = new Point(455, 52);
            descriptionLabel.Text = "Mô tả";
            txtId.Location = new Point(20, 76);
            txtId.Size = new Size(120, 27);
            txtId.ReadOnly = true;
            txtId.BackColor = Color.FromArgb(243, 244, 246);
            txtId.PlaceholderText = "Tự động";
            txtCategoryName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCategoryName.Location = new Point(165, 76);
            txtCategoryName.Size = new Size(270, 27);
            txtCategoryName.PlaceholderText = "Nhập tên danh mục";
            txtDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescription.Location = new Point(455, 76);
            txtDescription.Size = new Size(405, 54);
            txtDescription.Multiline = true;
            txtDescription.PlaceholderText = "Mô tả ngắn về danh mục";
            btnAdd.BackColor = Color.FromArgb(22, 163, 74);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(20, 155);
            btnAdd.Size = new Size(115, 38);
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.BackColor = Color.FromArgb(37, 99, 235);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(147, 155);
            btnUpdate.Size = new Size(115, 38);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(274, 155);
            btnDelete.Size = new Size(105, 38);
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            editorPanel.Controls.Add(sectionTitle);
            editorPanel.Controls.Add(idLabel);
            editorPanel.Controls.Add(nameLabel);
            editorPanel.Controls.Add(descriptionLabel);
            editorPanel.Controls.Add(txtId);
            editorPanel.Controls.Add(txtCategoryName);
            editorPanel.Controls.Add(txtDescription);
            editorPanel.Controls.Add(btnAdd);
            editorPanel.Controls.Add(btnUpdate);
            editorPanel.Controls.Add(btnDelete);

            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(searchPanel, 0, 1);
            layout.Controls.Add(dgvCategories, 0, 2);
            layout.Controls.Add(editorPanel, 0, 3);
            Controls.Add(layout);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1100, 760);
            MinimumSize = new Size(1000, 650);
            Font = new Font("Segoe UI", 9F);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý danh mục - Mini Supermarket";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCategories;
        private TextBox txtId;
        private TextBox txtCategoryName;
        private TextBox txtDescription;
        private TextBox txtKeyword;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
        private Button btnViewCustomers;
        private Button btnLogout;
    }
}