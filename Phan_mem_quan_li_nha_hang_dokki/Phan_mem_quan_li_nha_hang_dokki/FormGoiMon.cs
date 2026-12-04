using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Phan_mem_quan_li_nha_hang_dokki;

namespace order
{
    public partial class FormGoiMon : Form
    {
        private readonly Color ColorPrimary = Color.FromArgb(230, 81, 0);
        private readonly Color ColorDarkHeader = Color.FromArgb(38, 50, 56);

        private readonly Color ColorEmptyBg = Color.FromArgb(232, 245, 233);
        private readonly Color ColorEmptyAccent = Color.FromArgb(46, 125, 50);

        private readonly Color ColorServingBg = Color.FromArgb(255, 224, 178);
        private readonly Color ColorServingAccent = Color.FromArgb(230, 81, 0);

        private readonly Color ColorBookedBg = Color.FromArgb(227, 242, 253);
        private readonly Color ColorBookedAccent = Color.FromArgb(21, 101, 192);

        private int _currentSoBan = -1;
        private string _currentTenBan = "";
        private string _currentMaHD = "";
        private DataTable _dtAllMonAn = new DataTable();
        private bool _isRefreshing = false;

        public FormGoiMon()
        {
            InitializeComponent();
            EnableDoubleBuffer(flpBanAn);
            EnableDoubleBuffer(flpThucDon);
            FormClosed += (_, _) => DokkiStore.DataChanged -= RefreshFromDatabase;
        }

        private void FormGoiMon_Load(object? sender, EventArgs e)
        {
            lblUser.Text = $"Thu ngân: {Session.TenDangNhap} ({Session.Quyen})   |   {DateTime.Now:dd/MM/yyyy}    ";
            cboKhuVuc.SelectedIndex = 0;
            cboTrangThaiBan.SelectedIndex = 0;
            LoadDanhMuc();
            LoadDanhSachMonAn();
            LoadDanhSachBan();
            DokkiStore.DataChanged += RefreshFromDatabase;
        }

        private void RefreshFromDatabase()
        {
            if (_isRefreshing) return;
            _isRefreshing = true;
            try
            {
                LoadDanhMuc();
                LoadDanhSachMonAn();
                LoadDanhSachBan();
                if (_currentSoBan != -1)
                    LoadChiTietHoaDonCuaBan();
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private void btnXemHoaDon_Click(object? sender, EventArgs e)
        {
            using (FormHoaDon frmHD = new FormHoaDon())
            {
                frmHD.ShowDialog();
            }
            LoadDanhSachBan();
        }

        private void cboKhuVuc_SelectedIndexChanged(object? sender, EventArgs e) => LoadDanhSachBan();
        private void cboTrangThaiBan_SelectedIndexChanged(object? sender, EventArgs e) => LoadDanhSachBan();
        private void txtTimMon_TextChanged(object? sender, EventArgs e) => RenderMenuCards();
        private void cboDanhMuc_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_isRefreshing) RenderMenuCards();
        }

        #region 1. LOAD DỮ LIỆU BÀN ĂN & THỰC ĐƠN TỪ SQL
        private void LoadDanhMuc()
        {
            var selectedCategory = cboDanhMuc.SelectedItem?.ToString();
            DataTable dt = DataProvider.ExecuteQuery("SELECT TenDanhMuc FROM dbo.DanhMuc WHERE TrangThai = N'Đang phục vụ'");
            cboDanhMuc.Items.Clear();
            cboDanhMuc.Items.Add("Tất cả danh mục");
            foreach (DataRow row in dt.Rows)
            {
                cboDanhMuc.Items.Add(row["TenDanhMuc"].ToString()!);
            }
            cboDanhMuc.SelectedItem = cboDanhMuc.Items.Contains(selectedCategory) ? selectedCategory : "Tất cả danh mục";
        }

        private void LoadDanhSachMonAn()
        {
            _dtAllMonAn = DataProvider.ExecuteQuery("SELECT MaMon, TenMon, DanhMuc, Gia, DonVi, TrangThai FROM dbo.MonAn ORDER BY TenMon");
            RenderMenuCards();
        }

        private void LoadDanhSachBan()
        {
            flpBanAn.SuspendLayout();
            flpBanAn.Controls.Clear();

            string sql = @"
                SELECT b.SoBan, b.TenBan, b.TrangThai, b.SucChua, b.KhuVuc,
                       hd.MaHoaDon, hd.GioVao, ISNULL(hd.TongTien, 0) AS TongTien
                FROM dbo.BanAn b
                LEFT JOIN dbo.HoaDon hd ON b.SoBan = hd.SoBan AND hd.TrangThai = N'Chưa thanh toán'
                ORDER BY b.SoBan";

            DataTable dt = DataProvider.ExecuteQuery(sql);
            string filterKhuVuc = cboKhuVuc.SelectedItem?.ToString() ?? "Tất cả khu vực";
            string filterTrangThai = cboTrangThaiBan.SelectedItem?.ToString() ?? "Tất cả trạng thái";

            foreach (DataRow row in dt.Rows)
            {
                string khuVuc = row["KhuVuc"].ToString()!;
                string trangThai = row["TrangThai"].ToString()!;

                if (filterKhuVuc != "Tất cả khu vực" && khuVuc != filterKhuVuc) continue;
                if (filterTrangThai != "Tất cả trạng thái" && trangThai != filterTrangThai) continue;

                int soBan = Convert.ToInt32(row["SoBan"]);
                string tenBan = row["TenBan"].ToString()!;
                decimal tongTien = Convert.ToDecimal(row["TongTien"]);
                string gioVao = row["GioVao"]?.ToString() ?? "";

                Color cardBg = ColorEmptyBg;
                Color accentColor = ColorEmptyAccent;

                if (trangThai == "Đang phục vụ")
                {
                    cardBg = ColorServingBg;
                    accentColor = ColorServingAccent;
                }
                else if (trangThai == "Đã đặt")
                {
                    cardBg = ColorBookedBg;
                    accentColor = ColorBookedAccent;
                }

                Panel card = new Panel
                {
                    Width = 112,
                    Height = 96,
                    Margin = new Padding(5),
                    Cursor = Cursors.Hand,
                    BackColor = cardBg,
                    BorderStyle = BorderStyle.FixedSingle,
                    Tag = soBan
                };

                if (soBan == _currentSoBan)
                {
                    card.Paint += (s, pe) =>
                    {
                        ControlPaint.DrawBorder(pe.Graphics, card.ClientRectangle,
                            ColorDarkHeader, 3, ButtonBorderStyle.Solid,
                            ColorDarkHeader, 3, ButtonBorderStyle.Solid,
                            ColorDarkHeader, 3, ButtonBorderStyle.Solid,
                            ColorDarkHeader, 3, ButtonBorderStyle.Solid);
                    };
                }

                Panel pnlStrip = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 6,
                    BackColor = accentColor
                };

                Label lblName = new Label
                {
                    Text = tenBan,
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                    ForeColor = accentColor,
                    Location = new Point(6, 11),
                    Size = new Size(98, 22)
                };

                Label lblSub = new Label
                {
                    Text = trangThai == "Đang phục vụ" ? $"Vào: {gioVao}" : trangThai,
                    Font = new Font("Segoe UI", 8.5f, trangThai == "Đã đặt" ? FontStyle.Bold : FontStyle.Regular),
                    ForeColor = trangThai == "Đang phục vụ" ? Color.FromArgb(78, 52, 46) : accentColor,
                    Location = new Point(6, 35),
                    Size = new Size(98, 18)
                };

                Label lblMoney = new Label
                {
                    Text = trangThai == "Đang phục vụ" ? $"{tongTien:N0} đ" : $"{row["SucChua"]} ghế",
                    Font = new Font("Segoe UI", 9f, trangThai == "Đang phục vụ" ? FontStyle.Bold : FontStyle.Regular),
                    ForeColor = trangThai == "Đang phục vụ" ? Color.FromArgb(191, 54, 12) : Color.DimGray,
                    Location = new Point(6, 60),
                    Size = new Size(98, 22)
                };

                if (trangThai != "Đang phục vụ")
                {
                    ContextMenuStrip cms = new ContextMenuStrip();
                    if (trangThai == "Trống")
                    {
                        cms.Items.Add("Đánh dấu Đã đặt (Xanh dương)", null, (s, e) => DoiTrangThaiDatBan(soBan, "Đã đặt"));
                    }
                    else if (trangThai == "Đã đặt")
                    {
                        cms.Items.Add("Hủy đặt bàn -> Về Trống (Xanh lá)", null, (s, e) => DoiTrangThaiDatBan(soBan, "Trống"));
                    }
                    card.ContextMenuStrip = cms;
                }

                EventHandler onClick = (s, e) => ChonBan(soBan, tenBan, khuVuc);
                card.Click += onClick;
                pnlStrip.Click += onClick;
                lblName.Click += onClick;
                lblSub.Click += onClick;
                lblMoney.Click += onClick;

                card.Controls.Add(lblName);
                card.Controls.Add(lblSub);
                card.Controls.Add(lblMoney);
                card.Controls.Add(pnlStrip);
                flpBanAn.Controls.Add(card);
            }

            flpBanAn.ResumeLayout();
        }

        private void DoiTrangThaiDatBan(int soBan, string trangThaiMoi)
        {
            DataProvider.ExecuteNonQuery(
                "UPDATE dbo.BanAn SET TrangThai = @TrangThai WHERE SoBan = @SoBan",
                new[] {
                    new SqlParameter("@TrangThai", trangThaiMoi),
                    new SqlParameter("@SoBan", soBan)
                });
            if (!DokkiStore.TryRefreshFromDatabase(forceNotify: true))
                LoadDanhSachBan();
        }

        private void RenderMenuCards()
        {
            flpThucDon.SuspendLayout();
            flpThucDon.Controls.Clear();

            string keyword = RemoveDiacritics(txtTimMon.Text.Trim().ToLower());
            string selectedCat = cboDanhMuc.SelectedItem?.ToString() ?? "Tất cả danh mục";

            foreach (DataRow row in _dtAllMonAn.Rows)
            {
                string danhMuc = row["DanhMuc"].ToString()!;
                string tenMon = row["TenMon"].ToString()!;
                string maMon = row["MaMon"].ToString()!;

                if (selectedCat != "Tất cả danh mục" && danhMuc != selectedCat) continue;
                if (!string.IsNullOrEmpty(keyword))
                {
                    string searchTarget = RemoveDiacritics($"{tenMon} {maMon}".ToLower());
                    if (!searchTarget.Contains(keyword)) continue;
                }

                decimal gia = Convert.ToDecimal(row["Gia"]);
                string donVi = row["DonVi"].ToString()!;
                string trangThai = row["TrangThai"].ToString()!;
                bool isOutOfStock = trangThai == "Tạm hết";

                Panel card = new Panel
                {
                    Width = 168,
                    Height = 104,
                    Margin = new Padding(5),
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = isOutOfStock ? Color.FromArgb(236, 239, 241) : Color.White,
                    Cursor = isOutOfStock ? Cursors.No : Cursors.Hand
                };

                Label lblTen = new Label
                {
                    Text = tenMon,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    ForeColor = isOutOfStock ? Color.Gray : ColorDarkHeader,
                    Location = new Point(8, 7),
                    Size = new Size(150, 42)
                };

                Label lblDonVi = new Label
                {
                    Text = donVi,
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = Color.Gray,
                    Location = new Point(8, 52),
                    Size = new Size(150, 18)
                };

                Label lblGia = new Label
                {
                    Text = isOutOfStock ? "TẠM HẾT" : $"{gia:N0} đ",
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    ForeColor = isOutOfStock ? Color.Crimson : ColorPrimary,
                    Location = new Point(8, 74),
                    Size = new Size(115, 22)
                };

                Label lblPlus = new Label
                {
                    Text = isOutOfStock ? "" : "+",
                    Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = isOutOfStock ? Color.Transparent : ColorPrimary,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(134, 71),
                    Size = new Size(24, 24)
                };

                EventHandler onFoodClick = (s, e) =>
                {
                    if (isOutOfStock)
                    {
                        MessageBox.Show($"Món \"{tenMon}\" hiện đang tạm hết hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ThemHoacCapNhatMon(maMon, 1, "");
                };

                card.Click += onFoodClick;
                lblTen.Click += onFoodClick;
                lblDonVi.Click += onFoodClick;
                lblGia.Click += onFoodClick;
                lblPlus.Click += onFoodClick;

                card.Controls.Add(lblTen);
                card.Controls.Add(lblDonVi);
                card.Controls.Add(lblGia);
                if (!isOutOfStock) card.Controls.Add(lblPlus);

                flpThucDon.Controls.Add(card);
            }

            flpThucDon.ResumeLayout();
        }
        #endregion

        #region 2. XỬ LÝ NGHIỆP VỤ GỌI MÓN, TĂNG GIẢM SỐ LƯỢNG, CHUYỂN BÀN
        private void ChonBan(int soBan, string tenBan, string khuVuc)
        {
            _currentSoBan = soBan;
            _currentTenBan = tenBan;
            lblTenBanChon.Text = $"{tenBan}  ({khuVuc})";

            LoadChiTietHoaDonCuaBan();
            LoadDanhSachBan();
        }

        private void LoadChiTietHoaDonCuaBan()
        {
            if (_currentSoBan == -1) return;

            DataSet ds = DataProvider.ExecuteDataSet(
                "EXEC dbo.sp_LayHoaDonTheoBan @SoBan",
                new[] { new SqlParameter("@SoBan", _currentSoBan) });

            dgvOrder.Rows.Clear();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow hd = ds.Tables[0].Rows[0];
                _currentMaHD = hd["MaHoaDon"].ToString()!;
                lblThongTinHD.Text = $"Mã HĐ: {_currentMaHD}  |  Giờ vào: {hd["GioVao"]}  |  Khách: {hd["TenKhach"]}";

                decimal tamTinh = Convert.ToDecimal(hd["TamTinh"]);
                decimal tienVAT = Convert.ToDecimal(hd["TienVAT"]);
                decimal tongCong = Convert.ToDecimal(hd["TongTien"]);

                lblTamTinh.Text = $"Tạm tính: {tamTinh:N0} đ";
                lblVAT.Text = $"Thuế VAT ({hd["PhanTramVAT"]}%): {tienVAT:N0} đ";
                lblTongCong.Text = $"TỔNG CỘNG: {tongCong:N0} đ";

                if (ds.Tables.Count > 1)
                {
                    foreach (DataRow item in ds.Tables[1].Rows)
                    {
                        string tenHienThi = item["TenMon"].ToString()!;
                        string ghiChu = item["GhiChu"]?.ToString() ?? "";
                        if (!string.IsNullOrWhiteSpace(ghiChu))
                            tenHienThi += $"\n  * {ghiChu}";

                        int rowIdx = dgvOrder.Rows.Add(
                            item["MaMon"],
                            tenHienThi,
                            "-",
                            item["SoLuong"],
                            "+",
                            item["ThanhTien"],
                            "✎",
                            "✕"
                        );
                        dgvOrder.Rows[rowIdx].Tag = ghiChu;
                    }
                }
            }
            else
            {
                _currentMaHD = "";
                lblThongTinHD.Text = "Bàn trống - Chọn món bên cạnh để tự động mở bàn";
                lblTamTinh.Text = "Tạm tính: 0 đ";
                lblVAT.Text = "Thuế VAT (8%): 0 đ";
                lblTongCong.Text = "TỔNG CỘNG: 0 đ";
            }
        }

        private void ThemHoacCapNhatMon(string maMon, int soLuongThayDoi, string ghiChu)
        {
            if (_currentSoBan == -1)
            {
                MessageBox.Show("Vui lòng chọn một bàn ở sơ đồ bên trái trước khi gọi món!", "Chưa chọn bàn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SqlParameter[] p = {
                new SqlParameter("@SoBan", _currentSoBan),
                new SqlParameter("@MaMon", maMon),
                new SqlParameter("@SoLuong", soLuongThayDoi),
                new SqlParameter("@GhiChu", ghiChu),
                new SqlParameter("@ThuNgan", Session.TenDangNhap)
            };

            DataProvider.ExecuteNonQuery("EXEC dbo.sp_OrderMon @SoBan, @MaMon, @SoLuong, @GhiChu, @ThuNgan", p);

            if (!DokkiStore.TryRefreshFromDatabase(forceNotify: true))
            {
                LoadChiTietHoaDonCuaBan();
                LoadDanhSachBan();
            }
        }

        private void DgvOrder_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvOrder.Columns[e.ColumnIndex].Name;
            string maMon = dgvOrder.Rows[e.RowIndex].Cells["MaMon"].Value.ToString()!;
            int soLuongHienTai = Convert.ToInt32(dgvOrder.Rows[e.RowIndex].Cells["SoLuong"].Value);
            string tenMon = dgvOrder.Rows[e.RowIndex].Cells["TenMon"].Value.ToString()!.Split('\n')[0];
            string ghiChuHienTai = dgvOrder.Rows[e.RowIndex].Tag?.ToString() ?? "";

            if (colName == "BtnCong")
            {
                ThemHoacCapNhatMon(maMon, 1, ghiChuHienTai);
            }
            else if (colName == "BtnTru")
            {
                if (soLuongHienTai <= 1)
                {
                    XoaMonKhoiHoaDon(maMon);
                }
                else
                {
                    ThemHoacCapNhatMon(maMon, -1, ghiChuHienTai);
                }
            }
            else if (colName == "BtnNote")
            {
                using (FormGhiChuNhanh frmNote = new FormGhiChuNhanh(tenMon, ghiChuHienTai))
                {
                    if (frmNote.ShowDialog() == DialogResult.OK)
                    {
                        ThemHoacCapNhatMon(maMon, 0, frmNote.GhiChuKetQua);
                    }
                }
            }
            else if (colName == "BtnXoa")
            {
                if (MessageBox.Show($"Xóa món \"{tenMon}\" khỏi {_currentTenBan}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    XoaMonKhoiHoaDon(maMon);
                }
            }
        }

        private void XoaMonKhoiHoaDon(string maMon)
        {
            if (string.IsNullOrEmpty(_currentMaHD)) return;

            DataProvider.ExecuteNonQuery(
                "DELETE FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD AND MaMon = @MaMon",
                new[] {
                    new SqlParameter("@MaHD", _currentMaHD),
                    new SqlParameter("@MaMon", maMon)
                });

            // Cập nhật lại tổng tiền hoặc giải phóng bàn nếu hết món
            DataTable dtCount = DataProvider.ExecuteQuery(
                "SELECT COUNT(*) AS SL FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD",
                new[] { new SqlParameter("@MaHD", _currentMaHD) });

            int conLai = Convert.ToInt32(dtCount.Rows[0]["SL"]);
            if (conLai == 0)
            {
                DataProvider.ExecuteNonQuery("DELETE FROM dbo.HoaDon WHERE MaHoaDon = @MaHD", new[] { new SqlParameter("@MaHD", _currentMaHD) });
                DataProvider.ExecuteNonQuery("UPDATE dbo.BanAn SET TrangThai = N'Trống' WHERE SoBan = @SoBan", new[] { new SqlParameter("@SoBan", _currentSoBan) });
            }
            else
            {
                string sqlRecalc = @"
                    UPDATE dbo.HoaDon
                    SET TamTinh = (SELECT ISNULL(SUM(ThanhTien), 0) FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD),
                        TienVAT = ROUND((SELECT ISNULL(SUM(ThanhTien), 0) FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD) * PhanTramVAT / 100, 0),
                        TongTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD) + ROUND((SELECT ISNULL(SUM(ThanhTien), 0) FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD) * PhanTramVAT / 100, 0)
                    WHERE MaHoaDon = @MaHD";
                DataProvider.ExecuteNonQuery(sqlRecalc, new[] { new SqlParameter("@MaHD", _currentMaHD) });
            }

            if (!DokkiStore.TryRefreshFromDatabase(forceNotify: true))
            {
                LoadChiTietHoaDonCuaBan();
                LoadDanhSachBan();
            }
        }

        private void BtnBaoBep_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentMaHD) || dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có món nào để gửi xuống bếp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            MessageBox.Show($"Đã lưu phiếu gọi món và gửi lệnh xuống bếp cho {_currentTenBan} ({_currentMaHD})!", "Báo bếp thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnThanhToan_Click(object? sender, EventArgs e)
        {
            if (_currentSoBan == -1 || string.IsNullOrEmpty(_currentMaHD) || dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn bàn đang phục vụ có món ăn để thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (FormThanhToan frmTT = new FormThanhToan(_currentSoBan, _currentTenBan, _currentMaHD))
            {
                if (frmTT.ShowDialog() == DialogResult.OK)
                {
                    LoadChiTietHoaDonCuaBan();
                    LoadDanhSachBan();
                }
            }
        }

        private void BtnChuyenBan_Click(object? sender, EventArgs e)
        {
            if (_currentSoBan == -1 || string.IsNullOrEmpty(_currentMaHD))
            {
                MessageBox.Show("Vui lòng chọn một bàn đang phục vụ cần chuyển!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable dtBanTrong = DataProvider.ExecuteQuery("SELECT SoBan, TenBan + ' (' + KhuVuc + ')' AS HienThi FROM dbo.BanAn WHERE TrangThai = N'Trống' ORDER BY SoBan");
            if (dtBanTrong.Rows.Count == 0)
            {
                MessageBox.Show("Hiện không còn bàn trống nào để chuyển!", "Hết bàn trống", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Form dlg = new Form { Text = $"Chuyển từ {_currentTenBan}", Size = new Size(340, 175), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false })
            {
                Label lbl = new Label { Text = "Chọn bàn trống muốn chuyển đến:", Location = new Point(16, 16), AutoSize = true };
                ComboBox cboTarget = new ComboBox { Location = new Point(16, 42), Width = 290, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = dtBanTrong, DisplayMember = "HienThi", ValueMember = "SoBan" };
                Button btnOk = new Button { Text = "Xác nhận chuyển", Location = new Point(186, 86), Size = new Size(120, 34), BackColor = ColorPrimary, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, DialogResult = DialogResult.OK };
                dlg.Controls.AddRange(new Control[] { lbl, cboTarget, btnOk });

                if (dlg.ShowDialog() == DialogResult.OK && cboTarget.SelectedValue != null)
                {
                    int banMoi = Convert.ToInt32(cboTarget.SelectedValue);
                    string tenBanMoi = dtBanTrong.Rows[cboTarget.SelectedIndex]["HienThi"].ToString()!.Split('(')[0].Trim();

                    DataProvider.ExecuteNonQuery("UPDATE dbo.HoaDon SET SoBan = @BanMoi WHERE MaHoaDon = @MaHD", new[] { new SqlParameter("@BanMoi", banMoi), new SqlParameter("@MaHD", _currentMaHD) });
                    DataProvider.ExecuteNonQuery("UPDATE dbo.BanAn SET TrangThai = N'Trống' WHERE SoBan = @BanCu", new[] { new SqlParameter("@BanCu", _currentSoBan) });
                    DataProvider.ExecuteNonQuery("UPDATE dbo.BanAn SET TrangThai = N'Đang phục vụ' WHERE SoBan = @BanMoi", new[] { new SqlParameter("@BanMoi", banMoi) });

                    ChonBan(banMoi, tenBanMoi, "");
                    DokkiStore.TryRefreshFromDatabase(forceNotify: true);
                    MessageBox.Show($"Đã chuyển thành công sang {tenBanMoi}!", "Chuyển bàn", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        #endregion

        #region 3. HÀM HỖ TRỢ TÌM KIẾM KHÔNG DẤU & CHỐNG NHẤP NHÁY
        private static void EnableDoubleBuffer(Control ctrl)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, ctrl, new object[] { true });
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
        #endregion
    }
}