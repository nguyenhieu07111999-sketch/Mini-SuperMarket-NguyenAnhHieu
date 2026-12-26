namespace MiniSupermarket.WinForms;

internal static class ShellLayout
{
    private static readonly System.Globalization.CultureInfo VietnameseCulture = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
    private const string MoneyFormat = "#,##0.## '₫'";

    internal static string FormatMoney(decimal amount) => amount.ToString(MoneyFormat, VietnameseCulture);

    internal static string FormatMoneyInput(decimal amount) => amount.ToString("#,##0.##", VietnameseCulture);

    internal static bool TryParseMoney(string text, out decimal amount)
    {
        amount = 0;
        var value = text.Trim();
        return System.Text.RegularExpressions.Regex.IsMatch(value, @"^(?:[0-9]+|[0-9]{1,3}(?:\.[0-9]{3})+)(?:,[0-9]{1,2})?$")
            && decimal.TryParse(value, System.Globalization.NumberStyles.AllowThousands | System.Globalization.NumberStyles.AllowDecimalPoint,
                VietnameseCulture, out amount);
    }

    internal static DataGridViewCellStyle MoneyCellStyle() => new()
    {
        Format = MoneyFormat,
        FormatProvider = VietnameseCulture,
        NullValue = "—",
        Alignment = DataGridViewContentAlignment.MiddleRight
    };

    internal static void FormatMoneyColumn(DataGridView grid, string columnName)
    {
        if (grid.Columns.Contains(columnName))
            grid.Columns[columnName].DefaultCellStyle = MoneyCellStyle();
    }

    internal static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 78, 64);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 41, 55);
        grid.RowTemplate.Height = 32;
    }

    internal static TableLayoutPanel CreatePage(string heading, TextBox keyword, Button search, Button refresh, DataGridView grid, Label status, int editorHeight)
    {
        var page = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 5, BackColor = Color.FromArgb(245, 247, 250) };
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, editorHeight));
        page.Controls.Add(new Label { Text = heading, Font = new Font("Segoe UI", 15, FontStyle.Bold), AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        var searchRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        keyword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        keyword.Margin = new Padding(0, 0, 8, 0);
        search.Dock = DockStyle.None;
        refresh.Dock = DockStyle.None;
        search.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        refresh.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        search.Height = keyword.PreferredHeight;
        refresh.Height = keyword.PreferredHeight;
        search.Margin = new Padding(3, 0, 3, 0);
        refresh.Margin = new Padding(3, 0, 3, 0);
        search.TextAlign = ContentAlignment.MiddleCenter;
        refresh.TextAlign = ContentAlignment.MiddleCenter;
        searchRow.Controls.Add(keyword, 0, 0);
        searchRow.Controls.Add(search, 1, 0);
        searchRow.Controls.Add(refresh, 2, 0);
        page.Controls.Add(searchRow, 0, 1);
        page.Controls.Add(grid, 0, 2);
        status.Dock = DockStyle.Fill;
        status.ForeColor = Color.FromArgb(75, 85, 99);
        status.TextAlign = ContentAlignment.MiddleLeft;
        page.Controls.Add(status, 0, 3);
        return page;
    }

    internal static TableLayoutPanel CreateEditor(int columns)
    {
        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8), BackColor = Color.White, ColumnCount = columns, RowCount = columns == 4 ? 3 : 2, AutoScroll = true };
        for (var i = 0; i < columns; i++) editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / columns));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        if (columns == 4) editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        return editor;
    }

    internal static TableLayoutPanel AddField(TableLayoutPanel editor, int column, int row, string label, Control control)
    {
        var field = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = new Padding(4) };
        field.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        field.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        field.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        control.Margin = Padding.Empty;
        field.Controls.Add(control, 0, 1);
        editor.Controls.Add(field, column, row);
        return field;
    }

    internal static FlowLayoutPanel CreateActions(params Button[] buttons)
    {
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, AutoScroll = true };
        foreach (var button in buttons) { button.Anchor = AnchorStyles.None; button.Margin = new Padding(4); actions.Controls.Add(button); }
        return actions;
    }
}
