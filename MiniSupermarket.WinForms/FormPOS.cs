using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormPOS : Form
{
    private readonly TextBox barcode = new() { Width = 240, PlaceholderText = "Quét mã vạch và nhấn Enter" };
    private readonly TextBox phone = new() { Width = 240, PlaceholderText = "SĐT tích điểm (không bắt buộc)" };
    private readonly TextBox cash = new() { Width = 240, PlaceholderText = "Tiền khách đưa (VD: 50.000)" };
    private readonly Label customer = new() { AutoSize = true, Text = "Khách vãng lai — không tích điểm" };
    private readonly Label productStatus = new() { AutoSize = true, MaximumSize = new Size(240, 0) };
    private readonly Label total = new() { AutoSize = true }, change = new() { AutoSize = true };
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly DataGridView catalog = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly Label catalogStatus = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Text = "Đang tải sản phẩm..." };
    private readonly List<CartItem> cart = new();
    private bool loadingProduct;
    private readonly Button checkout = new() { Text = "Thanh toán" };
    private int? selectedCustomerId;
    private PendingCheckout? pendingCheckout;
    private bool checkoutInProgress;
    private bool pendingFileProblem;
    private readonly string pendingFilePath;

    public FormPOS()
    {
        var accountKey = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(SessionManager.CurrentUsername.ToUpperInvariant())));
        pendingFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AnLacMiniSupermarket", $"checkout-{accountKey}.json");
        var panel = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 296, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(14), AutoScroll = true, BackColor = Color.White };
        ShellLayout.StyleGrid(grid);
        ShellLayout.StyleGrid(catalog);
        catalog.AutoGenerateColumns = false;
        catalog.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.Barcode), HeaderText = "Mã vạch", FillWeight = 75 });
        catalog.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.ProductName), HeaderText = "Sản phẩm", FillWeight = 140 });
        catalog.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.Price), HeaderText = "Giá bán", FillWeight = 75, DefaultCellStyle = ShellLayout.MoneyCellStyle() });
        catalog.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.StockQuantity), HeaderText = "Tồn", FillWeight = 50 });
        catalog.CellDoubleClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && catalog.Rows[e.RowIndex].DataBoundItem is ProductDto selected)
                await AddProduct(selected.Barcode);
        };
        grid.AutoGenerateColumns = false;
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.ProductId), HeaderText = "Mã SP", FillWeight = 50 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.ProductName), HeaderText = "Sản phẩm", FillWeight = 140 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.UnitPrice), HeaderText = "Đơn giá", DefaultCellStyle = ShellLayout.MoneyCellStyle() });
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "DecreaseQuantity", HeaderText = "", Text = "−", UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Width = 36, FlatStyle = FlatStyle.Flat });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.Quantity), HeaderText = "Số lượng", FillWeight = 65, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        grid.Columns.Add(new DataGridViewButtonColumn { Name = "IncreaseQuantity", HeaderText = "", Text = "+", UseColumnTextForButtonValue = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Width = 36, FlatStyle = FlatStyle.Flat });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(CartItem.TotalPrice), HeaderText = "Thành tiền", DefaultCellStyle = ShellLayout.MoneyCellStyle() });
        grid.CellContentClick += async (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || grid.Rows[e.RowIndex].DataBoundItem is not CartItem item) return;
            var action = grid.Columns[e.ColumnIndex].Name;
            if (action is not ("IncreaseQuantity" or "DecreaseQuantity")) return;
            if (pendingCheckout is not null || checkoutInProgress) { productStatus.Text = "Hãy xác nhận kết quả thanh toán trước."; return; }
            if (loadingProduct) { productStatus.Text = "Đang kiểm tra sản phẩm, vui lòng chờ."; return; }
            if (action == "DecreaseQuantity")
            {
                if (item.Quantity <= 1) { productStatus.Text = "Số lượng tối thiểu là 1. Chọn Bỏ sản phẩm để xóa."; return; }
                item.Quantity--;
                productStatus.Text = "Đã giảm số lượng.";
                RefreshCart(item.ProductId);
                return;
            }
            var itemBarcode = item.Barcode;
            if (string.IsNullOrEmpty(itemBarcode) && catalog.DataSource is List<ProductDto> products)
                itemBarcode = products.FirstOrDefault(p => p.ProductId == item.ProductId)?.Barcode ?? "";
            if (string.IsNullOrEmpty(itemBarcode)) { productStatus.Text = "Không tìm thấy mã vạch. Hãy bỏ sản phẩm và thêm lại."; return; }
            await AddProduct(itemBarcode, item);
        };
        total.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        total.ForeColor = Color.FromArgb(31, 78, 64);
        var addBarcode = new Button { Text = "Thêm theo mã vạch" };
        addBarcode.Click += async (_, _) => await AddProduct(barcode.Text);
        var findCustomer = new Button { Text = "Tìm khách hàng" };
        findCustomer.Click += async (_, _) => await FindCustomer();
        var remove = new Button { Text = "Bỏ sản phẩm" };
        remove.Click += (_, _) =>
        {
            if (pendingCheckout is not null || loadingProduct) return;
            if (grid.CurrentRow?.DataBoundItem is not CartItem item) return;
            cart.Remove(item);
            RefreshCart();
        };
        var clear = new Button { Text = "Hủy giỏ" };
        clear.Click += (_, _) => { if (pendingCheckout is null && !loadingProduct) { cart.Clear(); RefreshCart(); } };
        checkout.Click += async (_, _) => await SubmitCheckout();
        foreach (var button in new[] { addBarcode, findCustomer, remove, clear, checkout })
        {
            button.Size = new Size(250, 34);
            button.Margin = new Padding(0, 4, 0, 0);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            button.BackColor = Color.White;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.UseVisualStyleBackColor = false;
        }
        foreach (var input in new[] { barcode, phone, cash })
        {
            input.Width = 250;
            input.Margin = new Padding(0, 3, 0, 0);
        }
        productStatus.AutoSize = false;
        productStatus.Size = new Size(250, 40);
        productStatus.MaximumSize = Size.Empty;
        productStatus.Margin = new Padding(0, 4, 0, 0);
        customer.MaximumSize = new Size(250, 0);
        customer.Margin = new Padding(0, 5, 0, 0);
        total.Margin = new Padding(0, 3, 0, 0);
        change.Margin = new Padding(0, 5, 0, 0);
        var cartActions = new TableLayoutPanel { Width = 250, Height = 34, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 4, 0, 0) };
        cartActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        cartActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        cartActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        remove.Dock = DockStyle.Fill;
        remove.Margin = new Padding(0, 0, 3, 0);
        clear.Dock = DockStyle.Fill;
        clear.Margin = new Padding(3, 0, 0, 0);
        cartActions.Controls.Add(remove, 0, 0);
        cartActions.Controls.Add(clear, 1, 0);
        checkout.Height = 40;
        checkout.Margin = new Padding(0, 10, 0, 0);
        checkout.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        panel.Controls.AddRange([
            SectionLabel("Sản phẩm", 0), barcode, addBarcode, productStatus,
            SectionLabel("Khách hàng", 4),
            new Label { Text = "Muốn tích điểm: nhập SĐT và tìm khách hàng. Không tích điểm: để trống.", AutoSize = true, MaximumSize = new Size(250, 0), Margin = new Padding(0, 4, 0, 0) },
            phone, findCustomer, customer,
            SectionLabel("Giỏ hàng", 12), cartActions,
            SectionLabel("Thanh toán", 12), new Label { Text = "Tổng tiền", AutoSize = true, Margin = new Padding(0, 4, 0, 0) }, total,
            cash, change, checkout
        ]);
        barcode.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await AddProduct(barcode.Text); } };
        cash.TextChanged += (_, _) => UpdateTotals();
        cash.Leave += (_, _) => { if (ShellLayout.TryParseMoney(cash.Text, out var value)) cash.Text = ShellLayout.FormatMoneyInput(value); };
        phone.TextChanged += (_, _) => { selectedCustomerId = null; customer.Text = string.IsNullOrWhiteSpace(phone.Text) ? "Khách vãng lai — không tích điểm" : "Chưa xác nhận số điện thoại."; };
        var workspace = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(12) };
        workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        workspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        workspace.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        workspace.Controls.Add(new Label { Text = "Sản phẩm — nhấp đúp để thêm vào giỏ", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9, FontStyle.Bold) }, 0, 0);
        workspace.Controls.Add(catalog, 0, 1);
        var catalogFooter = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 4, 0, 4), Margin = Padding.Empty };
        catalogFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        catalogFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        catalogFooter.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var reloadCatalog = new Button { Text = "Tải lại", Dock = DockStyle.Fill, Margin = Padding.Empty };
        reloadCatalog.Click += async (_, _) => await LoadCatalog();
        catalogFooter.Controls.Add(catalogStatus, 0, 0);
        catalogFooter.Controls.Add(reloadCatalog, 1, 0);
        workspace.Controls.Add(catalogFooter, 0, 2);
        workspace.Controls.Add(new Label { Text = "Giỏ hàng", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9, FontStyle.Bold) }, 0, 3);
        workspace.Controls.Add(grid, 0, 4);
        Controls.Add(workspace);
        Controls.Add(panel);
        Load += async (_, _) => await LoadCatalog();
        RestorePendingCheckout();
        RefreshCart();
    }

    private static Label SectionLabel(string text, int topMargin) => new()
    {
        Text = text, AutoSize = true, Margin = new Padding(0, topMargin, 0, 0),
        Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(31, 41, 55)
    };

    private async Task LoadCatalog()
    {
        catalogStatus.Text = "Đang tải sản phẩm...";
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("ado-products/pos-catalog", timeout.Token) ?? new List<ProductDto>();
            if (IsDisposed) return;
            catalog.DataSource = products;
            catalogStatus.Text = products.Count == 0 ? "Chưa có sản phẩm." : $"Có {products.Count} sản phẩm.";
        }
        catch (Exception)
        {
            if (!IsDisposed) catalogStatus.Text = "Không tải được sản phẩm. Kiểm tra API rồi chọn Tải lại.";
        }
    }

    private async Task AddProduct(string barcodeValue, CartItem? expectedItem = null)
    {
        if (pendingCheckout is not null) { productStatus.Text = "Hãy xác nhận kết quả thanh toán trước."; return; }
        if (string.IsNullOrWhiteSpace(barcodeValue)) { productStatus.Text = "Nhập mã vạch để thêm sản phẩm."; return; }
        if (loadingProduct) return;
        loadingProduct = true;
        checkout.Enabled = false;
        productStatus.Text = "Đang tìm sản phẩm...";
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            using var response = await ApiClientService.Client.GetAsync($"ado-products/barcode/{Uri.EscapeDataString(barcodeValue.Trim())}", timeout.Token);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) { productStatus.Text = "Không tìm thấy sản phẩm."; return; }
            response.EnsureSuccessStatusCode();
            var product = await response.Content.ReadFromJsonAsync<ProductDto>();
            if (product is null || IsDisposed) return;
            var item = cart.FirstOrDefault(x => x.ProductId == product.ProductId);
            if (expectedItem is not null && !ReferenceEquals(item, expectedItem)) { productStatus.Text = "Sản phẩm không còn trong giỏ hàng."; return; }
            if (item is not null && item.UnitPrice != product.Price) { productStatus.Text = "Giá đã thay đổi. Hãy bỏ sản phẩm và thêm lại."; return; }
            if ((item?.Quantity ?? 0) >= product.StockQuantity) { productStatus.Text = "Số lượng vượt quá tồn kho."; return; }
            if (item is null) cart.Add(new CartItem { ProductId = product.ProductId, Barcode = product.Barcode, ProductName = product.ProductName, UnitPrice = product.Price, Quantity = 1 });
            else item.Quantity++;
            barcode.Clear();
            productStatus.Text = "Đã thêm vào giỏ.";
            RefreshCart(product.ProductId);
        }
        catch (Exception) { if (!IsDisposed) productStatus.Text = "Không tải được sản phẩm. Kiểm tra API và thử lại."; }
        finally { loadingProduct = false; if (!IsDisposed) RefreshCart(expectedItem?.ProductId); }
    }

    private async Task FindCustomer()
    {
        if (pendingCheckout is not null) return;
        var requestedPhone = phone.Text.Trim();
        if (requestedPhone.Length == 0) { selectedCustomerId = null; customer.Text = "Khách vãng lai — không tích điểm"; return; }
        try
        {
            var results = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(requestedPhone)}");
            if (IsDisposed || phone.Text.Trim() != requestedPhone || pendingCheckout is not null) return;
            var match = results?.FirstOrDefault(c => c.PhoneNumber == requestedPhone);
            selectedCustomerId = match?.CustomerId;
            customer.Text = match is null ? "Không tìm thấy khách hàng. Kiểm tra lại SĐT hoặc để trống nếu không tích điểm." : $"Tích điểm cho: {match.CustomerName} - {match.MembershipRank}";
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi kết nối"); }
    }

    private void RefreshCart(int? selectedProductId = null)
    {
        selectedProductId ??= (grid.CurrentRow?.DataBoundItem as CartItem)?.ProductId;
        grid.DataSource = null;
        grid.DataSource = cart.ToList();
        if (selectedProductId.HasValue)
        {
            foreach (DataGridViewRow row in grid.Rows)
                if (row.DataBoundItem is CartItem selected && selected.ProductId == selectedProductId.Value)
                { grid.CurrentCell = row.Cells[0]; break; }
        }
        checkout.Enabled = cart.Count > 0 && !checkoutInProgress && !loadingProduct && !pendingFileProblem;
        UpdateTotals();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F9 && checkout.Enabled) { checkout.PerformClick(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private async Task SubmitCheckout()
    {
        if (checkoutInProgress || cart.Count == 0 || loadingProduct) return;
        if (pendingCheckout is null)
        {
            if (!string.IsNullOrWhiteSpace(phone.Text) && selectedCustomerId is null)
            {
                MessageBox.Show("Để tích điểm, hãy nhập đúng số điện thoại và nhấn Tìm khách hàng. Nếu không tích điểm, hãy để trống số điện thoại.");
                return;
            }
            var amount = cart.Sum(item => item.TotalPrice);
            if (!ShellLayout.TryParseMoney(cash.Text, out var paid) || paid < amount)
            {
                MessageBox.Show("Tiền khách đưa chưa hợp lệ hoặc chưa đủ.");
                return;
            }
            if (paid > 9999999999999999.99m)
            {
                MessageBox.Show("Tiền khách đưa vượt quá giới hạn cho phép.");
                return;
            }
            if (MessageBox.Show($"Tổng tiền: {ShellLayout.FormatMoney(amount)}\nTiền khách đưa: {ShellLayout.FormatMoney(paid)}\nTiền trả khách: {ShellLayout.FormatMoney(paid - amount)}\n\nXác nhận thanh toán?", "Xác nhận thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            var nextCheckout = new PendingCheckout(Guid.NewGuid(), selectedCustomerId,
                cart.Select(item => new PendingItem(item.ProductId, item.Quantity, item.UnitPrice)).ToArray(), paid);
            try
            {
                SavePendingCheckout(nextCheckout);
                pendingCheckout = nextCheckout;
            }
            catch (Exception)
            {
                productStatus.Text = "Không lưu được yêu cầu thanh toán. Hãy kiểm tra quyền ghi trên máy.";
                return;
            }
        }

        checkoutInProgress = true;
        checkout.Enabled = false;
        phone.Enabled = false;
        cash.Enabled = false;
        productStatus.Text = "Đang xác nhận thanh toán...";
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
            using var response = await ApiClientService.Client.PostAsJsonAsync("checkout", pendingCheckout, timeout.Token);
            if (response.IsSuccessStatusCode)
            {
                var receipt = await response.Content.ReadFromJsonAsync<CheckoutReceipt>(cancellationToken: timeout.Token);
                if (receipt is null) throw new InvalidOperationException("Không đọc được kết quả thanh toán.");
                var loyaltyMessage = pendingCheckout.CustomerId is null ? "Khách vãng lai — không tích điểm" : $"Điểm cộng: {receipt.RewardPointsAdded}";
                var cashMessage = receipt.CashReceived.HasValue && receipt.ChangeAmount.HasValue
                    ? $"Tiền khách đưa: {ShellLayout.FormatMoney(receipt.CashReceived.Value)}\nTiền trả khách: {ShellLayout.FormatMoney(receipt.ChangeAmount.Value)}"
                    : "Hóa đơn cũ chưa lưu tiền khách đưa và tiền trả khách.";
                File.Delete(pendingFilePath);
                pendingCheckout = null;
                cart.Clear();
                phone.Clear();
                cash.Clear();
                productStatus.Text = "Thanh toán thành công.";
                MessageBox.Show($"Hóa đơn #{receipt.OrderId}\nTổng tiền: {ShellLayout.FormatMoney(receipt.FinalAmount)}\n{cashMessage}\n{loyaltyMessage}", "Thanh toán thành công");
                await LoadCatalog();
            }
            else if (response.StatusCode is System.Net.HttpStatusCode.BadRequest or System.Net.HttpStatusCode.Conflict)
            {
                File.Delete(pendingFilePath);
                pendingCheckout = null;
                MessageBox.Show(await response.Content.ReadAsStringAsync(), "Không thể thanh toán");
            }
            else
            {
                productStatus.Text = "Chưa xác nhận được kết quả. Nhấn Thanh toán để kiểm tra lại.";
            }
        }
        catch (Exception)
        {
            if (!IsDisposed) productStatus.Text = "Chưa xác nhận được kết quả. Nhấn Thanh toán để kiểm tra lại.";
        }
        finally
        {
            checkoutInProgress = false;
            if (!IsDisposed)
            {
                phone.Enabled = pendingCheckout is null;
                cash.Enabled = pendingCheckout is null;
                checkout.Text = pendingCheckout is null ? "Thanh toán" : "Kiểm tra lại thanh toán";
                RefreshCart();
            }
        }
    }

    private void SavePendingCheckout(PendingCheckout request)
    {
        var directory = Path.GetDirectoryName(pendingFilePath)!;
        Directory.CreateDirectory(directory);
        var temporaryPath = Path.Combine(directory, $"pending-{Guid.NewGuid():N}.tmp");
        try
        {
            using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, request);
                stream.Flush(true);
            }
            File.Move(temporaryPath, pendingFilePath, false);
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }
    }

    private void RestorePendingCheckout()
    {
        if (!File.Exists(pendingFilePath)) return;
        try
        {
            var saved = JsonSerializer.Deserialize<PendingCheckout>(File.ReadAllText(pendingFilePath));
            if (saved is null || saved.RequestId == Guid.Empty || saved.Items is null || saved.Items.Length == 0)
                throw new InvalidDataException("Yêu cầu thanh toán không hợp lệ.");
            pendingCheckout = saved;
            cart.Clear();
            cart.AddRange(saved.Items.Select(item => new CartItem { ProductId = item.ProductId,
                ProductName = $"Sản phẩm #{item.ProductId}", Quantity = item.Quantity, UnitPrice = item.ExpectedUnitPrice }));
            phone.Enabled = false;
            cash.Enabled = false;
            if (saved.CashReceived.HasValue) cash.Text = ShellLayout.FormatMoneyInput(saved.CashReceived.Value);
            checkout.Text = "Kiểm tra lại thanh toán";
            productStatus.Text = "Có giao dịch chưa xác nhận. Nhấn Kiểm tra lại thanh toán.";
        }
        catch (Exception)
        {
            pendingFileProblem = true;
            productStatus.Text = "Không đọc được giao dịch chưa xác nhận. Hãy kiểm tra tệp thanh toán trên máy.";
        }
    }

    public sealed record PendingCheckout(Guid RequestId, int? CustomerId, PendingItem[] Items, decimal? CashReceived = null);
    public sealed record PendingItem(int ProductId, int Quantity, decimal ExpectedUnitPrice);
    private sealed class CheckoutReceipt
    {
        public CheckoutReceipt() { }
        public int OrderId { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPointsAdded { get; set; }
        public decimal? CashReceived { get; set; }
        public decimal? ChangeAmount { get; set; }
    }

    private void UpdateTotals()
    {
        var amount = cart.Sum(c => c.TotalPrice);
        total.Text = ShellLayout.FormatMoney(amount);
        change.Text = ShellLayout.TryParseMoney(cash.Text, out var paid) ? (paid >= amount ? $"Tiền thừa: {ShellLayout.FormatMoney(paid - amount)}" : "Chưa đủ tiền") : $"Tiền thừa: {ShellLayout.FormatMoney(0)}";
    }

    private sealed class CartItem
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
