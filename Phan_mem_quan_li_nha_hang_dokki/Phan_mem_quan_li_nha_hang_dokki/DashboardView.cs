using System.Globalization;
using System.Text;

namespace Phan_mem_quan_li_nha_hang_dokki;

internal sealed class DashboardView : UserControl
{
    private readonly bool canSeeRevenue;
    private readonly bool isAdmin;
    private readonly Action<string> navigate;
    private readonly Action openBooking;
    private readonly TableLayoutPanel pageLayout;
    private readonly List<KpiCard> kpiCards = new();
    private readonly BufferedPanel categoryChart = new();
    private readonly BufferedPanel tableChart = new();
    private DataGridView gridServingOrders = null!;
    private DataGridView gridBookings = null!;
    private DataGridView gridRecentBills = null!;
    private DataGridView gridStaff = null!;
    private Label servingTitleLabel = null!;
    private Label bookingsTitleLabel = null!;
    private Label billsTitleLabel = null!;
    private Label staffTitleLabel = null!;
    private Label servingEmptyLabel = null!;
    private Label bookingsEmptyLabel = null!;
    private Label billsEmptyLabel = null!;
    private Label staffEmptyLabel = null!;
    private Label greetingLabel = null!;
    private Label clockLabel = null!;
    private Label dataStatusLabel = null!;
    private readonly System.Windows.Forms.Timer clockTimer = new() { Interval = 1000 };
    private readonly System.Windows.Forms.Timer refreshTimer = new() { Interval = 10000 };
    private DashboardSummary? summary;
    private List<DashboardStaffItem> staff = new();
    private bool isRefreshing;

    public DashboardView(bool canSeeRevenue, bool isAdmin, Action<string> navigate, Action openBooking)
    {
        this.canSeeRevenue = canSeeRevenue;
        this.isAdmin = isAdmin;
        this.navigate = navigate;
        this.openBooking = openBooking;
        Dock = DockStyle.Fill;
        AutoScroll = true;
        BackColor = FormUi.Background;
        Padding = new Padding(12, 8, 12, 12);

        pageLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 6,
            BackColor = FormUi.Background,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 240F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 248F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 248F));
        Controls.Add(pageLayout);
        Resize += (_, _) => pageLayout.Width = Math.Max(400, ClientSize.Width - Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);

        var header = BuildHeader(out greetingLabel, out clockLabel, out dataStatusLabel);
        var actions = BuildQuickActions();
        var kpis = BuildKpis();
        var charts = BuildCharts();
        var liveLists = BuildPrimaryLists();
        var historyLists = BuildSecondaryLists();

        pageLayout.Controls.Add(header, 0, 0);
        pageLayout.Controls.Add(actions, 0, 1);
        pageLayout.Controls.Add(kpis, 0, 2);
        pageLayout.Controls.Add(charts, 0, 3);
        pageLayout.Controls.Add(liveLists, 0, 4);
        pageLayout.Controls.Add(historyLists, 0, 5);

        categoryChart.Paint += (_, e) => DrawCategoryChart(e.Graphics, categoryChart.ClientRectangle);
        tableChart.Paint += (_, e) => DrawTableChart(e.Graphics, tableChart.ClientRectangle);
        DokkiStore.DataChanged += RefreshDashboard;
        Disposed += (_, _) =>
        {
            DokkiStore.DataChanged -= RefreshDashboard;
            clockTimer.Stop();
            refreshTimer.Stop();
            clockTimer.Dispose();
            refreshTimer.Dispose();
        };

        UpdateClock();
        clockTimer.Tick += (_, _) => UpdateClock();
        refreshTimer.Tick += (_, _) => RefreshDashboard();
        clockTimer.Start();
        refreshTimer.Start();
        RefreshDashboard();
    }

    private static Panel BuildHeader(out Label greeting, out Label clock, out Label status)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = FormUi.Background };
        greeting = new Label
        {
            Text = $"Xin chào, {Session.TenDangNhap}  -  Quyền: {Session.Quyen}",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 16.5F, FontStyle.Bold),
            ForeColor = FormUi.Ink,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var rightPanel = new Panel
        {
            Dock = DockStyle.Right,
            Width = 360,
            BackColor = FormUi.Background
        };
        clock = new Label
        {
            Dock = DockStyle.Top,
            Height = 32,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = FormUi.Ink,
            TextAlign = ContentAlignment.BottomRight
        };
        status = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = FormUi.Muted,
            TextAlign = ContentAlignment.TopRight
        };
        rightPanel.Controls.Add(status);
        rightPanel.Controls.Add(clock);

        panel.Controls.Add(greeting);
        panel.Controls.Add(rightPanel);
        return panel;
    }

    private Panel BuildQuickActions()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 3, 0, 0),
            BackColor = FormUi.Background
        };
        var btnOrder = FormUi.Button("+ Gọi món / Tạo đơn", FormUi.Red, 195);
        var btnTable = FormUi.Button("Bàn & Đặt bàn", FormUi.Green, 145);
        var btnBooking = FormUi.Button("+ Đặt bàn mới", FormUi.Gold, 145);
        btnBooking.ForeColor = Color.Black;
        var btnInvoices = FormUi.Button("Xem hóa đơn", FormUi.Blue, 140);
        var btnRefresh = FormUi.Button("Làm mới", FormUi.DarkRed, 115);
        var btnExport = FormUi.Button("Xuất báo cáo ngày", Color.FromArgb(75, 85, 99), 170);

        btnOrder.Click += (_, _) => navigate("ORDER");
        btnTable.Click += (_, _) => navigate("TABLE");
        btnBooking.Click += (_, _) => openBooking();
        btnInvoices.Click += (_, _) => navigate("INVOICES");
        btnRefresh.Click += (_, _) => ManualRefresh();
        btnExport.Click += (_, _) => ExportDailyReport();

        panel.Controls.Add(btnOrder);
        panel.Controls.Add(btnTable);
        panel.Controls.Add(btnBooking);
        panel.Controls.Add(btnInvoices);
        panel.Controls.Add(btnRefresh);
        panel.Controls.Add(btnExport);
        return panel;
    }

    private Control BuildKpis()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = FormUi.Background,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        for (var i = 0; i < 4; i++)
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        kpiCards.Add(CreateKpiCard("TỔNG DOANH THU", FormUi.Red));
        kpiCards.Add(CreateKpiCard("BÀN ĐANG PHỤC VỤ", FormUi.Green));
        kpiCards.Add(CreateKpiCard("HÓA ĐƠN ĐÃ THANH TOÁN", FormUi.Blue));
        kpiCards.Add(CreateKpiCard("MÓN ĐANG BÁN", FormUi.Gold));
        for (var i = 0; i < kpiCards.Count; i++)
            panel.Controls.Add(kpiCards[i].Panel, i, 0);

        BindCardClick(kpiCards[0].Panel, () => navigate(canSeeRevenue ? "REVENUE" : "TABLE"));
        BindCardClick(kpiCards[1].Panel, () => navigate("TABLE"));
        BindCardClick(kpiCards[2].Panel, () => navigate(canSeeRevenue ? "INVOICES" : "TABLE"));
        BindCardClick(kpiCards[3].Panel, () => navigate("FOOD"));
        return panel;
    }

    private static void BindCardClick(Control container, Action action)
    {
        container.Cursor = Cursors.Hand;
        container.Click += (_, _) => action();
        foreach (Control child in container.Controls)
        {
            child.Cursor = Cursors.Hand;
            child.Click += (_, _) => action();
        }
    }

    private static KpiCard CreateKpiCard(string title, Color accent)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = FormUi.Surface,
            Margin = new Padding(0, 0, 10, 0),
            Padding = Padding.Empty
        };
        var stripe = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
        var titleLabel = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = FormUi.Muted,
            Location = new Point(16, 10),
            Size = new Size(260, 20),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true
        };
        var valueLabel = new Label
        {
            Text = "—",
            Font = new Font("Segoe UI", 17.5F, FontStyle.Bold),
            ForeColor = FormUi.Ink,
            Location = new Point(16, 32),
            Size = new Size(260, 36),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
        var detailLabel = new Label
        {
            Text = "",
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            ForeColor = FormUi.Muted,
            Location = new Point(16, 72),
            Size = new Size(260, 22),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true
        };
        card.Controls.Add(titleLabel);
        card.Controls.Add(valueLabel);
        card.Controls.Add(detailLabel);
        card.Controls.Add(stripe);
        return new KpiCard(card, titleLabel, valueLabel, detailLabel);
    }

    private Control BuildCharts()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = FormUi.Background,
            Margin = Padding.Empty,
            Padding = new Padding(0, 8, 0, 0)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        panel.Controls.Add(CreateChartSurface("SỐ MÓN THEO DANH MỤC (TOP 8)", categoryChart), 0, 0);
        panel.Controls.Add(CreateChartSurface("TRẠNG THÁI BÀN ĂN", tableChart), 1, 0);
        return panel;
    }

    private static Panel CreateChartSurface(string title, Control chart)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = FormUi.Surface,
            Margin = new Padding(0, 0, 10, 0),
            Padding = new Padding(12, 8, 12, 8)
        };
        var titleLabel = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = FormUi.Muted,
            Dock = DockStyle.Top,
            Height = 26,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
        chart.Dock = DockStyle.Fill;
        panel.Controls.Add(chart);
        panel.Controls.Add(titleLabel);
        titleLabel.SendToBack();
        return panel;
    }

    private Control BuildPrimaryLists()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = FormUi.Background,
            Margin = Padding.Empty,
            Padding = new Padding(0, 8, 0, 0)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        gridServingOrders = CreateGrid();
        gridServingOrders.Columns.Add("BillCode", "Mã HĐ");
        gridServingOrders.Columns.Add("Table", "Bàn");
        gridServingOrders.Columns.Add("TimeIn", "Giờ vào");
        gridServingOrders.Columns.Add("Customer", "Khách");
        gridServingOrders.Columns.Add("Items", "SL món");
        gridServingOrders.Columns.Add("Total", "Tổng tiền");
        gridServingOrders.Columns[0].FillWeight = 62;
        gridServingOrders.Columns[1].FillWeight = 62;
        gridServingOrders.Columns[2].FillWeight = 62;
        gridServingOrders.Columns[3].FillWeight = 100;
        gridServingOrders.Columns[4].FillWeight = 58;
        gridServingOrders.Columns[5].FillWeight = 85;
        gridServingOrders.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        gridServingOrders.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        gridServingOrders.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) navigate("ORDER"); };

        gridBookings = CreateGrid();
        gridBookings.Columns.Add("Guest", "Khách");
        gridBookings.Columns.Add("Phone", "SĐT");
        gridBookings.Columns.Add("Time", "Giờ");
        gridBookings.Columns.Add("Pax", "SL");
        gridBookings.Columns.Add("Table", "Bàn");
        gridBookings.Columns.Add("Status", "Trạng thái");
        gridBookings.Columns[0].FillWeight = 115;
        gridBookings.Columns[1].FillWeight = 90;
        gridBookings.Columns[2].FillWeight = 48;
        gridBookings.Columns[3].FillWeight = 58;
        gridBookings.Columns[4].FillWeight = 56;
        gridBookings.Columns[5].FillWeight = 92;
        gridBookings.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) navigate("TABLE"); };

        panel.Controls.Add(CreateGridSurface("ĐƠN ĐANG PHỤC VỤ TẠI BÀN", gridServingOrders, "Chưa có bàn nào đang gọi món", out servingTitleLabel, out servingEmptyLabel), 0, 0);
        panel.Controls.Add(CreateGridSurface("LỊCH ĐẶT BÀN SẮP TỚI", gridBookings, "Không có lịch đặt sắp tới", out bookingsTitleLabel, out bookingsEmptyLabel), 1, 0);
        return panel;
    }

    private Control BuildSecondaryLists()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = FormUi.Background,
            Margin = Padding.Empty,
            Padding = new Padding(0, 8, 0, 0)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        gridRecentBills = CreateGrid();
        gridRecentBills.Columns.Add("BillCode", "Mã HĐ");
        gridRecentBills.Columns.Add("PaidTime", "Thời gian");
        gridRecentBills.Columns.Add("Table", "Bàn");
        gridRecentBills.Columns.Add("Customer", "Khách");
        gridRecentBills.Columns.Add("Method", "PTTT");
        gridRecentBills.Columns.Add("Amount", "Tổng tiền");
        gridRecentBills.Columns[0].FillWeight = 62;
        gridRecentBills.Columns[1].FillWeight = 88;
        gridRecentBills.Columns[2].FillWeight = 58;
        gridRecentBills.Columns[3].FillWeight = 100;
        gridRecentBills.Columns[4].FillWeight = 80;
        gridRecentBills.Columns[5].FillWeight = 82;
        gridRecentBills.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        gridRecentBills.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) navigate("INVOICES"); };

        gridStaff = CreateGrid();
        gridStaff.Columns.Add("Name", "Họ tên");
        gridStaff.Columns.Add("Position", "Chức vụ");
        gridStaff.Columns.Add("Phone", "Số điện thoại");
        gridStaff.Columns[0].FillWeight = 115;
        gridStaff.Columns[1].FillWeight = 90;
        gridStaff.Columns[2].FillWeight = 95;
        gridStaff.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0 && isAdmin) navigate("STAFF"); };

        panel.Controls.Add(CreateGridSurface("HÓA ĐƠN THANH TOÁN GẦN ĐÂY", gridRecentBills, "Chưa có hóa đơn đã thanh toán", out billsTitleLabel, out billsEmptyLabel), 0, 0);
        panel.Controls.Add(CreateGridSurface("NHÂN SỰ HỆ THỐNG", gridStaff, "Chưa có dữ liệu nhân sự", out staffTitleLabel, out staffEmptyLabel), 1, 0);
        return panel;
    }

    private static DataGridView CreateGrid()
    {
        var grid = FormUi.Grid();
        grid.Dock = DockStyle.Fill;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.Font = new Font("Segoe UI", 9.5F);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
        grid.ColumnHeadersHeight = 38;
        grid.RowTemplate.Height = 36;
        grid.DefaultCellStyle.Padding = new Padding(6, 3, 6, 3);
        grid.ScrollBars = ScrollBars.Vertical;
        return grid;
    }

    private static Panel CreateGridSurface(string title, DataGridView grid, string emptyText, out Label titleLabel, out Label emptyLabel)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = FormUi.Surface,
            Margin = new Padding(0, 0, 10, 0),
            Padding = new Padding(10, 6, 10, 8)
        };
        titleLabel = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = FormUi.Muted,
            Dock = DockStyle.Top,
            Height = 26,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };
        var body = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = FormUi.Surface
        };
        grid.Dock = DockStyle.Fill;
        var empty = new Label
        {
            Text = emptyText,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
            ForeColor = FormUi.Muted,
            BackColor = FormUi.Surface,
            TextAlign = ContentAlignment.MiddleCenter,
            Visible = false,
            Location = new Point(0, 40),
            Size = new Size(body.ClientSize.Width, Math.Max(0, body.ClientSize.Height - 40))
        };
        body.Resize += (_, _) =>
        {
            empty.Bounds = new Rectangle(0, 40, body.ClientSize.Width, Math.Max(0, body.ClientSize.Height - 40));
        };
        body.Controls.Add(grid);
        body.Controls.Add(empty);
        empty.BringToFront();
        emptyLabel = empty;

        panel.Controls.Add(body);
        panel.Controls.Add(titleLabel);
        return panel;
    }

    private void ManualRefresh()
    {
        DokkiStore.TryRefreshFromDatabase(forceNotify: true);
        RefreshDashboard();
    }

    public void RefreshDashboard()
    {
        if (IsDisposed) return;
        if (InvokeRequired)
        {
            BeginInvoke(RefreshDashboard);
            return;
        }
        if (isRefreshing) return;

        isRefreshing = true;
        try
        {
            refreshTimer.Stop();

            string? summaryError = null;
            string? staffError = null;

            try
            {
                summary = DatabaseHelper.LoadDashboardSummary();
            }
            catch (Exception ex)
            {
                summaryError = ex.Message;
            }

            try
            {
                staff = Database_QL_He_Thong.LoadDashboardStaff();
            }
            catch (Exception ex)
            {
                staffError = ex.Message;
            }

            if (summaryError is null && staffError is null)
            {
                dataStatusLabel.ForeColor = FormUi.Green;
                dataStatusLabel.Text = "Đồng bộ trực tuyến lúc " + DateTime.Now.ToString("HH:mm:ss");
            }
            else if (summaryError is null)
            {
                dataStatusLabel.ForeColor = FormUi.Gold;
                dataStatusLabel.Text = "Lỗi đồng bộ nhân sự: " + staffError;
            }
            else
            {
                dataStatusLabel.ForeColor = FormUi.Red;
                dataStatusLabel.Text = "Lỗi đồng bộ dữ liệu: " + summaryError;
            }

            UpdateKpis();
            UpdateGrids();
            categoryChart.Invalidate();
            tableChart.Invalidate();
            UpdateClock();
        }
        finally
        {
            isRefreshing = false;
            if (!IsDisposed)
                refreshTimer.Start();
        }
    }

    private void UpdateKpis()
    {
        if (summary is null) return;

        var bookedTables = summary.TableStatusCounts
            .Where(x => x.Status.Contains("đặt", StringComparison.OrdinalIgnoreCase))
            .Sum(x => x.Count);
        var availableTables = Math.Max(0, summary.TotalTables - summary.ServingTables - bookedTables);
        var outOfStockItems = Math.Max(0, summary.TotalMenuItems - summary.ActiveMenuItems);

        if (canSeeRevenue)
        {
            var revenueDetail = summary.ServingOrderCount > 0
                ? $"Hôm nay: {summary.RevenueToday:N0} đ • Đang mở: {summary.ServingOrderAmount:N0} đ"
                : $"Hôm nay: {summary.RevenueToday:N0} đ ({summary.PaidBillsToday} đơn)";
            SetKpi(0, "TỔNG DOANH THU", $"{summary.TotalRevenue:N0} đ", revenueDetail);
            var billDetail = summary.ServingOrderCount > 0
                ? $"Hôm nay: {summary.PaidBillsToday} • Đang mở: {summary.ServingOrderCount} đơn"
                : $"Hôm nay: {summary.PaidBillsToday} hóa đơn đã TT";
            SetKpi(2, "HÓA ĐƠN ĐÃ THANH TOÁN", summary.TotalPaidBills.ToString("N0"), billDetail);
        }
        else
        {
            var emptyDetail = summary.ServingOrderCount > 0
                ? $"Đang gọi món {summary.ServingOrderCount} bàn"
                : "Bàn sẵn sàng phục vụ";
            SetKpi(0, "BÀN TRỐNG", availableTables.ToString("N0"), emptyDetail);
            SetKpi(2, "LỊCH ĐẶT BÀN", summary.Bookings.Count.ToString("N0"), "Lịch chờ / đã xác nhận sắp tới");
        }

        var occupancy = summary.TotalTables == 0 ? 0 : (int)Math.Round(summary.ServingTables * 100d / summary.TotalTables);
        SetKpi(1, "BÀN ĐANG PHỤC VỤ", $"{summary.ServingTables} / {summary.TotalTables}", $"Lấp đầy {occupancy}% • Đã đặt {bookedTables} bàn");
        SetKpi(3, "MÓN ĐANG BÁN", summary.ActiveMenuItems.ToString("N0"), $"{summary.ActiveCategories} danh mục • {outOfStockItems} tạm hết");
    }

    private void SetKpi(int index, string title, string value, string detail)
    {
        kpiCards[index].Title.Text = title;
        kpiCards[index].Value.Text = value;
        kpiCards[index].Detail.Text = detail;
    }

    private List<BookingItem> GetUpcomingBookings()
    {
        if (summary is null) return new List<BookingItem>();
        var now = DateTime.Now.TimeOfDay;
        return summary.Bookings
            .OrderBy(item => TimeSpan.TryParse(item.Time, out var time) && time >= now ? 0 : 1)
            .ThenBy(item => TimeSpan.TryParse(item.Time, out var time) ? time : TimeSpan.MaxValue)
            .ToList();
    }

    private void UpdateGrids()
    {
        gridServingOrders.Rows.Clear();
        var servingOrders = summary?.ServingOrders ?? Array.Empty<DashboardServingOrderItem>();
        servingTitleLabel.Text = $"ĐƠN ĐANG PHỤC VỤ TẠI BÀN ({servingOrders.Count})  —  {summary?.ServingOrderAmount ?? 0:N0} đ";
        foreach (var order in servingOrders)
        {
            gridServingOrders.Rows.Add(
                order.BillCode,
                order.TableName,
                order.TimeIn,
                order.CustomerName,
                order.ItemCount.ToString("N0"),
                $"{order.TotalAmount:N0} đ");
        }
        servingEmptyLabel.Visible = servingOrders.Count == 0;

        gridBookings.Rows.Clear();
        var upcomingBookings = GetUpcomingBookings();
        bookingsTitleLabel.Text = $"LỊCH ĐẶT BÀN SẮP TỚI ({upcomingBookings.Count})";
        foreach (var booking in upcomingBookings)
            gridBookings.Rows.Add(booking.Guest, booking.Phone, booking.Time, booking.Pax, booking.Table, booking.Status);
        bookingsEmptyLabel.Visible = upcomingBookings.Count == 0;

        gridRecentBills.Rows.Clear();
        var recentBills = summary?.RecentBills ?? Array.Empty<DashboardRecentBillItem>();
        billsTitleLabel.Text = $"HÓA ĐƠN THANH TOÁN GẦN ĐÂY ({recentBills.Count})";
        foreach (var bill in recentBills)
        {
            gridRecentBills.Rows.Add(
                bill.BillCode,
                bill.PaidTime,
                bill.TableName,
                bill.CustomerName,
                bill.PaymentMethod,
                $"{bill.TotalAmount:N0} đ");
        }
        billsEmptyLabel.Visible = recentBills.Count == 0;

        gridStaff.Rows.Clear();
        staffTitleLabel.Text = $"NHÂN SỰ HỆ THỐNG ({staff.Count})";
        foreach (var employee in staff)
            gridStaff.Rows.Add(employee.Name, employee.Position, employee.Phone);
        staffEmptyLabel.Visible = staff.Count == 0;

        SetRowsHeight(gridServingOrders);
        SetRowsHeight(gridBookings);
        SetRowsHeight(gridRecentBills);
        SetRowsHeight(gridStaff);
    }

    private static void SetRowsHeight(DataGridView grid)
    {
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (!row.IsNewRow)
                row.Height = 36;
        }
    }

    private void DrawCategoryChart(Graphics graphics, Rectangle bounds)
    {
        graphics.Clear(FormUi.Surface);
        if (summary is null || summary.CategoryCounts.Count == 0)
        {
            DrawCenteredMessage(graphics, bounds, "Chưa có dữ liệu danh mục");
            return;
        }

        var items = summary.CategoryCounts.OrderByDescending(item => item.Count).Take(8).ToList();
        var labelWidth = Math.Min(210, Math.Max(130, bounds.Width / 3));
        var chartWidth = Math.Max(40, bounds.Width - labelWidth - 42);
        var rowHeight = Math.Max(20, (bounds.Height - 10) / items.Count);
        var maxCount = Math.Max(1, items.Max(item => item.Count));
        using var font = new Font("Segoe UI", 8.5F);
        using var boldFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        using var textBrush = new SolidBrush(FormUi.Ink);
        using var backgroundBrush = new SolidBrush(Color.FromArgb(239, 241, 245));
        using var stringFormat = new StringFormat(StringFormatFlags.NoWrap) { Trimming = StringTrimming.EllipsisCharacter, LineAlignment = StringAlignment.Center };
        var colors = new[] { FormUi.Red, FormUi.Gold, FormUi.Blue, FormUi.Green, Color.MediumPurple, Color.DarkOrange, Color.Teal, Color.SlateBlue };

        for (var i = 0; i < items.Count; i++)
        {
            var y = 4 + i * rowHeight;
            var labelRect = new Rectangle(2, y, labelWidth - 8, rowHeight);
            graphics.DrawString(items[i].Name, font, textBrush, labelRect, stringFormat);
            var barHeight = Math.Max(8, rowHeight - 10);
            var barRect = new Rectangle(labelWidth, y + (rowHeight - barHeight) / 2, chartWidth, barHeight);
            graphics.FillRectangle(backgroundBrush, barRect);
            var fillWidth = (int)(barRect.Width * items[i].Count / (double)maxCount);
            using var barBrush = new SolidBrush(colors[i % colors.Length]);
            graphics.FillRectangle(barBrush, new Rectangle(barRect.X, barRect.Y, fillWidth, barRect.Height));
            graphics.DrawString(items[i].Count.ToString(), boldFont, textBrush, labelWidth + chartWidth + 6, y + (rowHeight - boldFont.Height) / 2);
        }
    }

    private void DrawTableChart(Graphics graphics, Rectangle bounds)
    {
        graphics.Clear(FormUi.Surface);
        var slices = summary?.TableStatusCounts.Where(item => item.Count > 0).ToList() ?? new List<DashboardTableStatusCount>();
        if (slices.Count == 0)
        {
            DrawCenteredMessage(graphics, bounds, "Chưa có dữ liệu bàn");
            return;
        }

        var colors = new List<Color>();
        foreach (var slice in slices)
        {
            colors.Add(slice.Status.Contains("trống", StringComparison.OrdinalIgnoreCase) ? FormUi.Green :
                slice.Status.Contains("phục vụ", StringComparison.OrdinalIgnoreCase) ? FormUi.Red :
                slice.Status.Contains("đặt", StringComparison.OrdinalIgnoreCase) ? FormUi.Gold : FormUi.Blue);
        }

        var diameter = Math.Min(bounds.Height - 12, bounds.Width / 2);
        var pie = new Rectangle(bounds.Left + 8, bounds.Top + (bounds.Height - diameter) / 2, diameter, diameter);
        var total = slices.Sum(item => item.Count);
        var startAngle = -90f;
        for (var i = 0; i < slices.Count; i++)
        {
            var sweep = 360f * slices[i].Count / total;
            using var brush = new SolidBrush(colors[i]);
            graphics.FillPie(brush, pie, startAngle, sweep);
            startAngle += sweep;
        }
        var hole = new Rectangle(pie.X + diameter / 4, pie.Y + diameter / 4, diameter / 2, diameter / 2);
        using (var holeBrush = new SolidBrush(FormUi.Surface))
            graphics.FillEllipse(holeBrush, hole);
        using (var totalFont = new Font("Segoe UI", 13F, FontStyle.Bold))
        using (var centerBrush = new SolidBrush(FormUi.Ink))
        {
            var text = total.ToString();
            var size = graphics.MeasureString(text, totalFont);
            graphics.DrawString(text, totalFont, centerBrush, hole.X + (hole.Width - size.Width) / 2, hole.Y + (hole.Height - size.Height) / 2);
        }

        var legendX = pie.Right + 12;
        var legendY = Math.Max(8, (bounds.Height - slices.Count * 32) / 2);
        using var font = new Font("Segoe UI", 8.5F);
        using var textBrush = new SolidBrush(FormUi.Ink);
        for (var i = 0; i < slices.Count; i++)
        {
            using var brush = new SolidBrush(colors[i]);
            graphics.FillEllipse(brush, legendX, legendY + i * 32 + 4, 10, 10);
            graphics.DrawString($"{slices[i].Status}: {slices[i].Count}", font, textBrush, legendX + 16, legendY + i * 32);
        }
    }

    private static void DrawCenteredMessage(Graphics graphics, Rectangle bounds, string text)
    {
        using var font = new Font("Segoe UI", 9F);
        using var brush = new SolidBrush(FormUi.Muted);
        var size = graphics.MeasureString(text, font);
        graphics.DrawString(text, font, brush, bounds.Left + (bounds.Width - size.Width) / 2, bounds.Top + (bounds.Height - size.Height) / 2);
    }

    private void UpdateClock()
    {
        greetingLabel.Text = $"Xin chào, {Session.TenDangNhap}  -  Quyền: {Session.Quyen}";
        clockLabel.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy  HH:mm:ss");
    }

    private void ExportDailyReport()
    {
        if (summary is null)
        {
            MessageBox.Show("Chưa có dữ liệu để xuất báo cáo.", "Báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "CSV UTF-8 (*.csv)|*.csv",
            FileName = $"BaoCao_DOKKI_{DateTime.Now:yyyyMMdd}.csv",
            Title = "Xuất báo cáo ngày"
        };
        if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

        var lines = new List<string>
        {
            "Bao cao DOKKI," + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
            "Chi so,Gia tri"
        };
        if (canSeeRevenue)
        {
            lines.Add($"Tong doanh thu,{summary.TotalRevenue.ToString(CultureInfo.InvariantCulture)}");
            lines.Add($"Doanh thu hom nay,{summary.RevenueToday.ToString(CultureInfo.InvariantCulture)}");
        }
        lines.Add($"Tong hoa don da thanh toan,{summary.TotalPaidBills}");
        lines.Add($"Hoa don hom nay,{summary.PaidBillsToday}");
        lines.Add($"Don dang phuc vu,{summary.ServingOrderCount}");
        lines.Add($"Tong tien dang phuc vu,{summary.ServingOrderAmount.ToString(CultureInfo.InvariantCulture)}");
        lines.Add($"Ban dang phuc vu,{summary.ServingTables}/{summary.TotalTables}");
        lines.Add($"Mon dang ban,{summary.ActiveMenuItems}/{summary.TotalMenuItems}");
        lines.Add(string.Empty);
        lines.Add("Don dang phuc vu,Ban,Gio vao,Khach,So mon,Tong tien");
        lines.AddRange(summary.ServingOrders.Select(item => string.Join(",",
            Csv(item.BillCode), Csv(item.TableName), Csv(item.TimeIn), Csv(item.CustomerName),
            item.ItemCount, item.TotalAmount.ToString(CultureInfo.InvariantCulture))));
        lines.Add(string.Empty);
        lines.Add("Khach dat ban,So dien thoai,Gio den,So nguoi,Ban,Trang thai");
        lines.AddRange(GetUpcomingBookings().Select(item => string.Join(",",
            Csv(item.Guest), Csv(item.Phone), Csv(item.Time), Csv(item.Pax), Csv(item.Table), Csv(item.Status))));
        lines.Add(string.Empty);
        lines.Add("Hoa don gan day,Thoi gian,Ban,Khach,PTTT,Tong tien");
        lines.AddRange(summary.RecentBills.Select(item => string.Join(",",
            Csv(item.BillCode), Csv(item.PaidTime), Csv(item.TableName), Csv(item.CustomerName),
            Csv(item.PaymentMethod), item.TotalAmount.ToString(CultureInfo.InvariantCulture))));
        File.WriteAllLines(dialog.FileName, lines, new UTF8Encoding(true));
        MessageBox.Show("Đã xuất báo cáo thành công.", "Báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";

    private sealed record KpiCard(Panel Panel, Label Title, Label Value, Label Detail);

    private sealed class BufferedPanel : Panel
    {
        public BufferedPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = FormUi.Surface;
        }
    }
}
