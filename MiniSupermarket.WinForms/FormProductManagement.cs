using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormProductManagement : Form
{
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
    private readonly TextBox barcode = new(), name = new(), price = new() { PlaceholderText = "VD: 12.000" };
    private readonly NumericUpDown stock = new() { Maximum = 1000000 };
    private readonly ComboBox category = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label status = new() { AutoSize = true, MaximumSize = new Size(240, 0), Text = "Đang tải sản phẩm..." };
    private int selectedId;
    private int selectedStock;

    public FormProductManagement()
    {
        var fields = new FlowLayoutPanel { Dock = DockStyle.Right, Width = 280, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(12), AutoScroll = true, BackColor = Color.White };
        ShellLayout.StyleGrid(grid);
        grid.AutoGenerateColumns = false;
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.ProductId), HeaderText = "Mã SP", FillWeight = 55 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.Barcode), HeaderText = "Mã vạch" });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.ProductName), HeaderText = "Sản phẩm", FillWeight = 135 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.Price), HeaderText = "Giá bán", DefaultCellStyle = ShellLayout.MoneyCellStyle() });
        grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.StockQuantity), HeaderText = "Tồn", FillWeight = 55 });
        AddField(fields, "Mã vạch", barcode);
        AddField(fields, "Tên sản phẩm", name);
        AddField(fields, "Giá bán (₫)", price);
        price.Leave += (_, _) => { if (ShellLayout.TryParseMoney(price.Text, out var value)) price.Text = ShellLayout.FormatMoneyInput(value); };
        AddField(fields, "Tồn kho", stock);
        AddField(fields, "Danh mục", category);
        AddButton(fields, "Tải lại", async () => await LoadData());
        AddButton(fields, "Thêm", async () => await Save(false));
        AddButton(fields, "Cập nhật", async () => await Save(true));
        AddButton(fields, "Xóa", Delete);
        fields.Controls.Add(status);
        grid.SelectionChanged += (_, _) =>
        {
            if (grid.CurrentRow?.DataBoundItem is not ProductDto item) return;
            selectedId = item.ProductId;
            selectedStock = item.StockQuantity;
            barcode.Text = item.Barcode;
            name.Text = item.ProductName;
            price.Text = ShellLayout.FormatMoneyInput(item.Price);
            stock.Value = Math.Clamp(item.StockQuantity, stock.Minimum, stock.Maximum);
            category.SelectedValue = item.CategoryId;
        };
        Controls.Add(grid);
        Controls.Add(fields);
        Load += async (_, _) => await LoadData();
    }

    private static void AddField(FlowLayoutPanel panel, string label, Control control)
    {
        panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 8, 0, 2) });
        control.Width = 240;
        panel.Controls.Add(control);
    }

    private static void AddButton(FlowLayoutPanel panel, string text, Func<Task> action)
    {
        var button = new Button { Text = text, Width = 240, Height = 36 };
        button.Click += async (_, _) => { try { await action(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi"); } };
        panel.Controls.Add(button);
    }

    private async Task LoadData()
    {
        try
        {
            status.Text = "Đang tải sản phẩm...";
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories", timeout.Token);
            if (IsDisposed) return;
            category.DataSource = categories;
            category.DisplayMember = "CategoryName";
            category.ValueMember = "CategoryId";
            var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products", timeout.Token) ?? new List<ProductDto>();
            if (IsDisposed) return;
            grid.DataSource = products;
            status.Text = products.Count == 0 ? "Chưa có sản phẩm." : $"Có {products.Count} sản phẩm.";
        }
        catch (Exception) { if (!IsDisposed) status.Text = "Không tải được dữ liệu. Kiểm tra API và SQL Server, sau đó nhấn Tải lại."; }
    }

    private async Task Save(bool update)
    {
        if (category.SelectedValue is not int categoryId || (update && selectedId == 0)) { MessageBox.Show("Hãy chọn danh mục và sản phẩm cần sửa."); return; }
        if (!ShellLayout.TryParseMoney(price.Text, out var productPrice) || productPrice <= 0 || productPrice > 1000000000)
        {
            MessageBox.Show("Giá bán phải lớn hơn 0 và không quá 1.000.000.000 ₫. Ví dụ: 12.000 hoặc 12.000,50.");
            price.Focus();
            return;
        }
        var product = new ProductDto { Barcode = barcode.Text.Trim(), ProductName = name.Text.Trim(), Price = productPrice, StockQuantity = (int)stock.Value, CategoryId = categoryId, ExpectedStockQuantity = selectedStock };
        using var response = update ? await ApiClientService.Client.PutAsJsonAsync($"products/{selectedId}", product) : await ApiClientService.Client.PostAsJsonAsync("products", product);
        if (!response.IsSuccessStatusCode) { MessageBox.Show(await response.Content.ReadAsStringAsync(), "Không lưu được sản phẩm"); return; }
        await LoadData();
    }

    private async Task Delete()
    {
        if (selectedId == 0 || MessageBox.Show("Xóa sản phẩm đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        using var response = await ApiClientService.Client.DeleteAsync($"products/{selectedId}");
        if (!response.IsSuccessStatusCode) { MessageBox.Show(await response.Content.ReadAsStringAsync(), "Không xóa được sản phẩm"); return; }
        selectedId = 0;
        await LoadData();
    }
}

public sealed class ProductDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int CategoryId { get; set; }
    public int? ExpectedStockQuantity { get; set; }
}
