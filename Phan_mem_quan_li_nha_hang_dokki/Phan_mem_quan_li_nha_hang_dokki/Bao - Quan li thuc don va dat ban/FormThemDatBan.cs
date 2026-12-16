namespace Phan_mem_quan_li_nha_hang_dokki;

/// <summary>Dialog đặt bàn mới cho khách.</summary>
public partial class FormThemDatBan : Form
{
    public FormThemDatBan()
    {
        InitializeComponent();
    }

    private void FormThemDatBan_Load(object? sender, EventArgs e)
    {
        var nextNum = DokkiStore.Bookings
            .Select(b => int.TryParse(b.Code.Replace("DB", "", StringComparison.OrdinalIgnoreCase), out var n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max() + 1;
        txtCode.Text = $"DB{nextNum:000}";

        cbPax.Items.Clear();
        for (int i = 1; i <= 20; i++)
            cbPax.Items.Add($"{i} người");
        cbPax.SelectedIndex = 1; // Mặc định 2 người

        cbTable.Items.Clear();
        foreach (var t in DokkiStore.Tables.Where(t => t.Status == "Trống"))
            cbTable.Items.Add($"Bàn {t.Number:00} ({t.Area})");
        if (cbTable.Items.Count > 0)
            cbTable.SelectedIndex = 0;
    }

    private void btnCancel_Click(object? sender, EventArgs e) => Close();

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var code = txtCode.Text.Trim();
        var guest = txtGuest.Text.Trim();
        var phone = txtPhone.Text.Trim();
        var time = txtTime.Text.Trim();
        var pax = cbPax.SelectedItem?.ToString() ?? "";
        var tableRaw = cbTable.SelectedItem?.ToString() ?? "";

        if (string.IsNullOrEmpty(guest) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(time) || string.IsNullOrEmpty(tableRaw))
        {
            MessageBox.Show("Vui lòng điền đầy đủ các trường bắt buộc (*)!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Lấy tên bàn ("Bàn 03 (Khu vực Tầng 1)" → "Bàn 03")
        var tableName = tableRaw.Contains('(') ? tableRaw[..tableRaw.IndexOf('(')].Trim() : tableRaw;

        var booking = new BookingItem(code, time, guest, phone, pax, tableName, "Đã xác nhận");
        DokkiStore.AddBooking(booking);
        MessageBox.Show($"✅ Đặt bàn cho khách '{guest}' lúc {time} thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    }
}
