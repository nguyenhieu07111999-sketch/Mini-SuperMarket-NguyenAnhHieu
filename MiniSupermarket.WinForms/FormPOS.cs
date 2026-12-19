using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormPOS : Form
{
    private readonly TextBox barcode = new() { Width = 240, PlaceholderText = "Quét mã vạch và nhấn Enter" };
    private readonly TextBox phone = new() { Width = 240, PlaceholderText = "Số điện thoại khách hàng" };
    private readonly TextBox cash = new() { Width = 240, PlaceholderText = "Tiền khách đưa" };
    private readonly Label customer = new() { AutoSize = true, Text = "Khách vãng lai" };
    private readonly Label productStatus = new() { AutoSize = true, MaximumSize = new Size(240, 0) };
    private readonly Label total = new() { AutoSize = true }, change = new() { AutoSize = true };
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly List<CartItem> cart = new();
    private bool loadingProduct;

    public FormPOS()
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 280, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(16), AutoScroll = true, BackColor = Color.White };
        ShellLayout.StyleGrid(grid);
        grid.AutoGenerateColumns = false;
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.ProductId), HeaderText = "Mã SP", FillWeight = 50 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.ProductName), HeaderText = "Sản phẩm", FillWeight = 140 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.UnitPrice), HeaderText = "Đơn giá", DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.Quantity), HeaderText = "Số lượng", FillWeight = 65 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.TotalPrice), HeaderText = "Thành tiền", DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        total.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        total.ForeColor = Color.FromArgb(31, 78, 64);
        panel.Controls.AddRange([new Label { Text = "Mã vạch", AutoSize = true }, barcode, productStatus, new Label { Text = "Khách hàng", AutoSize = true }, phone, customer,
            new Label { Text = "Tổng tiền", AutoSize = true }, total, cash, change]);
        var findCustomer = new Button { Text = "Tìm khách hàng" };
        findCustomer.Click += async (_, _) => await FindCustomer();
        panel.Controls.Add(findCustomer);
        var remove = new Button { Text = "Bỏ sản phẩm đã chọn" };
        remove.Click += (_, _) =>
        {
            if (grid.CurrentRow?.DataBoundItem is not CartItem item) return;
            cart.Remove(item);
            RefreshCart();
        };
        panel.Controls.Add(remove);
        var clear = new Button { Text = "Hủy giỏ" };
        clear.Click += (_, _) => { cart.Clear(); RefreshCart(); };
        panel.Controls.Add(clear);
        var checkout = new Button { Text = "Thanh toán", Enabled = false };
        panel.Controls.Add(checkout);
        foreach (var button in new[] { findCustomer, remove, clear, checkout })
        {
            button.Size = new Size(240, 36);
            button.Margin = new Padding(3, 5, 3, 3);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            button.BackColor = Color.White;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.UseVisualStyleBackColor = false;
        }
        panel.Controls.Add(new Label { Text = "Thanh toán sẽ triển khai ở buổi 5.", AutoSize = true, MaximumSize = new Size(240, 0) });
        barcode.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await AddProduct(); } };
        cash.TextChanged += (_, _) => UpdateTotals();
        phone.TextChanged += (_, _) => customer.Text = "Khách vãng lai";
        Controls.Add(grid);
        Controls.Add(panel);
        RefreshCart();
    }

    private async Task AddProduct()
    {
        if (string.IsNullOrWhiteSpace(barcode.Text) || loadingProduct) return;
        loadingProduct = true;
        productStatus.Text = "Đang tìm sản phẩm...";
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            using var response = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode.Text.Trim())}", timeout.Token);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) { productStatus.Text = "Không tìm thấy sản phẩm."; return; }
            response.EnsureSuccessStatusCode();
            var product = await response.Content.ReadFromJsonAsync<ProductDto>();
            if (product is null) return;
            var item = cart.FirstOrDefault(x => x.ProductId == product.ProductId);
            if ((item?.Quantity ?? 0) >= product.StockQuantity) { productStatus.Text = "Số lượng vượt quá tồn kho."; return; }
            if (item is null) cart.Add(new CartItem { ProductId = product.ProductId, ProductName = product.ProductName, UnitPrice = product.Price, Quantity = 1 });
            else item.Quantity++;
            barcode.Clear();
            productStatus.Text = "Đã thêm vào giỏ.";
            RefreshCart();
        }
        catch (Exception) { if (!IsDisposed) productStatus.Text = "Không tải được sản phẩm. Kiểm tra API và thử lại."; }
        finally { loadingProduct = false; }
    }

    private async Task FindCustomer()
    {
        if (string.IsNullOrWhiteSpace(phone.Text)) { customer.Text = "Khách vãng lai"; return; }
        try
        {
            var results = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(phone.Text.Trim())}");
            var match = results?.FirstOrDefault(c => c.PhoneNumber == phone.Text.Trim());
            customer.Text = match is null ? "Không tìm thấy khách hàng" : $"{match.CustomerName} - {match.MembershipRank}";
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi kết nối"); }
    }

    private void RefreshCart()
    {
        grid.DataSource = null;
        grid.DataSource = cart.ToList();
        UpdateTotals();
    }

    private void UpdateTotals()
    {
        var amount = cart.Sum(c => c.TotalPrice);
        total.Text = $"{amount:N0} đ";
        change.Text = decimal.TryParse(cash.Text, out var paid) ? (paid >= amount ? $"Tiền thừa: {paid - amount:N0} đ" : "Chưa đủ tiền") : "Tiền thừa: 0 đ";
    }

    private sealed class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
