using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormQuickReport : Form
{
    private readonly DateTimePicker date = new() { Format = DateTimePickerFormat.Short };
    private readonly Label result = new() { AutoSize = true, Font = new Font("Segoe UI", 14), MaximumSize = new Size(700, 0) };
    public FormQuickReport()
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(30) };
        var run = new Button { Text = "Xem báo cáo", Width = 160, Height = 40 };
        run.Click += async (_, _) => await LoadReport();
        panel.Controls.AddRange([new Label { Text = "Ngày báo cáo", AutoSize = true }, date, run, result]);
        Controls.Add(panel);
    }

    private async Task LoadReport()
    {
        if (SessionManager.CurrentRole != "Admin") { MessageBox.Show("Bạn không có quyền xem báo cáo."); return; }
        try
        {
            var report = await ApiClientService.Client.GetFromJsonAsync<ReportDto>($"reports/daily?date={date.Value:yyyy-MM-dd}");
            if (report is not null) result.Text = $"Số hóa đơn: {report.TotalOrders}\nDoanh thu: {report.TotalRevenue:N0} đ\nBán chạy: {report.BestSeller ?? "Chưa có"}";
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Không tải được báo cáo"); }
    }

    private sealed class ReportDto { public int TotalOrders { get; set; } public decimal TotalRevenue { get; set; } public string? BestSeller { get; set; } }
}
