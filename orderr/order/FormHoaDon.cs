using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace order
{
    public class FormHoaDon : Form
    {
        private readonly Color ColorPrimary = Color.FromArgb(230, 81, 0);
        private readonly Color ColorDarkHeader = Color.FromArgb(38, 50, 56);
        private readonly Color ColorSuccess = Color.FromArgb(46, 125, 50);
        private readonly Color ColorBlue = Color.FromArgb(21, 101, 192);
        private readonly Color ColorBgMain = Color.FromArgb(244, 246, 249);

        private DataTable _dtAllHoaDon = new DataTable();

        private Label lblKpiDoanhThu = null!;
        private Label lblKpiDaTT = null!;
        private Label lblKpiChuaTT = null!;
        private Label lblKpiTrungBinh = null!;

        private TextBox txtTimKiem = null!;
        private ComboBox cboTrangThai = null!;
        private ComboBox cboPTTT = null!;
        private DataGridView dgvHoaDon = null!;

        private Label lblDetailHeader = null!;
        private Label lblDetailSub = null!;
        private DataGridView dgvChiTiet = null!;
        private Label lblDetTamTinh = null!;
        private Label lblDetGiamGia = null!;
        private Label lblDetVAT = null!;
        private Label lblDetTongCong = null!;
        private Button btnInLaiBill = null!;

        // Lưu thông tin hóa đơn đang chọn để in lại K80
        private string _selMaHD = "";
        private string _selTenBan = "";
        private string _selThoiGian = "";
        private string _selTenKhach = "";
        private string _selThuNgan = "";
        private string _selPTTT = "";
        private string _selTrangThai = "";
        private decimal _selTamTinh = 0;
        private decimal _selGiamGia = 0;
        private decimal _selPhanTramVAT = 8;
        private decimal _selTienVAT = 0;
        private decimal _selTongCong = 0;

        public FormHoaDon()
        {
            SetupUI();
            this.Load += (s, e) => LoadDanhSachHoaDon();
        }

        private void SetupUI()
        {
            this.Text = "DOKKI POS - QUẢN LÝ HÓA ĐƠN & LỊCH SỬ DOANH THU";
            this.Size = new Size(1240, 720);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = ColorBgMain;
            this.Font = new Font("Segoe UI", 9.5f);

            // 1. Header trên cùng
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = ColorDarkHeader, Padding = new Padding(16, 0, 16, 0) };
            Label lblTitle = new Label
            {
                Text = "QUẢN LÝ HÓA ĐƠN & DOANH THU BÁN HÀNG",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Label lblUser = new Label
            {
                Text = $"Nhân viên: {Session.HoTen} ({Session.ChucVu})",
                ForeColor = Color.LightGray,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight
            };
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblUser);

            // 2. 4 Thẻ thống kê nhanh (KPI)
            TableLayoutPanel tlpKpi = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 86,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(10, 8, 10, 4)
            };
            for (int i = 0; i < 4; i++) tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            lblKpiDoanhThu = CreateKpiCard(tlpKpi, 0, "DOANH THU ĐÃ THU", "0 đ", ColorSuccess);
            lblKpiDaTT = CreateKpiCard(tlpKpi, 1, "HÓA ĐƠN HOÀN TẤT", "0 đơn", ColorBlue);
            lblKpiChuaTT = CreateKpiCard(tlpKpi, 2, "BÀN ĐANG PHỤC VỤ", "0 bàn", ColorPrimary);
            lblKpiTrungBinh = CreateKpiCard(tlpKpi, 3, "TRUNG BÌNH / HÓA ĐƠN", "0 đ", ColorDarkHeader);

            // 3. Thanh lọc & tìm kiếm
            Panel pnlFilter = new Panel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(14, 6, 14, 6) };
            Panel pnlFilterInner = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10, 6, 10, 6) };

            txtTimKiem = new TextBox
            {
                Location = new Point(10, 8),
                Size = new Size(320, 26),
                PlaceholderText = "🔍 Tìm mã HĐ (HD...), tên bàn, tên khách..."
            };
            txtTimKiem.TextChanged += (s, e) => RenderHoaDonGrid();

            cboTrangThai = new ComboBox
            {
                Location = new Point(342, 8),
                Size = new Size(180, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Đã thanh toán", "Chưa thanh toán" });
            cboTrangThai.SelectedIndex = 0;
            cboTrangThai.SelectedIndexChanged += (s, e) => RenderHoaDonGrid();

            cboPTTT = new ComboBox
            {
                Location = new Point(534, 8),
                Size = new Size(190, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboPTTT.Items.AddRange(new object[] { "Tất cả hình thức TT", "Tiền mặt", "Chuyển khoản QR", "Thẻ ngân hàng" });
            cboPTTT.SelectedIndex = 0;
            cboPTTT.SelectedIndexChanged += (s, e) => RenderHoaDonGrid();

            Button btnLamMoi = new Button
            {
                Text = "↻ Làm mới dữ liệu",
                Location = new Point(738, 6),
                Size = new Size(140, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorDarkHeader,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.Click += (s, e) => LoadDanhSachHoaDon();

            pnlFilterInner.Controls.Add(txtTimKiem);
            pnlFilterInner.Controls.Add(cboTrangThai);
            pnlFilterInner.Controls.Add(cboPTTT);
            pnlFilterInner.Controls.Add(btnLamMoi);
            pnlFilter.Controls.Add(pnlFilterInner);

            // 4. Khu vực chính chia 2 cột: Trái (Danh sách HĐ) - Phải (Chi tiết HĐ & In lại)
            TableLayoutPanel tlpMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10, 2, 10, 10)
            };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            tlpMain.Controls.Add(BuildLeftGridPanel(), 0, 0);
            tlpMain.Controls.Add(BuildRightDetailPanel(), 1, 0);

            this.Controls.Add(tlpMain);
            this.Controls.Add(pnlFilter);
            this.Controls.Add(tlpKpi);
            this.Controls.Add(pnlTop);
        }

        private Label CreateKpiCard(TableLayoutPanel parent, int col, string title, string defaultValue, Color accentColor)
        {
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(12, 8, 12, 6) };
            Panel strip = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accentColor };
            Label lblT = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.DimGray
            };
            Label lblV = new Label
            {
                Text = defaultValue,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = accentColor,
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(lblV);
            card.Controls.Add(lblT);
            card.Controls.Add(strip);
            parent.Controls.Add(card, col, 0);
            return lblV;
        }

        private Panel BuildLeftGridPanel()
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(10) };

            Label lblHeader = new Label
            {
                Text = "DANH SÁCH HÓA ĐƠN (Bấm vào từng dòng để xem chi tiết)",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = ColorDarkHeader,
                Dock = DockStyle.Top,
                Height = 28
            };

            dgvHoaDon = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 34 },
                ColumnHeadersHeight = 34
            };
            dgvHoaDon.EnableHeadersVisualStyles = false;
            dgvHoaDon.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(236, 239, 241);
            dgvHoaDon.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvHoaDon.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 243, 224);
            dgvHoaDon.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaHoaDon", HeaderText = "Mã HĐ", FillWeight = 16, DefaultCellStyle = { Font = new Font("Segoe UI", 9f, FontStyle.Bold) } });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenBan", HeaderText = "Bàn", FillWeight = 14 });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThoiGian", HeaderText = "Giờ vào / ra", FillWeight = 18 });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenKhach", HeaderText = "Khách hàng", FillWeight = 18 });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "TongTien", HeaderText = "Tổng tiền", FillWeight = 17, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0", Font = new Font("Segoe UI", 9f, FontStyle.Bold) } });
            dgvHoaDon.Columns.Add(new DataGridViewTextBoxColumn { Name = "TrangThai", HeaderText = "Trạng thái", FillWeight = 17 });

            dgvHoaDon.SelectionChanged += DgvHoaDon_SelectionChanged;

            pnl.Controls.Add(dgvHoaDon);
            pnl.Controls.Add(lblHeader);
            return pnl;
        }

        private Panel BuildRightDetailPanel()
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(12) };

            Panel pnlTopInfo = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = ColorPrimary, Padding = new Padding(10, 6, 10, 6) };
            lblDetailHeader = new Label
            {
                Text = "CHI TIẾT HÓA ĐƠN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 24
            };
            lblDetailSub = new Label
            {
                Text = "Chọn một hóa đơn bên trái để xem danh sách món",
                ForeColor = Color.FromArgb(255, 235, 238),
                Font = new Font("Segoe UI", 8.5f),
                Dock = DockStyle.Bottom,
                Height = 20
            };
            pnlTopInfo.Controls.Add(lblDetailHeader);
            pnlTopInfo.Controls.Add(lblDetailSub);

            dgvChiTiet = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 32 },
                ColumnHeadersHeight = 32
            };
            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(236, 239, 241);
            dgvChiTiet.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenMon", HeaderText = "Tên món", FillWeight = 48 });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuong", HeaderText = "SL", FillWeight = 12, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonGia", HeaderText = "Đơn giá", FillWeight = 20, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" } });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThanhTien", HeaderText = "T.Tiền", FillWeight = 20, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0", Font = new Font("Segoe UI", 9f, FontStyle.Bold) } });

            Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 165, Padding = new Padding(0, 8, 0, 0) };

            lblDetTamTinh = new Label { Text = "Tạm tính: 0 đ", Dock = DockStyle.Top, Height = 22, TextAlign = ContentAlignment.MiddleRight };
            lblDetGiamGia = new Label { Text = "Giảm giá: - 0 đ", Dock = DockStyle.Top, Height = 22, TextAlign = ContentAlignment.MiddleRight, ForeColor = ColorSuccess };
            lblDetVAT = new Label { Text = "Thuế VAT (8%): 0 đ", Dock = DockStyle.Top, Height = 22, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.DimGray };
            lblDetTongCong = new Label { Text = "TỔNG CỘNG: 0 đ", Dock = DockStyle.Top, Height = 34, TextAlign = ContentAlignment.MiddleRight, ForeColor = ColorPrimary, Font = new Font("Segoe UI", 13f, FontStyle.Bold) };

            btnInLaiBill = new Button
            {
                Text = "🖨 IN LẠI HÓA ĐƠN NHIỆT (K80)",
                Dock = DockStyle.Bottom,
                Height = 46,
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorDarkHeader,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnInLaiBill.FlatAppearance.BorderSize = 0;
            btnInLaiBill.Click += (s, e) => InLaiHoaDonK80();

            pnlBottom.Controls.Add(btnInLaiBill);
            pnlBottom.Controls.Add(lblDetTongCong);
            pnlBottom.Controls.Add(lblDetVAT);
            pnlBottom.Controls.Add(lblDetGiamGia);
            pnlBottom.Controls.Add(lblDetTamTinh);

            pnl.Controls.Add(dgvChiTiet);
            pnl.Controls.Add(pnlBottom);
            pnl.Controls.Add(pnlTopInfo);
            return pnl;
        }

        private void LoadDanhSachHoaDon()
        {
            string sql = @"
                SELECT hd.*, ISNULL(b.TenBan, N'Bàn ' + CAST(hd.SoBan AS NVARCHAR(10))) AS TenBanHienThi
                FROM dbo.HoaDon hd
                LEFT JOIN dbo.BanAn b ON hd.SoBan = b.SoBan
                ORDER BY hd.MaHoaDon DESC";

            _dtAllHoaDon = DataProvider.ExecuteQuery(sql);
            CapNhatThongKeKPI();
            RenderHoaDonGrid();
        }

        private void CapNhatThongKeKPI()
        {
            decimal tongDoanhThu = 0;
            int soDonDaTT = 0;
            int soDonChuaTT = 0;

            foreach (DataRow row in _dtAllHoaDon.Rows)
            {
                string trangThai = row["TrangThai"]?.ToString() ?? "";
                decimal tongTien = row["TongTien"] != DBNull.Value ? Convert.ToDecimal(row["TongTien"]) : 0;

                if (trangThai == "Đã thanh toán")
                {
                    tongDoanhThu += tongTien;
                    soDonDaTT++;
                }
                else
                {
                    soDonChuaTT++;
                }
            }

            decimal trungBinh = soDonDaTT > 0 ? Math.Round(tongDoanhThu / soDonDaTT, 0) : 0;

            lblKpiDoanhThu.Text = $"{tongDoanhThu:N0} đ";
            lblKpiDaTT.Text = $"{soDonDaTT} hóa đơn";
            lblKpiChuaTT.Text = $"{soDonChuaTT} bàn";
            lblKpiTrungBinh.Text = $"{trungBinh:N0} đ";
        }

        private void RenderHoaDonGrid()
        {
            dgvHoaDon.Rows.Clear();

            string keyword = RemoveDiacritics(txtTimKiem.Text.Trim().ToLower());
            string filterTT = cboTrangThai.SelectedItem?.ToString() ?? "Tất cả trạng thái";
            string filterPTTT = cboPTTT.SelectedItem?.ToString() ?? "Tất cả hình thức TT";

            bool hasPtttCol = _dtAllHoaDon.Columns.Contains("PhuongThucTT");
            bool hasHtttCol = _dtAllHoaDon.Columns.Contains("HinhThucThanhToan");
            bool hasGioRaCol = _dtAllHoaDon.Columns.Contains("GioRa");

            foreach (DataRow row in _dtAllHoaDon.Rows)
            {
                string maHD = row["MaHoaDon"]?.ToString() ?? "";
                string tenBan = row["TenBanHienThi"]?.ToString() ?? "";
                string tenKhach = row["TenKhach"]?.ToString() ?? "Khách lẻ";
                string trangThai = row["TrangThai"]?.ToString() ?? "";

                string pttt = "Tiền mặt";
                if (hasPtttCol && row["PhuongThucTT"] != DBNull.Value) pttt = row["PhuongThucTT"].ToString()!;
                else if (hasHtttCol && row["HinhThucThanhToan"] != DBNull.Value) pttt = row["HinhThucThanhToan"].ToString()!;

                if (filterTT != "Tất cả trạng thái" && trangThai != filterTT) continue;
                if (filterPTTT != "Tất cả hình thức TT" && !pttt.Equals(filterPTTT, StringComparison.OrdinalIgnoreCase)) continue;

                if (!string.IsNullOrEmpty(keyword))
                {
                    string target = RemoveDiacritics($"{maHD} {tenBan} {tenKhach}".ToLower());
                    if (!target.Contains(keyword)) continue;
                }

                string gioVao = FormatTimeValue(row["GioVao"]);
                string gioRa = hasGioRaCol ? FormatTimeValue(row["GioRa"]) : "";
                string thoiGian = string.IsNullOrEmpty(gioRa) ? gioVao : $"{gioVao} - {gioRa}";

                decimal tongTien = row["TongTien"] != DBNull.Value ? Convert.ToDecimal(row["TongTien"]) : 0;

                int idx = dgvHoaDon.Rows.Add(maHD, tenBan, thoiGian, tenKhach, tongTien, trangThai);
                dgvHoaDon.Rows[idx].Tag = row;

                if (trangThai == "Đã thanh toán")
                {
                    dgvHoaDon.Rows[idx].Cells["TrangThai"].Style.ForeColor = ColorSuccess;
                    dgvHoaDon.Rows[idx].Cells["TrangThai"].Style.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                }
                else
                {
                    dgvHoaDon.Rows[idx].Cells["TrangThai"].Style.ForeColor = ColorPrimary;
                    dgvHoaDon.Rows[idx].Cells["TrangThai"].Style.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                }
            }
        }

        private void DgvHoaDon_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvHoaDon.SelectedRows.Count == 0)
            {
                btnInLaiBill.Enabled = false;
                return;
            }

            if (dgvHoaDon.SelectedRows[0].Tag is not DataRow hd) return;

            _selMaHD = hd["MaHoaDon"]?.ToString() ?? "";
            _selTenBan = hd["TenBanHienThi"]?.ToString() ?? "";
            _selTenKhach = hd["TenKhach"]?.ToString() ?? "Khách lẻ";
            _selTrangThai = hd["TrangThai"]?.ToString() ?? "";
            _selTamTinh = hd["TamTinh"] != DBNull.Value ? Convert.ToDecimal(hd["TamTinh"]) : 0;
            _selPhanTramVAT = hd["PhanTramVAT"] != DBNull.Value ? Convert.ToDecimal(hd["PhanTramVAT"]) : 8;
            _selTienVAT = hd["TienVAT"] != DBNull.Value ? Convert.ToDecimal(hd["TienVAT"]) : 0;
            _selTongCong = hd["TongTien"] != DBNull.Value ? Convert.ToDecimal(hd["TongTien"]) : 0;
            _selGiamGia = _dtAllHoaDon.Columns.Contains("GiamGia") && hd["GiamGia"] != DBNull.Value
                             ? Convert.ToDecimal(hd["GiamGia"]) : 0;

            _selThuNgan = _dtAllHoaDon.Columns.Contains("ThuNgan") && hd["ThuNgan"] != DBNull.Value
                             ? hd["ThuNgan"].ToString()! : Session.HoTen;

            _selPTTT = "Tiền mặt";
            if (_dtAllHoaDon.Columns.Contains("PhuongThucTT") && hd["PhuongThucTT"] != DBNull.Value)
                _selPTTT = hd["PhuongThucTT"].ToString()!;
            else if (_dtAllHoaDon.Columns.Contains("HinhThucThanhToan") && hd["HinhThucThanhToan"] != DBNull.Value)
                _selPTTT = hd["HinhThucThanhToan"].ToString()!;

            string gioVao = FormatTimeValue(hd["GioVao"]);
            string gioRa = _dtAllHoaDon.Columns.Contains("GioRa") ? FormatTimeValue(hd["GioRa"]) : "";
            _selThoiGian = string.IsNullOrEmpty(gioRa) ? $"Vào: {gioVao}" : $"{gioVao} - {gioRa}";

            lblDetailHeader.Text = $"HÓA ĐƠN {_selMaHD}  •  {_selTenBan.ToUpper()}";
            lblDetailSub.Text = $"{_selThoiGian}  |  Khách: {_selTenKhach}  |  {_selPTTT}";

            lblDetTamTinh.Text = $"Tạm tính: {_selTamTinh:N0} đ";
            lblDetGiamGia.Text = $"Giảm giá: - {_selGiamGia:N0} đ";
            lblDetVAT.Text = $"Thuế VAT ({_selPhanTramVAT}%): {_selTienVAT:N0} đ";
            lblDetTongCong.Text = $"TỔNG CỘNG: {_selTongCong:N0} đ";

            // Tải danh sách món của hóa đơn
            string sqlCT = @"
                SELECT m.TenMon, ct.SoLuong, m.Gia AS DonGia, ct.ThanhTien, ISNULL(ct.GhiChu, N'') AS GhiChu
                FROM dbo.HoaDonChiTiet ct
                INNER JOIN dbo.MonAn m ON ct.MaMon = m.MaMon
                WHERE ct.MaHoaDon = @MaHD";

            DataTable dtCT = DataProvider.ExecuteQuery(sqlCT, new[] { new SqlParameter("@MaHD", _selMaHD) });
            dgvChiTiet.Rows.Clear();
            foreach (DataRow item in dtCT.Rows)
            {
                string tenMon = item["TenMon"].ToString()!;
                string ghiChu = item["GhiChu"]?.ToString() ?? "";
                if (!string.IsNullOrWhiteSpace(ghiChu)) tenMon += $" ({ghiChu})";

                dgvChiTiet.Rows.Add(tenMon, item["SoLuong"], item["DonGia"], item["ThanhTien"]);
            }

            btnInLaiBill.Enabled = true;
        }

        private void InLaiHoaDonK80()
        {
            if (string.IsNullOrEmpty(_selMaHD)) return;

            PrintDocument pd = new PrintDocument();
            int paperHeight = 440 + (dgvChiTiet.Rows.Count * 28);
            pd.DefaultPageSettings.PaperSize = new PaperSize("K80Receipt", 310, paperHeight);
            pd.PrintPage += (sender, e) =>
            {
                Graphics g = e.Graphics!;
                Font fTitle = new Font("Consolas", 13f, FontStyle.Bold);
                Font fSub = new Font("Consolas", 8.5f, FontStyle.Regular);
                Font fBold = new Font("Consolas", 9f, FontStyle.Bold);
                Font fRegular = new Font("Consolas", 8.5f, FontStyle.Regular);
                Font fTotal = new Font("Consolas", 11f, FontStyle.Bold);

                int y = 12, left = 10, width = 285;
                StringFormat center = new StringFormat { Alignment = StringAlignment.Center };
                StringFormat right = new StringFormat { Alignment = StringAlignment.Far };

                g.DrawString("DOKKI BUFFET HÀ NỘI", fTitle, Brushes.Black, new RectangleF(left, y, width, 24), center); y += 22;
                g.DrawString("Tầng 4 Vincom Center, Hà Nội", fSub, Brushes.Black, new RectangleF(left, y, width, 16), center); y += 15;
                g.DrawString("Hotline: 1900 636 888", fSub, Brushes.Black, new RectangleF(left, y, width, 16), center); y += 22;

                string tieuDePhieu = _selTrangThai == "Đã thanh toán" ? "HÓA ĐƠN THANH TOÁN (BẢN SAO)" : "PHIẾU TẠM TÍNH";
                g.DrawString(tieuDePhieu, fBold, Brushes.Black, new RectangleF(left, y, width, 20), center); y += 22;

                g.DrawString($"Mã HĐ    : {_selMaHD}", fRegular, Brushes.Black, left, y); y += 15;
                g.DrawString($"Bàn      : {_selTenBan}", fBold, Brushes.Black, left, y); y += 15;
                g.DrawString($"Thời gian: {_selThoiGian}", fRegular, Brushes.Black, left, y); y += 15;
                g.DrawString($"Thu ngân : {_selThuNgan}", fRegular, Brushes.Black, left, y); y += 15;
                g.DrawString($"Khách    : {_selTenKhach}", fRegular, Brushes.Black, left, y); y += 18;

                g.DrawString("------------------------------------------", fRegular, Brushes.Black, left, y); y += 14;
                g.DrawString("Món ăn                 SL       T.Tiền", fBold, Brushes.Black, left, y); y += 16;
                g.DrawString("------------------------------------------", fRegular, Brushes.Black, left, y); y += 14;

                foreach (DataGridViewRow row in dgvChiTiet.Rows)
                {
                    string tenMon = row.Cells["TenMon"].Value.ToString()!;
                    if (tenMon.Length > 21) tenMon = tenMon.Substring(0, 20) + "…";
                    string sl = row.Cells["SoLuong"].Value.ToString()!;
                    decimal tt = Convert.ToDecimal(row.Cells["ThanhTien"].Value);

                    g.DrawString(tenMon, fRegular, Brushes.Black, left, y);
                    g.DrawString($"x{sl}", fRegular, Brushes.Black, left + 165, y);
                    g.DrawString($"{tt:N0}", fRegular, Brushes.Black, new RectangleF(left, y, width, 16), right);
                    y += 18;
                }

                g.DrawString("------------------------------------------", fRegular, Brushes.Black, left, y); y += 16;

                g.DrawString("Tạm tính:", fRegular, Brushes.Black, left, y);
                g.DrawString($"{_selTamTinh:N0} đ", fRegular, Brushes.Black, new RectangleF(left, y, width, 16), right); y += 16;

                if (_selGiamGia > 0)
                {
                    g.DrawString("Giảm giá:", fRegular, Brushes.Black, left, y);
                    g.DrawString($"-{_selGiamGia:N0} đ", fRegular, Brushes.Black, new RectangleF(left, y, width, 16), right); y += 16;
                }

                g.DrawString($"Thuế VAT ({_selPhanTramVAT}%):", fRegular, Brushes.Black, left, y);
                g.DrawString($"{_selTienVAT:N0} đ", fRegular, Brushes.Black, new RectangleF(left, y, width, 16), right); y += 20;

                g.DrawString("TỔNG CỘNG:", fTotal, Brushes.Black, left, y);
                g.DrawString($"{_selTongCong:N0} đ", fTotal, Brushes.Black, new RectangleF(left, y, width, 22), right); y += 24;

                g.DrawString($"Hình thức: {_selPTTT} ({_selTrangThai})", fRegular, Brushes.Black, left, y); y += 22;
                g.DrawString("==========================================", fRegular, Brushes.Black, left, y); y += 16;
                g.DrawString("CẢM ƠN QUÝ KHÁCH & HẸN GẶP LẠI!", fBold, Brushes.Black, new RectangleF(left, y, width, 20), center);
            };

            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = pd,
                Width = 480,
                Height = 680,
                StartPosition = FormStartPosition.CenterParent
            };
            preview.ShowDialog();
        }

        private static string FormatTimeValue(object? val)
        {
            if (val == null || val == DBNull.Value) return "";
            if (val is DateTime dt) return dt.ToString("dd/MM HH:mm");
            return val.ToString() ?? "";
        }

        private static string RemoveDiacritics(string text)
        {
            string normalized = text.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D');
        }
    }
}