using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Data.SqlClient;
using Phan_mem_quan_li_nha_hang_dokki;

namespace order;

public partial class FormThongKeDoanhThu : Form
{
    private readonly System.Windows.Forms.Timer autoRefreshTimer = new() { Interval = 5000 };
    private bool _suppressFilterEvents;

    public FormThongKeDoanhThu()
    {
        InitializeComponent();

        Load += (_, _) =>
        {
            _suppressFilterEvents = true;
            try
            {
                cboPreset.SelectedIndex = 0; // Mặc định: Tất cả (hiển thị cả lịch sử lẫn đơn mới thanh toán)
                cboPTTT.SelectedIndex = 0;
                ApplyPresetRange("Tất cả");
                LoadCashierFilterOptions();
            }
            finally
            {
                _suppressFilterEvents = false;
            }

            DokkiStore.DataChanged += OnStoreChanged;
            autoRefreshTimer.Tick += (_, _) => LoadReport();
            autoRefreshTimer.Start();
            LoadReport();
        };

        Activated += (_, _) => LoadReport();
        FormClosed += (_, _) =>
        {
            DokkiStore.DataChanged -= OnStoreChanged;
            autoRefreshTimer.Stop();
            autoRefreshTimer.Dispose();
        };

        cboPreset.SelectedIndexChanged += (_, _) =>
        {
            if (_suppressFilterEvents) return;
            var preset = cboPreset.SelectedItem?.ToString() ?? "Tất cả";
            if (preset == "Tùy chọn") return;
            _suppressFilterEvents = true;
            try
            {
                ApplyPresetRange(preset);
            }
            finally
            {
                _suppressFilterEvents = false;
            }
            LoadReport();
        };

        dateFrom.ValueChanged += (_, _) => OnCustomDateChanged();
        dateTo.ValueChanged += (_, _) => OnCustomDateChanged();
        cboPTTT.SelectedIndexChanged += (_, _) => { if (!_suppressFilterEvents) LoadReport(); };
        cboThuNgan.SelectedIndexChanged += (_, _) => { if (!_suppressFilterEvents) LoadReport(); };
        btnRefresh.Click += (_, _) =>
        {
            LoadCashierFilterOptions();
            LoadReport();
        };
        btnExport.Click += (_, _) => ExportCsv();
    }

    private void OnStoreChanged()
    {
        if (IsDisposed) return;
        if (InvokeRequired)
        {
            BeginInvoke(OnStoreChanged);
            return;
        }
        LoadCashierFilterOptions();
        LoadReport();
    }

    private void OnCustomDateChanged()
    {
        if (_suppressFilterEvents) return;
        _suppressFilterEvents = true;
        try
        {
            cboPreset.SelectedItem = "Tùy chọn";
        }
        finally
        {
            _suppressFilterEvents = false;
        }
        LoadReport();
    }

    private void ApplyPresetRange(string preset)
    {
        var today = DateTime.Today;
        switch (preset)
        {
            case "Hôm nay":
                dateFrom.Value = today;
                dateTo.Value = today;
                break;
            case "7 ngày qua":
                dateFrom.Value = today.AddDays(-6);
                dateTo.Value = today;
                break;
            case "Tháng này":
                dateFrom.Value = new DateTime(today.Year, today.Month, 1);
                dateTo.Value = today;
                break;
            default: // Tất cả
                dateFrom.Value = new DateTime(2020, 1, 1);
                dateTo.Value = today;
                break;
        }
    }

    private void LoadCashierFilterOptions()
    {
        try
        {
            var prev = cboThuNgan.SelectedItem?.ToString();
            var schema = DataProvider.ExecuteQuery("SELECT TOP 0 * FROM dbo.HoaDon");
            var cashiers = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);

            if (schema.Columns.Contains("ThuNgan"))
            {
                var dt = DataProvider.ExecuteQuery(
                    "SELECT DISTINCT LTRIM(RTRIM(ThuNgan)) AS ThuNgan FROM dbo.HoaDon WHERE ThuNgan IS NOT NULL AND LTRIM(RTRIM(ThuNgan)) <> N''");
                foreach (DataRow row in dt.Rows)
                    cashiers.Add(row["ThuNgan"].ToString()!);
            }

            if (!string.IsNullOrWhiteSpace(Session.TenDangNhap))
                cashiers.Add(Session.TenDangNhap);

            _suppressFilterEvents = true;
            try
            {
                cboThuNgan.Items.Clear();
                cboThuNgan.Items.Add("Tất cả thu ngân");
                foreach (var name in cashiers)
                    cboThuNgan.Items.Add(name);

                cboThuNgan.SelectedItem = prev != null && cboThuNgan.Items.Contains(prev)
                    ? prev
                    : "Tất cả thu ngân";
            }
            finally
            {
                _suppressFilterEvents = false;
            }
        }
        catch
        {
            // Giữ danh sách hiện có nếu mất kết nối tạm thời
        }
    }

    private void LoadReport()
    {
        if (dateFrom.Value.Date > dateTo.Value.Date)
        {
            lblSummary.Text = "Khoảng ngày không hợp lệ: Ngày bắt đầu đang lớn hơn ngày kết thúc.";
            return;
        }

        try
        {
            var from = dateFrom.Value.Date;
            var to = dateTo.Value.Date.AddDays(1);
            var selectedMethod = cboPTTT.SelectedItem?.ToString() ?? "Tất cả PTTT";
            var selectedCashier = cboThuNgan.SelectedItem?.ToString() ?? "Tất cả thu ngân";

            var schema = DataProvider.ExecuteQuery("SELECT TOP 0 * FROM dbo.HoaDon");
            bool hasSoBan = schema.Columns.Contains("SoBan");
            bool hasTamTinh = schema.Columns.Contains("TamTinh");
            bool hasGiamGia = schema.Columns.Contains("GiamGia");
            bool hasTienVat = schema.Columns.Contains("TienVAT");
            bool hasPttt = schema.Columns.Contains("PhuongThucTT");
            bool hasThuNgan = schema.Columns.Contains("ThuNgan");
            bool hasGioVao = schema.Columns.Contains("GioVao");

            // 1. Hóa đơn đã thanh toán theo bộ lọc
            var whereParts = new List<string>
            {
                "hd.TrangThai = N'Đã thanh toán'",
                "hd.NgayThanhToan >= @TuNgay",
                "hd.NgayThanhToan < @DenNgay"
            };
            var parameters = new List<SqlParameter>
            {
                new("@TuNgay", from),
                new("@DenNgay", to)
            };

            if (hasPttt && selectedMethod != "Tất cả PTTT")
            {
                whereParts.Add("ISNULL(NULLIF(LTRIM(RTRIM(hd.PhuongThucTT)), N''), N'Tiền mặt') = @PTTT");
                parameters.Add(new SqlParameter("@PTTT", selectedMethod));
            }
            if (hasThuNgan && selectedCashier != "Tất cả thu ngân")
            {
                whereParts.Add("ISNULL(hd.ThuNgan, N'') = @ThuNgan");
                parameters.Add(new SqlParameter("@ThuNgan", selectedCashier));
            }

            string whereSql = string.Join(" AND ", whereParts);
            string selectBan = hasSoBan
                ? "ISNULL(b.TenBan, hd.TenBan) AS TenBanHienThi"
                : "hd.TenBan AS TenBanHienThi";
            string joinBan = hasSoBan ? "LEFT JOIN dbo.BanAn b ON hd.SoBan = b.SoBan" : "";

            string sqlPaid = $@"
                SELECT hd.MaHoaDon,
                       hd.NgayThanhToan,
                       {selectBan},
                       hd.TenKhach,
                       {(hasThuNgan ? "ISNULL(NULLIF(LTRIM(RTRIM(hd.ThuNgan)), N''), N'—')" : "N'—'")} AS ThuNgan,
                       {(hasPttt ? "ISNULL(NULLIF(LTRIM(RTRIM(hd.PhuongThucTT)), N''), N'Tiền mặt')" : "N'Tiền mặt'")} AS PhuongThucTT,
                       {(hasTamTinh ? "CASE WHEN hd.TamTinh > 0 THEN hd.TamTinh ELSE hd.TongTien END" : "hd.TongTien")} AS TamTinh,
                       {(hasGiamGia ? "hd.GiamGia" : "CAST(0 AS DECIMAL(18,0))")} AS GiamGia,
                       {(hasTienVat ? "hd.TienVAT" : "CAST(0 AS DECIMAL(18,0))")} AS TienVAT,
                       hd.TongTien
                FROM dbo.HoaDon hd
                {joinBan}
                WHERE {whereSql}
                ORDER BY hd.NgayThanhToan DESC, hd.MaHoaDon DESC";

            var dtPaid = DataProvider.ExecuteQuery(sqlPaid, parameters.ToArray());

            grid.Rows.Clear();
            decimal totalPaid = 0, totalDiscount = 0, totalVat = 0;
            foreach (DataRow row in dtPaid.Rows)
            {
                var subtotal = Convert.ToDecimal(row["TamTinh"]);
                var discount = Convert.ToDecimal(row["GiamGia"]);
                var vat = Convert.ToDecimal(row["TienVAT"]);
                var amount = Convert.ToDecimal(row["TongTien"]);

                totalPaid += amount;
                totalDiscount += discount;
                totalVat += vat;

                grid.Rows.Add(
                    row["MaHoaDon"],
                    Convert.ToDateTime(row["NgayThanhToan"]).ToString("dd/MM/yyyy HH:mm"),
                    row["TenBanHienThi"],
                    row["TenKhach"],
                    row["ThuNgan"],
                    row["PhuongThucTT"],
                    $"{subtotal:N0} đ",
                    $"{discount:N0} đ",
                    $"{vat:N0} đ",
                    $"{amount:N0} đ");
            }

            // 2. Doanh thu theo món ăn (từ FormGoiMon -> HoaDonChiTiet)
            var ctSchema = DataProvider.ExecuteQuery("SELECT TOP 0 * FROM dbo.HoaDonChiTiet");
            bool ctHasTenMon = ctSchema.Columns.Contains("TenMon");

            string foodFilterParamsSql = whereSql;
            var foodParams = parameters.Select(p => new SqlParameter(p.ParameterName, p.Value)).ToArray();

            string sqlFoods = ctHasTenMon
                ? $@"
                    SELECT ct.MaMon,
                           ISNULL(m.TenMon, ct.TenMon) AS TenMon,
                           ISNULL(m.DanhMuc, N'Khác') AS DanhMuc,
                           SUM(ct.SoLuong) AS TongSL,
                           AVG(ct.DonGia) AS DonGiaTB,
                           SUM(ct.ThanhTien) AS DoanhThu
                    FROM dbo.HoaDonChiTiet ct
                    INNER JOIN dbo.HoaDon hd ON hd.MaHoaDon = ct.MaHoaDon
                    LEFT JOIN dbo.MonAn m ON m.MaMon = ct.MaMon
                    WHERE {foodFilterParamsSql}
                    GROUP BY ct.MaMon, ISNULL(m.TenMon, ct.TenMon), ISNULL(m.DanhMuc, N'Khác')
                    ORDER BY DoanhThu DESC, TongSL DESC"
                : $@"
                    SELECT ct.MaMon,
                           m.TenMon,
                           m.DanhMuc,
                           SUM(ct.SoLuong) AS TongSL,
                           AVG(m.Gia) AS DonGiaTB,
                           SUM(ct.ThanhTien) AS DoanhThu
                    FROM dbo.HoaDonChiTiet ct
                    INNER JOIN dbo.HoaDon hd ON hd.MaHoaDon = ct.MaHoaDon
                    INNER JOIN dbo.MonAn m ON m.MaMon = ct.MaMon
                    WHERE {foodFilterParamsSql}
                    GROUP BY ct.MaMon, m.TenMon, m.DanhMuc
                    ORDER BY DoanhThu DESC, TongSL DESC";

            var dtFoods = DataProvider.ExecuteQuery(sqlFoods, foodParams);
            decimal totalFoodRevenue = dtFoods.AsEnumerable().Sum(r => Convert.ToDecimal(r["DoanhThu"]));

            gridFoods.Rows.Clear();
            foreach (DataRow row in dtFoods.Rows)
            {
                var rev = Convert.ToDecimal(row["DoanhThu"]);
                var share = totalFoodRevenue > 0 ? rev * 100m / totalFoodRevenue : 0m;
                gridFoods.Rows.Add(
                    row["MaMon"],
                    row["TenMon"],
                    row["DanhMuc"],
                    Convert.ToInt32(row["TongSL"]).ToString("N0"),
                    $"{Convert.ToDecimal(row["DonGiaTB"]):N0} đ",
                    $"{rev:N0} đ",
                    $"{share:0.0}%");
            }

            // 3. Theo Danh mục (kết hợp DanhMuc + MonAn + HoaDonChiTiet)
            var catParams = parameters.Select(p => new SqlParameter(p.ParameterName, p.Value)).ToArray();
            string sqlCategories = $@"
                SELECT d.TenDanhMuc,
                       COUNT(DISTINCT m.MaMon) AS SoMon,
                       ISNULL(SUM(sales.TongSL), 0) AS TongSL,
                       ISNULL(SUM(sales.DoanhThu), 0) AS DoanhThu
                FROM dbo.DanhMuc d
                LEFT JOIN dbo.MonAn m ON m.DanhMuc = d.TenDanhMuc
                LEFT JOIN (
                    SELECT ct.MaMon, SUM(ct.SoLuong) AS TongSL, SUM(ct.ThanhTien) AS DoanhThu
                    FROM dbo.HoaDonChiTiet ct
                    INNER JOIN dbo.HoaDon hd ON hd.MaHoaDon = ct.MaHoaDon
                    WHERE {foodFilterParamsSql}
                    GROUP BY ct.MaMon
                ) sales ON sales.MaMon = m.MaMon
                GROUP BY d.TenDanhMuc
                ORDER BY DoanhThu DESC, SoMon DESC, d.TenDanhMuc";

            var dtCats = DataProvider.ExecuteQuery(sqlCategories, catParams);
            gridCategories.Rows.Clear();
            foreach (DataRow row in dtCats.Rows)
            {
                gridCategories.Rows.Add(
                    row["TenDanhMuc"],
                    Convert.ToInt32(row["SoMon"]).ToString("N0"),
                    Convert.ToInt32(row["TongSL"]).ToString("N0"),
                    $"{Convert.ToDecimal(row["DoanhThu"]):N0} đ");
            }

            // 3b. Tổng hợp theo Phương thức TT & Thu ngân
            gridBreakdowns.Rows.Clear();
            var byMethod = dtPaid.AsEnumerable()
                .GroupBy(r => r["PhuongThucTT"].ToString()!)
                .Select(g => new { Name = g.Key, Count = g.Count(), Total = g.Sum(r => Convert.ToDecimal(r["TongTien"])) })
                .OrderByDescending(x => x.Total);

            foreach (var item in byMethod)
            {
                var share = totalPaid > 0 ? item.Total * 100m / totalPaid : 0m;
                gridBreakdowns.Rows.Add("Phương thức TT", item.Name, item.Count, $"{item.Total:N0} đ", $"{share:0.0}%");
            }

            var byCashier = dtPaid.AsEnumerable()
                .GroupBy(r => r["ThuNgan"].ToString()!)
                .Select(g => new { Name = g.Key, Count = g.Count(), Total = g.Sum(r => Convert.ToDecimal(r["TongTien"])) })
                .OrderByDescending(x => x.Total);

            foreach (var item in byCashier)
            {
                var share = totalPaid > 0 ? item.Total * 100m / totalPaid : 0m;
                gridBreakdowns.Rows.Add("Thu ngân", item.Name, item.Count, $"{item.Total:N0} đ", $"{share:0.0}%");
            }

            // 4. Hóa đơn đang phục vụ tại bàn (Live từ FormGoiMon)
            string sqlLive = $@"
                SELECT hd.MaHoaDon,
                       {selectBan},
                       {(hasGioVao ? "ISNULL(hd.GioVao, hd.GioThanhToan)" : "hd.GioThanhToan")} AS GioVao,
                       {(hasThuNgan ? "ISNULL(NULLIF(LTRIM(RTRIM(hd.ThuNgan)), N''), N'—')" : "N'—'")} AS ThuNgan,
                       hd.TenKhach,
                       ISNULL((SELECT SUM(ct.SoLuong) FROM dbo.HoaDonChiTiet ct WHERE ct.MaHoaDon = hd.MaHoaDon), 0) AS SoMon,
                       {(hasTamTinh ? "hd.TamTinh" : "hd.TongTien")} AS TamTinh,
                       {(hasTienVat ? "hd.TienVAT" : "CAST(0 AS DECIMAL(18,0))")} AS TienVAT,
                       hd.TongTien
                FROM dbo.HoaDon hd
                {joinBan}
                WHERE hd.TrangThai = N'Chưa thanh toán'
                ORDER BY hd.NgayThanhToan DESC, hd.MaHoaDon DESC";

            var dtLive = DataProvider.ExecuteQuery(sqlLive);
            decimal liveTotal = 0;
            gridLiveOrders.Rows.Clear();
            foreach (DataRow row in dtLive.Rows)
            {
                var amt = Convert.ToDecimal(row["TongTien"]);
                liveTotal += amt;
                gridLiveOrders.Rows.Add(
                    row["MaHoaDon"],
                    row["TenBanHienThi"],
                    row["GioVao"],
                    row["ThuNgan"],
                    row["TenKhach"],
                    Convert.ToInt32(row["SoMon"]).ToString("N0"),
                    $"{Convert.ToDecimal(row["TamTinh"]):N0} đ",
                    $"{Convert.ToDecimal(row["TienVAT"]):N0} đ",
                    $"{amt:N0} đ");
            }

            // 5. Trạng thái Bàn ăn & Đặt bàn trực tuyến
            var dtStatus = DataProvider.ExecuteQuery(@"
                SELECT
                    (SELECT COUNT(*) FROM dbo.BanAn) AS TongBan,
                    (SELECT COUNT(*) FROM dbo.BanAn WHERE TrangThai = N'Đang phục vụ') AS BanPhucVu,
                    (SELECT COUNT(*) FROM dbo.BanAn WHERE TrangThai = N'Trống') AS BanTrong,
                    (SELECT COUNT(*) FROM dbo.BanAn WHERE TrangThai = N'Đã đặt') AS BanDaDat,
                    (SELECT COUNT(*) FROM dbo.DatBan WHERE TrangThai NOT IN (N'Đã hủy', N'Đã nhận bàn')) AS LichDatCho");

            int tongBan = 0, banPhucVu = 0, banTrong = 0, banDaDat = 0, lichDatCho = 0;
            if (dtStatus.Rows.Count > 0)
            {
                var sr = dtStatus.Rows[0];
                tongBan = Convert.ToInt32(sr["TongBan"]);
                banPhucVu = Convert.ToInt32(sr["BanPhucVu"]);
                banTrong = Convert.ToInt32(sr["BanTrong"]);
                banDaDat = Convert.ToInt32(sr["BanDaDat"]);
                lichDatCho = Convert.ToInt32(sr["LichDatCho"]);
            }

            decimal avgBill = dtPaid.Rows.Count > 0 ? Math.Round(totalPaid / dtPaid.Rows.Count, 0) : 0;

            lblKpiPaidVal.Text = $"{totalPaid:N0} đ";
            lblKpiPaidSub.Text = $"Giảm giá: {totalDiscount:N0} đ  |  VAT: {totalVat:N0} đ";

            lblKpiCountVal.Text = $"{dtPaid.Rows.Count:N0} hóa đơn";
            lblKpiCountSub.Text = $"Trung bình: {avgBill:N0} đ / đơn";

            lblKpiServingVal.Text = $"{liveTotal:N0} đ";
            lblKpiServingSub.Text = $"{dtLive.Rows.Count:N0} hóa đơn đang mở tại bàn";

            lblKpiTablesVal.Text = $"{banPhucVu} / {tongBan} bàn";
            lblKpiTablesSub.Text = $"Trống: {banTrong}  |  Đã đặt: {banDaDat}  |  Chờ: {lichDatCho}";

            lblSummary.Text =
                $"Cập nhật trực tuyến lúc {DateTime.Now:HH:mm:ss}   •   " +
                $"{dtPaid.Rows.Count:N0} hóa đơn đã TT ({totalPaid:N0} đ)   •   " +
                $"{dtLive.Rows.Count:N0} bàn đang phục vụ ({liveTotal:N0} đ)";
        }
        catch (SqlException ex)
        {
            lblSummary.Text = "Lỗi tải thống kê trực tuyến: " + ex.Message;
        }
    }

    private void ExportCsv()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "CSV UTF-8 (*.csv)|*.csv",
            FileName = $"ThongKeDoanhThu_DOKKI_{DateTime.Now:yyyyMMdd_HHmm}.csv",
            Title = "Xuất báo cáo doanh thu"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        var lines = new List<string>
        {
            $"Bao cao doanh thu DOKKI,{dateFrom.Value:dd/MM/yyyy} - {dateTo.Value:dd/MM/yyyy}",
            $"Doanh thu da thanh toan,{Csv(lblKpiPaidVal.Text)}",
            $"So hoa don,{Csv(lblKpiCountVal.Text)}",
            $"Dang phuc vu tai ban,{Csv(lblKpiServingVal.Text)}",
            $"Tinh trang ban,{Csv(lblKpiTablesVal.Text)} ({Csv(lblKpiTablesSub.Text)})",
            string.Empty,
            "Ma HD,Ngay thanh toan,Ban,Khach hang,Thu ngan,Hinh thuc TT,Tam tinh,Giam gia,VAT,Tong tien"
        };

        foreach (DataGridViewRow row in grid.Rows)
        {
            var cells = Enumerable.Range(0, grid.Columns.Count)
                .Select(i => Csv(row.Cells[i].Value?.ToString() ?? ""));
            lines.Add(string.Join(",", cells));
        }

        if (gridFoods.Rows.Count > 0)
        {
            lines.Add(string.Empty);
            lines.Add("Ma mon,Ten mon,Danh muc,So luong ban,Don gia TB,Doanh thu,Ty trong");
            foreach (DataGridViewRow row in gridFoods.Rows)
            {
                var cells = Enumerable.Range(0, gridFoods.Columns.Count)
                    .Select(i => Csv(row.Cells[i].Value?.ToString() ?? ""));
                lines.Add(string.Join(",", cells));
            }
        }

        File.WriteAllLines(dialog.FileName, lines, new UTF8Encoding(true));
        MessageBox.Show("Đã xuất báo cáo doanh thu thành công!", "Xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static string Csv(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
}
