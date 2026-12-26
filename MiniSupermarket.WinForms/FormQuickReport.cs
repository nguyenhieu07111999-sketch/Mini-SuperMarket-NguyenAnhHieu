using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormQuickReport : Form
{
    private readonly DateTimePicker date = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
    private readonly DateTimePicker fromDate = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
    private readonly Label result = new() { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10), TextAlign = ContentAlignment.MiddleLeft, Text = "Chọn loại báo cáo để xem kết quả." };
    private readonly DataGridView details = new() { Dock = DockStyle.Fill, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly Label emptyState = new() { Dock = DockStyle.Fill, Text = "Chưa có dữ liệu để hiển thị.", TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.White, ForeColor = Color.FromArgb(100, 110, 120) };
    private readonly Button cancel = new() { Text = "Hủy hóa đơn đã chọn", Enabled = false };
    public FormQuickReport()
    {
        var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(18), BackColor = Color.FromArgb(245, 247, 250) };
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 122));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var filters = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 2, Padding = new Padding(10), Margin = Padding.Empty, BackColor = Color.White };
        for (var i = 0; i < 4; i++) filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        filters.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        filters.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var run = MakeButton("Báo cáo theo ngày");
        run.Click += async (_, _) => await LoadReport();
        var byCashier = MakeButton("Theo nhân viên");
        byCashier.Click += async (_, _) => await LoadCashiers(false);
        var byRange = MakeButton("Theo khoảng ngày");
        byRange.Click += async (_, _) => await LoadCashiers(true);
        var top = MakeButton("5 sản phẩm bán chạy");
        top.Click += async (_, _) => await LoadTopProducts();
        var orders = MakeButton("Danh sách hóa đơn");
        orders.Click += async (_, _) => await LoadOrders();
        StyleButton(cancel);
        cancel.Click += async (_, _) => await CancelOrder();
        fromDate.Value = date.Value;
        filters.Controls.Add(DateField("Từ ngày", fromDate), 0, 0);
        filters.Controls.Add(DateField("Đến ngày / ngày báo cáo", date), 1, 0);
        filters.Controls.Add(run, 2, 0);
        filters.Controls.Add(byRange, 3, 0);
        filters.Controls.Add(byCashier, 0, 1);
        filters.Controls.Add(top, 1, 1);
        filters.Controls.Add(orders, 2, 1);
        filters.Controls.Add(cancel, 3, 1);
        ShellLayout.StyleGrid(details);
        details.SelectionChanged += (_, _) => UpdateCancelButton();
        var summary = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12, 2, 12, 2), Margin = new Padding(0, 8, 0, 0) };
        summary.Controls.Add(result);
        var gridArea = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = Color.White };
        gridArea.Controls.Add(details);
        gridArea.Controls.Add(emptyState);
        page.Controls.Add(filters, 0, 0);
        page.Controls.Add(summary, 0, 1);
        page.Controls.Add(new Label { Text = "Chi tiết", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft }, 0, 2);
        page.Controls.Add(gridArea, 0, 3);
        Controls.Add(page);
    }

    private static TableLayoutPanel DateField(string label, DateTimePicker picker)
    {
        var field = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = new Padding(3, 0, 6, 0) };
        field.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        field.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        picker.Dock = DockStyle.Fill;
        picker.Margin = Padding.Empty;
        field.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        field.Controls.Add(picker, 0, 1);
        return field;
    }

    private static Button MakeButton(string text)
    {
        var button = new Button { Text = text };
        StyleButton(button);
        return button;
    }

    private static void StyleButton(Button button)
    {
        button.Dock = DockStyle.Fill;
        button.Margin = new Padding(4, 3, 4, 3);
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Color.FromArgb(210, 215, 220);
        button.BackColor = Color.White;
        button.UseVisualStyleBackColor = false;
    }

    private void ShowTable(bool hasRows, string emptyMessage = "Không có dữ liệu phù hợp.")
    {
        emptyState.Text = emptyMessage;
        emptyState.Visible = !hasRows;
        if (!hasRows) emptyState.BringToFront();
        else details.BringToFront();
        UpdateCancelButton();
    }

    private void UpdateCancelButton() => cancel.Enabled = !emptyState.Visible && details.CurrentRow?.DataBoundItem is OrderDto { CanCancel: true };

    private async Task LoadOrders()
    {
        try
        {
            var orders = await ApiClientService.Client.GetFromJsonAsync<List<OrderDto>>("reports/recent-orders");
            if (IsDisposed) return;
            details.DataSource = orders;
            if (details.Columns.Contains(nameof(OrderDto.OrderId))) details.Columns[nameof(OrderDto.OrderId)].HeaderText = "Mã hóa đơn";
            if (details.Columns.Contains(nameof(OrderDto.SoldAt))) details.Columns[nameof(OrderDto.SoldAt)].HeaderText = "Ngày bán";
            if (details.Columns.Contains(nameof(OrderDto.Customer))) details.Columns[nameof(OrderDto.Customer)].HeaderText = "Khách hàng";
            if (details.Columns.Contains(nameof(OrderDto.Total))) details.Columns[nameof(OrderDto.Total)].HeaderText = "Tổng tiền";
            ShellLayout.FormatMoneyColumn(details, nameof(OrderDto.Total));
            if (details.Columns.Contains(nameof(OrderDto.CashReceived))) details.Columns[nameof(OrderDto.CashReceived)].HeaderText = "Khách đưa";
            if (details.Columns.Contains(nameof(OrderDto.ChangeAmount))) details.Columns[nameof(OrderDto.ChangeAmount)].HeaderText = "Trả khách";
            ShellLayout.FormatMoneyColumn(details, nameof(OrderDto.CashReceived));
            ShellLayout.FormatMoneyColumn(details, nameof(OrderDto.ChangeAmount));
            if (details.Columns.Contains(nameof(OrderDto.CancelledAt))) details.Columns[nameof(OrderDto.CancelledAt)].HeaderText = "Thời gian hủy";
            if (details.Columns.Contains(nameof(OrderDto.CanCancel))) details.Columns[nameof(OrderDto.CanCancel)].Visible = false;
            result.Text = "Danh sách tối đa 100 hóa đơn gần nhất. Chọn một hóa đơn để hủy; hóa đơn mẫu cũ không thể hủy.";
            ShowTable(orders is { Count: > 0 }, "Chưa có hóa đơn nào.");
        }
        catch (Exception ex) { if (!IsDisposed) MessageBox.Show(ex.Message, "Không tải được hóa đơn"); }
    }

    private async Task CancelOrder()
    {
        if (details.CurrentRow?.DataBoundItem is not OrderDto order) { MessageBox.Show("Chọn Danh sách hóa đơn và chọn một hóa đơn."); return; }
        if (!order.CanCancel) { MessageBox.Show("Hóa đơn đã hủy hoặc là hóa đơn cũ không đủ dữ liệu để hoàn tác."); return; }
        if (MessageBox.Show($"Hủy hóa đơn #{order.OrderId}, hoàn tồn kho và trừ điểm đã cộng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            using var response = await ApiClientService.Client.DeleteAsync($"checkout/cancel/{order.OrderId}");
            if (!response.IsSuccessStatusCode) { MessageBox.Show(await response.Content.ReadAsStringAsync(), "Không hủy được hóa đơn"); return; }
            MessageBox.Show("Đã hủy hóa đơn và hoàn tồn kho.");
            await LoadOrders();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Chưa xác nhận được kết quả; tải lại danh sách"); }
    }

    private async Task LoadCashiers(bool useRange)
    {
        if (SessionManager.CurrentRole != "Admin") { MessageBox.Show("Bạn không có quyền xem báo cáo."); return; }
        if (useRange && fromDate.Value.Date > date.Value.Date) { MessageBox.Show("Ngày bắt đầu phải không sau ngày kết thúc."); return; }
        try
        {
            var path = useRange
                ? $"reports/revenue-by-date-range?fromDate={fromDate.Value:yyyy-MM-dd}&toDate={date.Value:yyyy-MM-dd}"
                : "reports/revenue-by-cashier";
            var report = await ApiClientService.Client.GetFromJsonAsync<RevenueReportDto>(path);
            if (report is null || IsDisposed) return;
            details.DataSource = report.Data;
            if (details.Columns.Contains(nameof(CashierRevenueDto.CashierUsername))) details.Columns[nameof(CashierRevenueDto.CashierUsername)].HeaderText = "Nhân viên";
            if (details.Columns.Contains(nameof(CashierRevenueDto.TotalOrders))) details.Columns[nameof(CashierRevenueDto.TotalOrders)].HeaderText = "Số hóa đơn";
            if (details.Columns.Contains(nameof(CashierRevenueDto.TotalRevenue))) details.Columns[nameof(CashierRevenueDto.TotalRevenue)].HeaderText = "Doanh thu";
            ShellLayout.FormatMoneyColumn(details, nameof(CashierRevenueDto.TotalRevenue));
            result.Text = $"Tổng doanh thu: {ShellLayout.FormatMoney(report.GrandTotalRevenue)}";
            ShowTable(report.Data.Count > 0);
        }
        catch (Exception ex) { if (!IsDisposed) MessageBox.Show(ex.Message, "Không tải được báo cáo"); }
    }

    private async Task LoadTopProducts()
    {
        if (SessionManager.CurrentRole != "Admin") { MessageBox.Show("Bạn không có quyền xem báo cáo."); return; }
        try
        {
            var products = await ApiClientService.Client.GetFromJsonAsync<List<TopProductDto>>("reports/top-products");
            if (IsDisposed) return;
            details.DataSource = products;
            if (details.Columns.Contains(nameof(TopProductDto.ProductId))) details.Columns[nameof(TopProductDto.ProductId)].HeaderText = "Mã SP";
            if (details.Columns.Contains(nameof(TopProductDto.ProductName))) details.Columns[nameof(TopProductDto.ProductName)].HeaderText = "Sản phẩm";
            if (details.Columns.Contains(nameof(TopProductDto.TotalQuantity))) details.Columns[nameof(TopProductDto.TotalQuantity)].HeaderText = "Số lượng bán";
            if (details.Columns.Contains(nameof(TopProductDto.TotalRevenue))) details.Columns[nameof(TopProductDto.TotalRevenue)].HeaderText = "Doanh thu";
            ShellLayout.FormatMoneyColumn(details, nameof(TopProductDto.TotalRevenue));
            result.Text = "Sản phẩm bán chạy";
            ShowTable(products is { Count: > 0 });
        }
        catch (Exception ex) { if (!IsDisposed) MessageBox.Show(ex.Message, "Không tải được báo cáo"); }
    }

    private async Task LoadReport()
    {
        if (SessionManager.CurrentRole != "Admin") { MessageBox.Show("Bạn không có quyền xem báo cáo."); return; }
        try
        {
            var reportDate = date.Value.Date;
            var report = await ApiClientService.Client.GetFromJsonAsync<ReportDto>($"reports/daily?date={reportDate:yyyy-MM-dd}");
            if (report is not null && !IsDisposed)
            {
                details.DataSource = null;
                result.Text = $"Ngày {reportDate:dd/MM/yyyy}   |   Số hóa đơn: {report.TotalOrders}   |   Doanh thu: {ShellLayout.FormatMoney(report.TotalRevenue)}\nBán chạy: {report.BestSeller ?? "Chưa có"}";
                ShowTable(false, "Báo cáo theo ngày được hiển thị ở phần tóm tắt phía trên.");
            }
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Không tải được báo cáo"); }
    }

    private sealed class ReportDto { public ReportDto() { } public int TotalOrders { get; set; } public decimal TotalRevenue { get; set; } public string? BestSeller { get; set; } }
    private sealed class OrderDto { public int OrderId { get; set; } public DateTimeOffset SoldAt { get; set; } public string Customer { get; set; } = ""; public decimal Total { get; set; } public decimal? CashReceived { get; set; } public decimal? ChangeAmount { get; set; } public DateTimeOffset? CancelledAt { get; set; } public bool CanCancel { get; set; } }
    private sealed class RevenueReportDto { public RevenueReportDto() { } public decimal GrandTotalRevenue { get; set; } public List<CashierRevenueDto> Data { get; set; } = []; }
    private sealed class CashierRevenueDto { public CashierRevenueDto() { } public string CashierUsername { get; set; } = ""; public int TotalOrders { get; set; } public decimal TotalRevenue { get; set; } }
    private sealed class TopProductDto { public TopProductDto() { } public int ProductId { get; set; } public string ProductName { get; set; } = ""; public long TotalQuantity { get; set; } public decimal TotalRevenue { get; set; } }
}
