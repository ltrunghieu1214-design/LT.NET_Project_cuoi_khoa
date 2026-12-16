namespace Phan_mem_quan_li_nha_hang_dokki;

public partial class FormQuanLyDanhMucMonAn : Form
{
    private string currentSelectedCategoryName = "";

    public FormQuanLyDanhMucMonAn()
    {
        InitializeComponent();
        WindowState = FormWindowState.Maximized;
        Load += FormQuanLyDanhMucMonAn_Load;
        FormClosed += (_, _) => DokkiStore.DataChanged -= ReloadAllData;
    }

    private void FormQuanLyDanhMucMonAn_Load(object? sender, EventArgs e)
    {
        DokkiStore.DataChanged += ReloadAllData;
        ReloadAllData();
    }

    private void search_TextChanged(object? sender, EventArgs e) => ReloadCategories();

    private void gridCategories_SelectionChanged(object? sender, EventArgs e) => OnCategorySelectionChanged();

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        using var form = new FormThemDanhMuc();
        form.ShowDialog(this);
    }

    private void btnToggle_Click(object? sender, EventArgs e) => ToggleSelectedCategoryStatus();

    private void btnAddFoodToCategory_Click(object? sender, EventArgs e)
    {
        using var form = new FormThemMonAn();
        form.ShowDialog(this);
    }

    private void split_SizeChanged(object? sender, EventArgs e)
    {
        if (split.Width > 600)
            split.SplitterDistance = (int)(split.Width * 0.55);
    }

    private void ReloadAllData()
    {
        ReloadCategories();
        ReloadFoodsOfSelectedCategory();
    }

    private void ReloadCategories()
    {
        gridCategories.Rows.Clear();
        var query = search.Text.Trim().ToLower();

        var filtered = DokkiStore.Categories.Where(c =>
            string.IsNullOrEmpty(query) || c.Name.ToLower().Contains(query) || c.Code.ToLower().Contains(query)
        );

        foreach (var c in filtered)
        {
            var count = DokkiStore.Foods.Count(f =>
                f.Category == c.Name ||
                c.Name.Contains(f.Category, StringComparison.OrdinalIgnoreCase) ||
                f.Category.Contains(c.Name, StringComparison.OrdinalIgnoreCase)
            );
            var displayCount = $"{count} món";
            gridCategories.Rows.Add(c.Code, c.Name, displayCount, c.Note, c.Status);
        }

        if (gridCategories.Rows.Count > 0 && string.IsNullOrEmpty(currentSelectedCategoryName))
        {
            gridCategories.Rows[0].Selected = true;
            currentSelectedCategoryName = gridCategories.Rows[0].Cells["Name"].Value?.ToString() ?? "";
            ReloadFoodsOfSelectedCategory();
        }
    }

    private void OnCategorySelectionChanged()
    {
        if (gridCategories.SelectedRows.Count == 0) return;
        currentSelectedCategoryName = gridCategories.SelectedRows[0].Cells["Name"].Value?.ToString() ?? "";
        ReloadFoodsOfSelectedCategory();
    }

    private void ReloadFoodsOfSelectedCategory()
    {
        gridFoodsInCategory.Rows.Clear();
        if (string.IsNullOrEmpty(currentSelectedCategoryName))
        {
            lblSelectedCategoryTitle.Text = "HÃY CHỌN MỘT DANH MỤC ĐỂ XEM MÓN";
            return;
        }

        var matchingFoods = DokkiStore.Foods.Where(f =>
            f.Category == currentSelectedCategoryName ||
            currentSelectedCategoryName.Contains(f.Category, StringComparison.OrdinalIgnoreCase) ||
            f.Category.Contains(currentSelectedCategoryName, StringComparison.OrdinalIgnoreCase)
        ).ToList();

        lblSelectedCategoryTitle.Text = $"DANH MỤC: {currentSelectedCategoryName.ToUpper()} ({matchingFoods.Count} MÓN)";

        foreach (var food in matchingFoods)
        {
            gridFoodsInCategory.Rows.Add(food.Code, food.Name, $"{food.Price:N0} đ", food.Unit, food.Status);
        }
    }

    private void ToggleSelectedCategoryStatus()
    {
        if (gridCategories.SelectedRows.Count == 0)
        {
            MessageBox.Show("Vui lòng chọn một danh mục trên bảng để đổi trạng thái!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var code = gridCategories.SelectedRows[0].Cells["Code"].Value?.ToString();
        var idx = DokkiStore.Categories.FindIndex(c => c.Code == code);
        if (idx >= 0)
        {
            var old = DokkiStore.Categories[idx];
            var newStatus = old.Status == "Đang phục vụ" ? "Tạm ẩn" : "Đang phục vụ";
            try
            {
                DatabaseHelper.UpdateCategoryStatus(old.Code, newStatus);
                DokkiStore.Categories[idx] = old with { Status = newStatus };
                DokkiStore.NotifyChanged();
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                MessageBox.Show("Không thể cập nhật trạng thái danh mục: " + ex.Message, "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
