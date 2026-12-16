namespace Phan_mem_quan_li_nha_hang_dokki;

/// <summary>Dialog thêm món ăn mới vào hệ thống.</summary>
public partial class FormThemMonAn : Form
{
    public FormThemMonAn()
    {
        InitializeComponent();
    }

    private void FormThemMonAn_Load(object? sender, EventArgs e)
    {
        cbCat.Items.Clear();
        foreach (var c in DokkiStore.Categories)
            cbCat.Items.Add(c.Name);
        if (cbCat.Items.Count > 0)
            cbCat.SelectedIndex = 0;
    }

    private void btnCancel_Click(object? sender, EventArgs e) => Close();

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var code = txtCode.Text.Trim().ToUpper();
        var name = txtName.Text.Trim();
        var cat = cbCat.SelectedItem?.ToString() ?? "";
        var unit = txtUnit.Text.Trim();

        if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(cat) || string.IsNullOrEmpty(unit))
        {
            MessageBox.Show("Vui lòng điền đầy đủ các trường bắt buộc (*)!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!decimal.TryParse(txtPrice.Text.Trim(), out var price) || price <= 0)
        {
            MessageBox.Show("Giá bán phải là số dương!", "Giá không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (DokkiStore.Foods.Any(f => f.Code == code))
        {
            MessageBox.Show($"Mã món '{code}' đã tồn tại. Vui lòng chọn mã khác!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var food = new FoodItem(code, name, cat, price, unit, "Đang bán");
        DokkiStore.AddFood(food);
        MessageBox.Show($"✅ Đã thêm món '{name}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    }
}
