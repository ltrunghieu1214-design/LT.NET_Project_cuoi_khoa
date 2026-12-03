namespace Phan_mem_quan_li_nha_hang_dokki;

public partial class FormQuanLyBanAnVaDatBan : Form
{
    public FormQuanLyBanAnVaDatBan()
    {
        InitializeComponent();
        WindowState = FormWindowState.Maximized;
        Load += FormQuanLyBanAnVaDatBan_Load;
        FormClosed += (_, _) => DokkiStore.DataChanged -= ReloadAllData;
    }

    private void FormQuanLyBanAnVaDatBan_Load(object? sender, EventArgs e)
    {
        DokkiStore.DataChanged += ReloadAllData;
        ReloadAllData();
    }

    private void btnAddBooking_Click(object? sender, EventArgs e)
    {
        using var form = new FormThemDatBan();
        form.ShowDialog(this);
    }

    private void btnAddTable_Click(object? sender, EventArgs e)
    {
        using var form = new FormThemBanAn();
        form.ShowDialog(this);
    }

    private void split_SizeChanged(object? sender, EventArgs e)
    {
        if (split.Width > 600)
            split.SplitterDistance = (int)(split.Width * 0.48);
    }

    private void ReloadAllData()
    {
        // 1. Thống kê số lượng
        var empty = DokkiStore.Tables.Count(t => t.Status == "Trống");
        var serving = DokkiStore.Tables.Count(t => t.Status == "Đang phục vụ");
        var booked = DokkiStore.Tables.Count(t => t.Status == "Đã đặt");

        lblEmptyCount.Text = $"  ● Trống ({empty})";
        lblServingCount.Text = $"  ● Đang phục vụ ({serving})";
        lblBookedCount.Text = $"  ● Đã đặt ({booked})";

        // 2. Render lại Sơ đồ bàn
        pnlTables.SuspendLayout();
        pnlTables.Controls.Clear();

        var scale = DeviceDpi / 96f;
        var cardWidth = (int)Math.Round(152 * scale);
        var cardHeight = (int)Math.Round(90 * scale);
        foreach (var tbl in DokkiStore.Tables)
        {
            var statusColor = tbl.Status == "Đang phục vụ" ? FormUi.Red : (tbl.Status == "Đã đặt" ? FormUi.Gold : FormUi.Green);
            var btn = new Button
            {
                Text = $"{tbl.Name}\n{tbl.Status}\n({tbl.Capacity} chỗ)",
                Width = cardWidth,
                Height = cardHeight,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(252, 252, 254),
                ForeColor = statusColor,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(6),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = statusColor;
            btn.FlatAppearance.BorderSize = 2;

            var tableNumber = tbl.Number;
            btn.Click += (_, _) => OnTableClicked(tableNumber);
            pnlTables.Controls.Add(btn);
        }

        pnlTables.ResumeLayout();

        // 3. Render lại danh sách đặt bàn
        gridBookings.Rows.Clear();
        foreach (var b in DokkiStore.Bookings)
        {
            gridBookings.Rows.Add(b.Code, b.Time, b.Guest, b.Phone, b.Pax, b.Table, b.Status);
        }
    }

    private void OnTableClicked(int tableNumber)
    {
        var tbl = DokkiStore.Tables.FirstOrDefault(t => t.Number == tableNumber);
        if (tbl is null) return;

        var result = MessageBox.Show(
            $"BÀN {tableNumber:00} ({tbl.Area})\n" +
            $"Trạng thái hiện tại: {tbl.Status}\n\n" +
            "Chọn [Yes] để đổi trạng thái bàn (Trống / Đang phục vụ / Đã đặt).\n" +
            "Chọn [No] để đóng.",
            $"Thao tác với {tbl.Name}",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (result == DialogResult.Yes)
        {
            // Xoay vòng trạng thái
            var nextStatus = tbl.Status switch
            {
                "Trống" => "Đang phục vụ",
                "Đang phục vụ" => "Đã đặt",
                _ => "Trống"
            };
            DokkiStore.SetTableStatus(tableNumber, nextStatus);
        }
    }
}
