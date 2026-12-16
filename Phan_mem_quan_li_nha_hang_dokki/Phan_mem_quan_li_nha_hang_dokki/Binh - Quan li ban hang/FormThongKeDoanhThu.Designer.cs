namespace order;

partial class FormThongKeDoanhThu
{
    private TableLayoutPanel pageLayout = null!;
    private Panel headerPanel = null!;
    private Label lblTitle = null!;
    private Label lblSummary = null!;
    private FlowLayoutPanel filterPanel = null!;
    private ComboBox cboPreset = null!;
    private DateTimePicker dateFrom = null!;
    private DateTimePicker dateTo = null!;
    private ComboBox cboPTTT = null!;
    private ComboBox cboThuNgan = null!;
    private Button btnRefresh = null!;
    private Button btnExport = null!;
    private TableLayoutPanel kpiPanel = null!;
    private Label lblKpiPaidVal = null!;
    private Label lblKpiPaidSub = null!;
    private Label lblKpiCountVal = null!;
    private Label lblKpiCountSub = null!;
    private Label lblKpiServingVal = null!;
    private Label lblKpiServingSub = null!;
    private Label lblKpiTablesVal = null!;
    private Label lblKpiTablesSub = null!;
    private TabControl tabs = null!;
    private DataGridView grid = null!;
    private DataGridView gridFoods = null!;
    private DataGridView gridCategories = null!;
    private DataGridView gridBreakdowns = null!;
    private DataGridView gridLiveOrders = null!;

    private void InitializeComponent()
    {
        pageLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        lblTitle = new Label();
        lblSummary = new Label();
        filterPanel = new FlowLayoutPanel();
        cboPreset = new ComboBox();
        dateFrom = new DateTimePicker();
        dateTo = new DateTimePicker();
        cboPTTT = new ComboBox();
        cboThuNgan = new ComboBox();
        btnRefresh = new Button();
        btnExport = new Button();
        kpiPanel = new TableLayoutPanel();
        tabs = new TabControl();
        grid = CreateStyledGrid();
        gridFoods = CreateStyledGrid();
        gridCategories = CreateStyledGrid();
        gridBreakdowns = CreateStyledGrid();
        gridLiveOrders = CreateStyledGrid();

        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridFoods).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridCategories).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridBreakdowns).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridLiveOrders).BeginInit();
        pageLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        filterPanel.SuspendLayout();
        kpiPanel.SuspendLayout();
        SuspendLayout();

        // pageLayout
        pageLayout.ColumnCount = 1;
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pageLayout.RowCount = 4;
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pageLayout.Controls.Add(headerPanel, 0, 0);
        pageLayout.Controls.Add(filterPanel, 0, 1);
        pageLayout.Controls.Add(kpiPanel, 0, 2);
        pageLayout.Controls.Add(tabs, 0, 3);
        pageLayout.Dock = DockStyle.Fill;
        pageLayout.BackColor = Color.FromArgb(245, 246, 250);
        pageLayout.Padding = new Padding(22, 10, 22, 16);

        // headerPanel
        headerPanel.Controls.Add(lblSummary);
        headerPanel.Controls.Add(lblTitle);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Padding = new Padding(2, 0, 2, 0);

        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(38, 38, 42);
        lblTitle.Height = 38;
        lblTitle.Text = "Thống kê doanh thu & Hoạt động trực tuyến";

        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblSummary.ForeColor = Color.FromArgb(105, 105, 112);
        lblSummary.Text = "Đang tải dữ liệu trực tuyến từ các form...";

        // filterPanel
        filterPanel.Dock = DockStyle.Fill;
        filterPanel.WrapContents = false;
        filterPanel.Padding = new Padding(0, 6, 0, 0);

        cboPreset.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPreset.Font = new Font("Segoe UI", 9.5F);
        cboPreset.Width = 125;
        cboPreset.Margin = new Padding(4, 4, 8, 4);
        cboPreset.Items.AddRange(new object[] { "Tất cả", "Hôm nay", "7 ngày qua", "Tháng này", "Tùy chọn" });

        dateFrom.Format = DateTimePickerFormat.Custom;
        dateFrom.CustomFormat = "dd/MM/yyyy";
        dateFrom.Font = new Font("Segoe UI", 9.5F);
        dateFrom.Width = 115;
        dateFrom.Margin = new Padding(4, 4, 4, 4);

        dateTo.Format = DateTimePickerFormat.Custom;
        dateTo.CustomFormat = "dd/MM/yyyy";
        dateTo.Font = new Font("Segoe UI", 9.5F);
        dateTo.Width = 115;
        dateTo.Margin = new Padding(4, 4, 8, 4);

        cboPTTT.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPTTT.Font = new Font("Segoe UI", 9.5F);
        cboPTTT.Width = 155;
        cboPTTT.Margin = new Padding(4, 4, 8, 4);
        cboPTTT.Items.AddRange(new object[] { "Tất cả PTTT", "Tiền mặt", "Chuyển khoản QR", "Thẻ ngân hàng" });

        cboThuNgan.DropDownStyle = ComboBoxStyle.DropDownList;
        cboThuNgan.Font = new Font("Segoe UI", 9.5F);
        cboThuNgan.Width = 140;
        cboThuNgan.Margin = new Padding(4, 4, 10, 4);
        cboThuNgan.Items.Add("Tất cả thu ngân");

        btnRefresh.Text = "Làm mới";
        btnRefresh.Width = 105;
        btnRefresh.Height = 32;
        btnRefresh.Margin = new Padding(4, 2, 6, 2);
        btnRefresh.BackColor = Color.FromArgb(202, 32, 38);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.UseVisualStyleBackColor = false;

        btnExport.Text = "Xuất CSV";
        btnExport.Width = 105;
        btnExport.Height = 32;
        btnExport.Margin = new Padding(0, 2, 4, 2);
        btnExport.BackColor = Color.FromArgb(51, 122, 183);
        btnExport.ForeColor = Color.White;
        btnExport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnExport.FlatStyle = FlatStyle.Flat;
        btnExport.FlatAppearance.BorderSize = 0;
        btnExport.Cursor = Cursors.Hand;
        btnExport.UseVisualStyleBackColor = false;

        filterPanel.Controls.Add(new Label { Text = "Kỳ:", AutoSize = true, Margin = new Padding(2, 8, 4, 4), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });
        filterPanel.Controls.Add(cboPreset);
        filterPanel.Controls.Add(new Label { Text = "Từ:", AutoSize = true, Margin = new Padding(4, 8, 2, 4) });
        filterPanel.Controls.Add(dateFrom);
        filterPanel.Controls.Add(new Label { Text = "Đến:", AutoSize = true, Margin = new Padding(6, 8, 2, 4) });
        filterPanel.Controls.Add(dateTo);
        filterPanel.Controls.Add(cboPTTT);
        filterPanel.Controls.Add(cboThuNgan);
        filterPanel.Controls.Add(btnRefresh);
        filterPanel.Controls.Add(btnExport);

        // kpiPanel
        kpiPanel.Dock = DockStyle.Fill;
        kpiPanel.ColumnCount = 4;
        kpiPanel.RowCount = 1;
        kpiPanel.Padding = new Padding(0, 4, 0, 8);
        for (int i = 0; i < 4; i++)
            kpiPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        kpiPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        kpiPanel.Controls.Add(CreateKpiCard("DOANH THU ĐÃ THANH TOÁN", Color.FromArgb(202, 32, 38), out lblKpiPaidVal, out lblKpiPaidSub), 0, 0);
        kpiPanel.Controls.Add(CreateKpiCard("HÓA ĐƠN ĐÃ THANH TOÁN", Color.FromArgb(51, 122, 183), out lblKpiCountVal, out lblKpiCountSub), 1, 0);
        kpiPanel.Controls.Add(CreateKpiCard("ĐANG PHỤC VỤ (GỌI MÓN)", Color.FromArgb(230, 81, 0), out lblKpiServingVal, out lblKpiServingSub), 2, 0);
        kpiPanel.Controls.Add(CreateKpiCard("BÀN ĂN & ĐẶT BÀN", Color.FromArgb(46, 155, 92), out lblKpiTablesVal, out lblKpiTablesSub), 3, 0);

        // tabs
        tabs.Dock = DockStyle.Fill;
        tabs.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        // Tab 1: Hoa don da thanh toan
        grid.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "Code", HeaderText = "Mã HĐ", FillWeight = 55 },
            new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "Ngày thanh toán", FillWeight = 90 },
            new DataGridViewTextBoxColumn { Name = "Table", HeaderText = "Bàn", FillWeight = 55 },
            new DataGridViewTextBoxColumn { Name = "Customer", HeaderText = "Khách hàng", FillWeight = 110 },
            new DataGridViewTextBoxColumn { Name = "Cashier", HeaderText = "Thu ngân", FillWeight = 75 },
            new DataGridViewTextBoxColumn { Name = "Method", HeaderText = "Hình thức TT", FillWeight = 85 },
            new DataGridViewTextBoxColumn { Name = "Subtotal", HeaderText = "Tạm tính", FillWeight = 75 },
            new DataGridViewTextBoxColumn { Name = "Discount", HeaderText = "Giảm giá", FillWeight = 65 },
            new DataGridViewTextBoxColumn { Name = "Vat", HeaderText = "VAT", FillWeight = 60 },
            new DataGridViewTextBoxColumn { Name = "Amount", HeaderText = "Tổng tiền", FillWeight = 85 });

        var tabBills = new TabPage("Hóa đơn đã thanh toán") { BackColor = Color.White, Padding = new Padding(8) };
        tabBills.Controls.Add(grid);

        // Tab 2: Doanh thu theo mon an
        gridFoods.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "FoodCode", HeaderText = "Mã món", FillWeight = 60 },
            new DataGridViewTextBoxColumn { Name = "FoodName", HeaderText = "Tên món ăn", FillWeight = 160 },
            new DataGridViewTextBoxColumn { Name = "FoodCat", HeaderText = "Danh mục", FillWeight = 115 },
            new DataGridViewTextBoxColumn { Name = "FoodQty", HeaderText = "SL bán", FillWeight = 55 },
            new DataGridViewTextBoxColumn { Name = "FoodPrice", HeaderText = "Đơn giá TB", FillWeight = 80 },
            new DataGridViewTextBoxColumn { Name = "FoodRevenue", HeaderText = "Doanh thu", FillWeight = 90 },
            new DataGridViewTextBoxColumn { Name = "FoodShare", HeaderText = "Tỷ trọng", FillWeight = 55 });

        var tabFoods = new TabPage("Doanh thu theo món ăn") { BackColor = Color.White, Padding = new Padding(8) };
        tabFoods.Controls.Add(gridFoods);

        // Tab 3: Theo danh muc & PTTT / Thu ngan
        gridCategories.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "CatName", HeaderText = "Danh mục", FillWeight = 140 },
            new DataGridViewTextBoxColumn { Name = "CatMenuCount", HeaderText = "Số món", FillWeight = 55 },
            new DataGridViewTextBoxColumn { Name = "CatSoldQty", HeaderText = "SL bán", FillWeight = 55 },
            new DataGridViewTextBoxColumn { Name = "CatRevenue", HeaderText = "Doanh thu", FillWeight = 90 });

        gridBreakdowns.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "GroupType", HeaderText = "Nhóm", FillWeight = 80 },
            new DataGridViewTextBoxColumn { Name = "GroupName", HeaderText = "Tên", FillWeight = 120 },
            new DataGridViewTextBoxColumn { Name = "GroupCount", HeaderText = "Số HĐ", FillWeight = 55 },
            new DataGridViewTextBoxColumn { Name = "GroupRevenue", HeaderText = "Doanh thu", FillWeight = 95 },
            new DataGridViewTextBoxColumn { Name = "GroupShare", HeaderText = "Tỷ trọng", FillWeight = 55 });

        var splitBreakdowns = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterWidth = 10,
            BackColor = Color.FromArgb(240, 242, 246)
        };
        splitBreakdowns.Panel1.Controls.Add(gridCategories);
        splitBreakdowns.Panel2.Controls.Add(gridBreakdowns);
        splitBreakdowns.SizeChanged += (_, _) =>
        {
            if (splitBreakdowns.Width > 500)
                splitBreakdowns.SplitterDistance = (int)(splitBreakdowns.Width * 0.5);
        };

        var tabBreakdown = new TabPage("Theo danh mục, PTTT & Thu ngân") { BackColor = Color.White, Padding = new Padding(8) };
        tabBreakdown.Controls.Add(splitBreakdowns);

        // Tab 4: Don dang phuc vu tai ban (Live tu FormGoiMon)
        gridLiveOrders.Columns.AddRange(
            new DataGridViewTextBoxColumn { Name = "LiveCode", HeaderText = "Mã HĐ", FillWeight = 60 },
            new DataGridViewTextBoxColumn { Name = "LiveTable", HeaderText = "Bàn", FillWeight = 65 },
            new DataGridViewTextBoxColumn { Name = "LiveTime", HeaderText = "Giờ vào", FillWeight = 65 },
            new DataGridViewTextBoxColumn { Name = "LiveCashier", HeaderText = "Thu ngân", FillWeight = 85 },
            new DataGridViewTextBoxColumn { Name = "LiveCustomer", HeaderText = "Khách hàng", FillWeight = 105 },
            new DataGridViewTextBoxColumn { Name = "LiveItems", HeaderText = "SL món", FillWeight = 55 },
            new DataGridViewTextBoxColumn { Name = "LiveSub", HeaderText = "Tạm tính", FillWeight = 85 },
            new DataGridViewTextBoxColumn { Name = "LiveVat", HeaderText = "VAT", FillWeight = 70 },
            new DataGridViewTextBoxColumn { Name = "LiveTotal", HeaderText = "Tổng tạm tính", FillWeight = 90 });

        var tabLive = new TabPage("Bàn đang phục vụ (Live)") { BackColor = Color.White, Padding = new Padding(8) };
        tabLive.Controls.Add(gridLiveOrders);

        tabs.TabPages.AddRange(new[] { tabBills, tabFoods, tabBreakdown, tabLive });

        // FormThongKeDoanhThu
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1220, 780);
        Controls.Add(pageLayout);
        MinimumSize = new Size(980, 620);
        Name = "FormThongKeDoanhThu";
        StartPosition = FormStartPosition.CenterParent;
        WindowState = FormWindowState.Maximized;
        Text = "DOKKI | Thống kê doanh thu trực tuyến";

        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridFoods).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridCategories).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridBreakdowns).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridLiveOrders).EndInit();
        kpiPanel.ResumeLayout(false);
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
        headerPanel.ResumeLayout(false);
        pageLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static Panel CreateKpiCard(string title, Color accent, out Label valueLabel, out Label subLabel)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 10, 0),
            Padding = new Padding(14, 8, 10, 6)
        };
        var stripe = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
        var lblTitle = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 20,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(105, 105, 112)
        };
        valueLabel = new Label
        {
            Text = "0",
            Dock = DockStyle.Top,
            Height = 34,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(38, 38, 42)
        };
        subLabel = new Label
        {
            Text = "",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = Color.FromArgb(105, 105, 112)
        };
        card.Controls.Add(subLabel);
        card.Controls.Add(valueLabel);
        card.Controls.Add(lblTitle);
        card.Controls.Add(stripe);
        return card;
    }

    private static DataGridView CreateStyledGrid()
    {
        var g = new DataGridView
        {
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            ColumnHeadersHeight = 36,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            Dock = DockStyle.Fill,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            Font = new Font("Segoe UI", 9.5F),
            EnableHeadersVisualStyles = false,
            GridColor = Color.FromArgb(235, 235, 238)
        };
        g.RowTemplate.Height = 32;
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(126, 20, 25);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 235, 214);
        g.DefaultCellStyle.SelectionForeColor = Color.FromArgb(38, 38, 42);
        return g;
    }
}
