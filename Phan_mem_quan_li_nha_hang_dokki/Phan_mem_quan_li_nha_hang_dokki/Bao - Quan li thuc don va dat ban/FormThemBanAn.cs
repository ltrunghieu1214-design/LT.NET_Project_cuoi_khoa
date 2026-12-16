namespace Phan_mem_quan_li_nha_hang_dokki;

/// <summary>Dialog thêm bàn ăn mới vào sơ đồ nhà hàng.</summary>
public partial class FormThemBanAn : Form
{
    public FormThemBanAn()
    {
        InitializeComponent();
    }

    private void FormThemBanAn_Load(object? sender, EventArgs e)
    {
        var nextNumber = (DokkiStore.Tables.Count > 0 ? DokkiStore.Tables.Max(t => t.Number) : 0) + 1;
        txtNumber.Text = nextNumber.ToString();

        cbCap.Items.Clear();
        foreach (var n in new[] { 2, 4, 6, 8, 10, 12 })
            cbCap.Items.Add(n);
        cbCap.SelectedIndex = 1; // mặc định 4 người

        if (cbArea.Items.Count > 0)
            cbArea.SelectedIndex = 0;
    }

    private void btnCancel_Click(object? sender, EventArgs e) => Close();

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtNumber.Text, out var number) || number <= 0)
        {
            MessageBox.Show("Số bàn không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (DokkiStore.Tables.Any(t => t.Number == number))
        {
            MessageBox.Show($"Bàn số {number} đã tồn tại!", "Trùng số bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var cap = (int)(cbCap.SelectedItem ?? 4);
        var area = cbArea.SelectedItem?.ToString() ?? "Khu vực Tầng 1";

        var table = new TableItem(number, $"BÀN {number:00}", "Trống", cap, area);
        DokkiStore.AddTable(table);
        MessageBox.Show($"✅ Đã thêm BÀN {number:00} ({area}) thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    }
}
