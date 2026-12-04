using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Phan_mem_quan_li_nha_hang_dokki;

namespace order
{
    public partial class FormHoaDon : Form
    {
        private readonly Color ColorPrimary = Color.FromArgb(230, 81, 0);
        private readonly Color ColorSuccess = Color.FromArgb(46, 125, 50);

        private DataTable _dtAllHoaDon = new DataTable();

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
            InitializeComponent();
            FormClosed += (_, _) => DokkiStore.DataChanged -= LoadDanhSachHoaDon;
        }

        private void FormHoaDon_Load(object? sender, EventArgs e)
        {
            lblUser.Text = $"Nhân viên: {Session.TenDangNhap} ({Session.Quyen})";
            cboTrangThai.SelectedIndex = 0;
            cboPTTT.SelectedIndex = 0;
            DokkiStore.DataChanged += LoadDanhSachHoaDon;
            LoadDanhSachHoaDon();
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e) => RenderHoaDonGrid();
        private void cboTrangThai_SelectedIndexChanged(object? sender, EventArgs e) => RenderHoaDonGrid();
        private void cboPTTT_SelectedIndexChanged(object? sender, EventArgs e) => RenderHoaDonGrid();
        private void btnLamMoi_Click(object? sender, EventArgs e) => LoadDanhSachHoaDon();
        private void btnInLaiBill_Click(object? sender, EventArgs e) => InLaiHoaDonK80();

        private void LoadDanhSachHoaDon()
        {
            // Kiểm tra schema thực tế của dbo.HoaDon để truy vấn tương thích cả 2 cấu trúc bảng
            DataTable dtCheck = DataProvider.ExecuteQuery("SELECT TOP 0 * FROM dbo.HoaDon");
            bool hasSoBan = dtCheck.Columns.Contains("SoBan");

            string sql = hasSoBan
                ? @"SELECT hd.*, ISNULL(b.TenBan, N'Bàn ' + CAST(hd.SoBan AS NVARCHAR(10))) AS TenBanHienThi
                    FROM dbo.HoaDon hd
                    LEFT JOIN dbo.BanAn b ON hd.SoBan = b.SoBan
                    ORDER BY hd.MaHoaDon DESC"
                : @"SELECT hd.*, hd.TenBan AS TenBanHienThi
                    FROM dbo.HoaDon hd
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

            bool hasTrangThai = _dtAllHoaDon.Columns.Contains("TrangThai");

            foreach (DataRow row in _dtAllHoaDon.Rows)
            {
                string trangThai = hasTrangThai && row["TrangThai"] != DBNull.Value
                    ? row["TrangThai"].ToString()!
                    : "Đã thanh toán";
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
            bool hasGioVaoCol = _dtAllHoaDon.Columns.Contains("GioVao");
            bool hasGioRaCol = _dtAllHoaDon.Columns.Contains("GioRa");
            bool hasGioTTCol = _dtAllHoaDon.Columns.Contains("GioThanhToan");
            bool hasNgayTTCol = _dtAllHoaDon.Columns.Contains("NgayThanhToan");
            bool hasTrangThaiCol = _dtAllHoaDon.Columns.Contains("TrangThai");

            // Lấy chỉ số cột cuối cùng an toàn tuyệt đối, không phụ thuộc Name của Designer
            int trangThaiColIdx = dgvHoaDon.Columns.Count - 1;

            foreach (DataRow row in _dtAllHoaDon.Rows)
            {
                string maHD = row["MaHoaDon"]?.ToString() ?? "";
                string tenBan = row["TenBanHienThi"]?.ToString() ?? "";
                string tenKhach = row["TenKhach"]?.ToString() ?? "Khách lẻ";
                string trangThai = hasTrangThaiCol && row["TrangThai"] != DBNull.Value
                    ? row["TrangThai"].ToString()!
                    : "Đã thanh toán";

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

                string thoiGian = "";
                if (hasGioVaoCol)
                {
                    string gioVao = FormatTimeValue(row["GioVao"]);
                    string gioRa = hasGioRaCol ? FormatTimeValue(row["GioRa"]) : "";
                    if (!string.IsNullOrEmpty(gioVao) || !string.IsNullOrEmpty(gioRa))
                        thoiGian = string.IsNullOrEmpty(gioRa) ? gioVao : $"{gioVao} - {gioRa}";
                }
                if (string.IsNullOrEmpty(thoiGian) && hasNgayTTCol && row["NgayThanhToan"] != DBNull.Value)
                {
                    thoiGian = FormatTimeValue(row["NgayThanhToan"]);
                }
                if (string.IsNullOrEmpty(thoiGian) && hasGioTTCol)
                {
                    thoiGian = FormatTimeValue(row["GioThanhToan"]);
                }

                decimal tongTien = row["TongTien"] != DBNull.Value ? Convert.ToDecimal(row["TongTien"]) : 0;

                int idx = dgvHoaDon.Rows.Add(maHD, tenBan, thoiGian, tenKhach, tongTien, trangThai);
                dgvHoaDon.Rows[idx].Tag = row;

                if (trangThaiColIdx >= 0 && trangThaiColIdx < dgvHoaDon.Rows[idx].Cells.Count)
                {
                    dgvHoaDon.Rows[idx].Cells[trangThaiColIdx].Style.ForeColor =
                        trangThai == "Đã thanh toán" ? ColorSuccess : ColorPrimary;
                    dgvHoaDon.Rows[idx].Cells[trangThaiColIdx].Style.Font =
                        new Font("Segoe UI", 9f, FontStyle.Bold);
                }
            }
        }

        private void DgvHoaDon_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvHoaDon.SelectedRows.Count == 0)
            {
                _selMaHD = "";
                lblDetailHeader.Text = "CHỌN MỘT HÓA ĐƠN ĐỂ XEM CHI TIẾT";
                lblDetailSub.Text = "Không có hóa đơn được chọn";
                lblDetTamTinh.Text = "Tạm tính: 0 đ";
                lblDetGiamGia.Text = "Giảm giá: - 0 đ";
                lblDetVAT.Text = "Thuế VAT (8%): 0 đ";
                lblDetTongCong.Text = "TỔNG CỘNG: 0 đ";
                dgvChiTiet.Rows.Clear();
                btnInLaiBill.Enabled = false;
                return;
            }

            if (dgvHoaDon.SelectedRows[0].Tag is not DataRow hd) return;

            _selMaHD = hd["MaHoaDon"]?.ToString() ?? "";
            _selTenBan = hd["TenBanHienThi"]?.ToString() ?? "";
            _selTenKhach = hd["TenKhach"]?.ToString() ?? "Khách lẻ";
            _selTrangThai = _dtAllHoaDon.Columns.Contains("TrangThai") && hd["TrangThai"] != DBNull.Value
                ? hd["TrangThai"].ToString()!
                : "Đã thanh toán";

            _selTongCong = hd["TongTien"] != DBNull.Value ? Convert.ToDecimal(hd["TongTien"]) : 0;
            _selPhanTramVAT = _dtAllHoaDon.Columns.Contains("PhanTramVAT") && hd["PhanTramVAT"] != DBNull.Value
                ? Convert.ToDecimal(hd["PhanTramVAT"])
                : 8;
            _selGiamGia = _dtAllHoaDon.Columns.Contains("GiamGia") && hd["GiamGia"] != DBNull.Value
                ? Convert.ToDecimal(hd["GiamGia"])
                : 0;

            if (_dtAllHoaDon.Columns.Contains("TamTinh") && hd["TamTinh"] != DBNull.Value)
            {
                _selTamTinh = Convert.ToDecimal(hd["TamTinh"]);
                _selTienVAT = _dtAllHoaDon.Columns.Contains("TienVAT") && hd["TienVAT"] != DBNull.Value
                    ? Convert.ToDecimal(hd["TienVAT"])
                    : Math.Round((_selTamTinh - _selGiamGia) * _selPhanTramVAT / 100m, 0);
            }
            else
            {
                _selTamTinh = Math.Round(_selTongCong / (1m + _selPhanTramVAT / 100m), 0);
                _selTienVAT = _selTongCong - _selTamTinh;
            }

            _selThuNgan = _dtAllHoaDon.Columns.Contains("ThuNgan") && hd["ThuNgan"] != DBNull.Value
                ? hd["ThuNgan"].ToString()!
                : Session.TenDangNhap;

            _selPTTT = "Tiền mặt";
            if (_dtAllHoaDon.Columns.Contains("PhuongThucTT") && hd["PhuongThucTT"] != DBNull.Value)
                _selPTTT = hd["PhuongThucTT"].ToString()!;
            else if (_dtAllHoaDon.Columns.Contains("HinhThucThanhToan") && hd["HinhThucThanhToan"] != DBNull.Value)
                _selPTTT = hd["HinhThucThanhToan"].ToString()!;

            _selThoiGian = "";
            if (_dtAllHoaDon.Columns.Contains("GioVao"))
            {
                string gioVao = FormatTimeValue(hd["GioVao"]);
                string gioRa = _dtAllHoaDon.Columns.Contains("GioRa") ? FormatTimeValue(hd["GioRa"]) : "";
                if (!string.IsNullOrEmpty(gioVao) || !string.IsNullOrEmpty(gioRa))
                    _selThoiGian = string.IsNullOrEmpty(gioRa) ? $"Vào: {gioVao}" : $"{gioVao} - {gioRa}";
            }
            if (string.IsNullOrEmpty(_selThoiGian) && _dtAllHoaDon.Columns.Contains("NgayThanhToan") && hd["NgayThanhToan"] != DBNull.Value)
            {
                _selThoiGian = FormatTimeValue(hd["NgayThanhToan"]);
            }
            if (string.IsNullOrEmpty(_selThoiGian) && _dtAllHoaDon.Columns.Contains("GioThanhToan"))
            {
                _selThoiGian = FormatTimeValue(hd["GioThanhToan"]);
            }

            lblDetailHeader.Text = $"HÓA ĐƠN {_selMaHD}  •  {_selTenBan.ToUpper()}";
            lblDetailSub.Text = $"{_selThoiGian}  |  Khách: {_selTenKhach}  |  {_selPTTT}";

            lblDetTamTinh.Text = $"Tạm tính: {_selTamTinh:N0} đ";
            lblDetGiamGia.Text = $"Giảm giá: - {_selGiamGia:N0} đ";
            lblDetVAT.Text = $"Thuế VAT ({_selPhanTramVAT}%): {_selTienVAT:N0} đ";
            lblDetTongCong.Text = $"TỔNG CỘNG: {_selTongCong:N0} đ";

            // Tương thích cả 2 cấu trúc bảng HoaDonChiTiet (có sẵn TenMon/DonGia hoặc JOIN MonAn)
            DataTable dtCTSchema = DataProvider.ExecuteQuery("SELECT TOP 0 * FROM dbo.HoaDonChiTiet");
            bool ctHasTenMon = dtCTSchema.Columns.Contains("TenMon");
            bool ctHasGhiChu = dtCTSchema.Columns.Contains("GhiChu");

            string sqlCT = ctHasTenMon
                ? $@"SELECT TenMon, SoLuong, DonGia, ThanhTien, {(ctHasGhiChu ? "ISNULL(GhiChu, N'')" : "N''")} AS GhiChu
                     FROM dbo.HoaDonChiTiet
                     WHERE MaHoaDon = @MaHD"
                : $@"SELECT m.TenMon, ct.SoLuong, m.Gia AS DonGia, ct.ThanhTien, {(ctHasGhiChu ? "ISNULL(ct.GhiChu, N'')" : "N''")} AS GhiChu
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
                    string tenMon = row.Cells[0].Value?.ToString() ?? "";
                    if (tenMon.Length > 21) tenMon = tenMon.Substring(0, 20) + "…";
                    string sl = row.Cells[1].Value?.ToString() ?? "0";
                    decimal tt = Convert.ToDecimal(row.Cells[3].Value);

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