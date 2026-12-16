namespace Phan_mem_quan_li_nha_hang_dokki;

/// <summary>Dialog thêm danh mục món ăn mới.</summary>
public partial class FormThemDanhMuc : Form
{
    public FormThemDanhMuc()
    {
        InitializeComponent();
    }

    private void btnCancel_Click(object? sender, EventArgs e) => Close();

    private void btnSave_Click(object? sender, EventArgs e)
    {
        var code = txtCode.Text.Trim().ToUpper();
        var name = txtName.Text.Trim();
        var note = txtNote.Text.Trim();

        if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Vui lòng điền đầy đủ Mã và Tên danh mục!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (DokkiStore.Categories.Any(c => c.Code == code))
        {
            MessageBox.Show($"Mã danh mục '{code}' đã tồn tại!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var cat = new CategoryItem(code, name, 0, note, "Đang phục vụ");
        DokkiStore.AddCategory(cat);
        MessageBox.Show($"✅ Đã thêm danh mục '{name}' thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    }
}
