using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace order
{
    public partial class FormThanhToan : Form
    {
        private readonly Color ColorDarkHeader = Color.FromArgb(38, 50, 56);
        private readonly Color ColorSuccess = Color.FromArgb(46, 125, 50);

        private readonly int _soBan;
        private readonly string _tenBan;
        private readonly string _maHD;

        private string _gioVao = "";
        private decimal _tamTinh = 0;
        private decimal _phanTramVAT = 8;
        private decimal _tienGiamGia = 0;
        private decimal _tienVAT = 0;
        private decimal _tongPhaiTra = 0;
        private decimal _tienKhachDua = 0;
        private decimal _tienThua = 0;
        private string _phuongThucTT = "Tiền mặt";

        private DataTable _dtChiTiet = new DataTable();

        // Constructor mặc định hỗ trợ Visual Studio Designer
        public FormThanhToan() : this(1, "Bàn 01", "HD0000")
        {
        }

        public FormThanhToan(int soBan, string tenBan, string maHD)
        {
            _soBan = soBan;
            _tenBan = tenBan;
            _maHD = maHD;

            InitializeComponent();

            this.Text = $"THANH TOÁN HÓA ĐƠN - {_tenBan.ToUpper()} ({_maHD})";
            lblHeader.Text = $"THANH TOÁN & IN HÓA ĐƠN   |   {_tenBan.ToUpper()}   |   MÃ HĐ: {_maHD}";
            lblThuNgan.Text = $"Thu ngân: {Session.HoTen}";
            lblQRInfo.Text = $"THANH TOÁN CHUYỂN KHOẢN / QUẸT THẺ\n\nNgân hàng: VIETCOMBANK - STK: 9988776655\nChủ TK: DOKKI BUFFET VIETNAM\nNội dung CK: TT {_maHD} {_tenBan}";
            cboGiamGia.SelectedIndex = 0;

            if (!DesignMode)
            {
                LoadDuLieuHoaDon();
            }
        }

        private void btnXemBill_Click(object? sender, EventArgs e) => HienThiXemTruocHoaDon();
        private void cboGiamGia_SelectedIndexChanged(object? sender, EventArgs e) => TinhToanTien();
        private void btnPTTT_TienMat_Click(object? sender, EventArgs e) => ChonPhuongThuc("Tiền mặt");
        private void btnPTTT_ChuyenKhoan_Click(object? sender, EventArgs e) => ChonPhuongThuc("Chuyển khoản QR");
        private void btnPTTT_The_Click(object? sender, EventArgs e) => ChonPhuongThuc("Thẻ ngân hàng");
        private void btnDuTien_Click(object? sender, EventArgs e) => txtKhachDua.Text = ((long)_tongPhaiTra).ToString();

        private void btnQuickCash_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                txtKhachDua.Text = btn.Tag.ToString();
            }
        }

        private void txtKhachDua_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void btnHuy_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ChonPhuongThuc(string method)
        {
            _phuongThucTT = method;

            btnPTTT_TienMat.BackColor = method == "Tiền mặt" ? ColorDarkHeader : Color.FromArgb(236, 239, 241);
            btnPTTT_TienMat.ForeColor = method == "Tiền mặt" ? Color.White : ColorDarkHeader;

            btnPTTT_ChuyenKhoan.BackColor = method == "Chuyển khoản QR" ? ColorDarkHeader : Color.FromArgb(236, 239, 241);
            btnPTTT_ChuyenKhoan.ForeColor = method == "Chuyển khoản QR" ? Color.White : ColorDarkHeader;

            btnPTTT_The.BackColor = method == "Thẻ ngân hàng" ? ColorDarkHeader : Color.FromArgb(236, 239, 241);
            btnPTTT_The.ForeColor = method == "Thẻ ngân hàng" ? Color.White : ColorDarkHeader;

            if (method == "Tiền mặt")
            {
                pnlTienMat.Visible = true;
                pnlChuyenKhoan.Visible = false;
                TinhTienThua();
            }
            else
            {
                pnlTienMat.Visible = false;
                pnlChuyenKhoan.Visible = true;
                _tienKhachDua = _tongPhaiTra;
                _tienThua = 0;
            }
        }

        private void LoadDuLieuHoaDon()
        {
            DataSet ds = DataProvider.ExecuteDataSet(
                "EXEC dbo.sp_LayHoaDonTheoBan @SoBan",
                new[] { new SqlParameter("@SoBan", _soBan) });

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow hd = ds.Tables[0].Rows[0];
                _gioVao = hd["GioVao"]?.ToString() ?? "";
                txtTenKhach.Text = hd["TenKhach"]?.ToString() ?? "Khách lẻ";
                _tamTinh = Convert.ToDecimal(hd["TamTinh"]);
                _phanTramVAT = Convert.ToDecimal(hd["PhanTramVAT"]);
            }

            dgvChiTiet.Rows.Clear();
            if (ds.Tables.Count > 1)
            {
                _dtChiTiet = ds.Tables[1];
                foreach (DataRow row in _dtChiTiet.Rows)
                {
                    string tenMon = row["TenMon"].ToString()!;
                    int sl = Convert.ToInt32(row["SoLuong"]);
                    decimal thanhTien = Convert.ToDecimal(row["ThanhTien"]);
                    decimal donGia = _dtChiTiet.Columns.Contains("DonGia")
                        ? Convert.ToDecimal(row["DonGia"])
                        : (sl > 0 ? thanhTien / sl : 0);

                    dgvChiTiet.Rows.Add(tenMon, sl, donGia, thanhTien);
                }
            }

            TinhToanTien();
            txtKhachDua.Text = ((long)_tongPhaiTra).ToString();
        }

        private void TinhToanTien()
        {
            decimal phanTramGiam = 0;
            switch (cboGiamGia.SelectedIndex)
            {
                case 1: phanTramGiam = 5; break;
                case 2: phanTramGiam = 10; break;
                case 3: phanTramGiam = 15; break;
                case 4: phanTramGiam = 20; break;
            }

            _tienGiamGia = Math.Round(_tamTinh * phanTramGiam / 100m, 0);
            decimal sauGiam = _tamTinh - _tienGiamGia;
            _tienVAT = Math.Round(sauGiam * _phanTramVAT / 100m, 0);
            _tongPhaiTra = sauGiam + _tienVAT;

            lblValTamTinh.Text = $"{_tamTinh:N0} đ";
            lblValGiamGia.Text = $"- {_tienGiamGia:N0} đ";
            lblValVAT.Text = $"{_tienVAT:N0} đ";
            lblValTongCong.Text = $"{_tongPhaiTra:N0} đ";

            if (_phuongThucTT != "Tiền mặt")
            {
                _tienKhachDua = _tongPhaiTra;
                _tienThua = 0;
            }
            else
            {
                TinhTienThua();
            }
        }

        private void TxtKhachDua_TextChanged(object? sender, EventArgs e)
        {
            string digits = txtKhachDua.Text.Replace(",", "").Replace(".", "").Trim();
            if (decimal.TryParse(digits, out decimal val))
            {
                _tienKhachDua = val;
                string formatted = $"{val:N0}";
                if (txtKhachDua.Text != formatted)
                {
                    txtKhachDua.Text = formatted;
                    txtKhachDua.SelectionStart = txtKhachDua.Text.Length;
                }
            }
            else
            {
                _tienKhachDua = 0;
            }
            TinhTienThua();
        }

        private void TinhTienThua()
        {
            _tienThua = _tienKhachDua - _tongPhaiTra;
            if (_tienThua < 0)
            {
                lblValTienThua.Text = $"Thiếu {Math.Abs(_tienThua):N0} đ";
                lblValTienThua.ForeColor = Color.Crimson;
            }
            else
            {
                lblValTienThua.Text = $"{_tienThua:N0} đ";
                lblValTienThua.ForeColor = ColorSuccess;
            }
        }

        private void BtnXacNhan_Click(object? sender, EventArgs e)
        {
            if (_phuongThucTT == "Tiền mặt" && _tienKhachDua < _tongPhaiTra)
            {
                MessageBox.Show($"Tiền khách đưa chưa đủ! Còn thiếu {Math.Abs(_tienThua):N0} đ.", "Chưa đủ tiền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKhachDua.Focus();
                return;
            }

            DataTable dtSchema = DataProvider.ExecuteQuery("SELECT TOP 1 * FROM dbo.HoaDon WHERE MaHoaDon = @MaHD",
                new[] { new SqlParameter("@MaHD", _maHD) });

            List<string> setClauses = new List<string>
            {
                "TenKhach = @TenKhach",
                "TamTinh = @TamTinh",
                "TienVAT = @TienVAT",
                "TongTien = @TongTien",
                "TrangThai = N'Đã thanh toán'"
            };

            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@TenKhach", string.IsNullOrWhiteSpace(txtTenKhach.Text) ? "Khách lẻ" : txtTenKhach.Text.Trim()),
                new SqlParameter("@TamTinh", _tamTinh),
                new SqlParameter("@TienVAT", _tienVAT),
                new SqlParameter("@TongTien", _tongPhaiTra),
                new SqlParameter("@MaHD", _maHD)
            };

            if (dtSchema.Columns.Contains("GiamGia"))
            {
                setClauses.Add("GiamGia = @GiamGia");
                parameters.Add(new SqlParameter("@GiamGia", _tienGiamGia));
            }
            if (dtSchema.Columns.Contains("GioRa"))
            {
                setClauses.Add("GioRa = @GioRa");
                bool isDateTime = dtSchema.Columns["GioRa"]!.DataType == typeof(DateTime);
                parameters.Add(new SqlParameter("@GioRa", isDateTime ? (object)DateTime.Now : DateTime.Now.ToString("HH:mm")));
            }
            if (dtSchema.Columns.Contains("PhuongThucTT"))
            {
                setClauses.Add("PhuongThucTT = @PTTT");
                parameters.Add(new SqlParameter("@PTTT", _phuongThucTT));
            }
            else if (dtSchema.Columns.Contains("HinhThucThanhToan"))
            {
                setClauses.Add("HinhThucThanhToan = @PTTT");
                parameters.Add(new SqlParameter("@PTTT", _phuongThucTT));
            }

            string sqlUpdateHD = $"UPDATE dbo.HoaDon SET {string.Join(", ", setClauses)} WHERE MaHoaDon = @MaHD";
            DataProvider.ExecuteNonQuery(sqlUpdateHD, parameters.ToArray());

            DataProvider.ExecuteNonQuery(
                "UPDATE dbo.BanAn SET TrangThai = N'Trống' WHERE SoBan = @SoBan",
                new[] { new SqlParameter("@SoBan", _soBan) });

            DataProvider.ExecuteNonQuery(
                "INSERT INTO dbo.NhatKyHoatDong (NoiDung) VALUES (@NoiDung)",
                new[] { new SqlParameter("@NoiDung", $"[{_tenBan}] Thanh toán HĐ {_maHD} ({_phuongThucTT}): {_tongPhaiTra:N0} đ") });

            DialogResult printAsk = MessageBox.Show(
                $"Thanh toán thành công hóa đơn {_maHD}!\nTổng tiền: {_tongPhaiTra:N0} đ  |  Tiền thừa: {Math.Max(0, _tienThua):N0} đ\n\nBạn có muốn xem trước / in hóa đơn nhiệt K80 không?",
                "Thanh toán hoàn tất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (printAsk == DialogResult.Yes)
            {
                HienThiXemTruocHoaDon();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void HienThiXemTruocHoaDon()
        {
            PrintDocument pd = new PrintDocument();
            int paperHeight = 460 + (dgvChiTiet.Rows.Count * 28);
            pd.DefaultPageSettings.PaperSize = new PaperSize("K80Receipt", 310, paperHeight);
            pd.PrintPage += Pd_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = pd,
                Width = 480,
                Height = 680,
                StartPosition = FormStartPosition.CenterParent
            };
            preview.ShowDialog();
        }

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics!;
            Font fTitle = new Font("Consolas", 13f, FontStyle.Bold);
            Font fSub = new Font("Consolas", 8.5f, FontStyle.Regular);
            Font fBold = new Font("Consolas", 9f, FontStyle.Bold);
            Font fRegular = new Font("Consolas", 8.5f, FontStyle.Regular);
            Font fTotal = new Font("Consolas", 11f, FontStyle.Bold);

            int y = 12;
            int left = 10;
            int width = 285;
            StringFormat center = new StringFormat { Alignment = StringAlignment.Center };
            StringFormat right = new StringFormat { Alignment = StringAlignment.Far };

            g.DrawString("DOKKI BUFFET HÀ NỘI", fTitle, Brushes.Black, new RectangleF(left, y, width, 24), center);
            y += 22;
            g.DrawString("Tầng 4 Vincom Center, Hà Nội", fSub, Brushes.Black, new RectangleF(left, y, width, 16), center);
            y += 15;
            g.DrawString("Hotline: 1900 636 888", fSub, Brushes.Black, new RectangleF(left, y, width, 16), center);
            y += 22;

            g.DrawString("HÓA ĐƠN THANH TOÁN", fBold, Brushes.Black, new RectangleF(left, y, width, 20), center);
            y += 22;

            g.DrawString($"Mã HĐ   : {_maHD}", fRegular, Brushes.Black, left, y); y += 15;
            g.DrawString($"Bàn     : {_tenBan}", fBold, Brushes.Black, left, y); y += 15;
            g.DrawString($"Giờ vào : {_gioVao}  -  Ra: {DateTime.Now:HH:mm}", fRegular, Brushes.Black, left, y); y += 15;
            g.DrawString($"Thu ngân: {Session.HoTen}", fRegular, Brushes.Black, left, y); y += 15;
            g.DrawString($"Khách   : {txtTenKhach.Text}", fRegular, Brushes.Black, left, y); y += 18;

            g.DrawString("------------------------------------------", fRegular, Brushes.Black, left, y); y += 14;
            g.DrawString("Món ăn                 SL       T.Tiền", fBold, Brushes.Black, left, y); y += 16;
            g.DrawString("------------------------------------------", fRegular, Brushes.Black, left, y); y += 14;

            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                string tenMon = row.Cells["TenMon"].Value.ToString()!.Split('\n')[0];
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
            g.DrawString($"{_tamTinh:N0} đ", fRegular, Brushes.Black, new RectangleF(left, y, width, 16), right); y += 16;

            if (_tienGiamGia > 0)
            {
                g.DrawString("Giảm giá:", fRegular, Brushes.Black, left, y);
                g.DrawString($"-{_tienGiamGia:N0} đ", fRegular, Brushes.Black, new RectangleF(left, y, width, 16), right); y += 16;
            }

            g.DrawString($"Thuế VAT ({_phanTramVAT}%):", fRegular, Brushes.Black, left, y);
            g.DrawString($"{_tienVAT:N0} đ", fRegular, Brushes.Black, new RectangleF(left, y, width, 16), right); y += 20;

            g.DrawString("TỔNG CỘNG:", fTotal, Brushes.Black, left, y);
            g.DrawString($"{_tongPhaiTra:N0} đ", fTotal, Brushes.Black, new RectangleF(left, y, width, 22), right); y += 24;

            g.DrawString($"Hình thức: {_phuongThucTT}", fRegular, Brushes.Black, left, y); y += 16;
            g.DrawString("Khách đưa:", fRegular, Brushes.Black, left, y);
            g.DrawString($"{_tienKhachDua:N0} đ", fRegular, Brushes.Black, new RectangleF(left, y, width, 16), right); y += 16;
            g.DrawString("Tiền thừa:", fBold, Brushes.Black, left, y);
            g.DrawString($"{Math.Max(0, _tienThua):N0} đ", fBold, Brushes.Black, new RectangleF(left, y, width, 16), right); y += 24;

            g.DrawString("==========================================", fRegular, Brushes.Black, left, y); y += 16;
            g.DrawString("CẢM ƠN QUÝ KHÁCH & HẸN GẶP LẠI!", fBold, Brushes.Black, new RectangleF(left, y, width, 20), center);
        }
    }
}