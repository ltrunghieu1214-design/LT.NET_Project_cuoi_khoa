namespace Phan_mem_quan_li_nha_hang_dokki;

public partial class FormQuanLyMonAn : Form
{
    public FormQuanLyMonAn()
    {
        InitializeComponent();
        WindowState = FormWindowState.Maximized;
        Load += FormQuanLyMonAn_Load;
        FormClosed += (_, _) => DokkiStore.DataChanged -= ReloadAllData;
    }

    private void FormQuanLyMonAn_Load(object? sender, EventArgs e)
    {
        DokkiStore.DataChanged += ReloadAllData;
        ReloadAllData();
    }

    private void search_TextChanged(object? sender, EventArgs e) => ReloadGrid();

    private void cbCategory_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cbCategory.SelectedIndex >= 0)
            ReloadGrid();
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        using var form = new FormThemMonAn();
        form.ShowDialog(this);
    }

    private void btnToggle_Click(object? sender, EventArgs e) => ToggleSelectedFoodStatus();

    private void ReloadAllData()
    {
        var selectedCategory = cbCategory.SelectedItem?.ToString();
        cbCategory.Items.Clear();
        cbCategory.Items.Add("Tất cả danh mục");
        foreach (var category in DokkiStore.Categories)
            cbCategory.Items.Add(category.Name);
        cbCategory.SelectedItem = cbCategory.Items.Contains(selectedCategory) ? selectedCategory : "Tất cả danh mục";
        ReloadGrid();
    }

    private void ReloadGrid()
    {
        grid.Rows.Clear();
        var query = search.Text.Trim().ToLower();
        var selectedCat = cbCategory.SelectedItem?.ToString() ?? "Tất cả danh mục";

        var filtered = DokkiStore.Foods.Where(f =>
            (selectedCat == "Tất cả danh mục" || f.Category == selectedCat) &&
            (string.IsNullOrEmpty(query) || f.Name.ToLower().Contains(query) || f.Code.ToLower().Contains(query))
        );

        foreach (var f in filtered)
        {
            grid.Rows.Add(f.Code, f.Name, f.Category, $"{f.Price:N0} đ", f.Unit, f.Status);
        }
    }

    private void ToggleSelectedFoodStatus()
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Vui lòng chọn một món ăn trên bảng để đổi trạng thái!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var code = grid.SelectedRows[0].Cells["Code"].Value?.ToString();
        var idx = DokkiStore.Foods.FindIndex(f => f.Code == code);
        if (idx >= 0)
        {
            var old = DokkiStore.Foods[idx];
            var newStatus = old.Status == "Đang bán" ? "Tạm hết" : "Đang bán";
            try
            {
                DatabaseHelper.UpdateFoodStatus(old.Code, newStatus);
                DokkiStore.Foods[idx] = old with { Status = newStatus };
                DokkiStore.NotifyChanged();
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                MessageBox.Show("Không thể cập nhật trạng thái món ăn: " + ex.Message, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
