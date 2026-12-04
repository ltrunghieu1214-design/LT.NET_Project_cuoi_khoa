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
        private readonly Color ColorPrimary = Color.FromArgb(230, 81, 0);
        private readonly Color ColorDarkHeader = Color.FromArgb(38, 50, 56);
        private readonly Color ColorSuccess = Color.FromArgb(46, 125, 50);
        private readonly Color ColorBgLight = Color.FromArgb(245, 247, 250);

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

        private DataGridView dgvChiTiet = null!;
        private TextBox txtTenKhach = null!;
        private ComboBox cboGiamGia = null!;
        private Label lblValTamTinh = null!;
        private Label lblValGiamGia = null!;
        private Label lblValVAT = null!;
        private Label lblValTongCong = null!;
        private TextBox txtKhachDua = null!;
        private Label lblValTienThua = null!;
        private Panel pnlTienMat = null!;
        private Panel pnlChuyenKhoan = null!;
        private Button btnPTTT_TienMat = null!;
        private Button btnPTTT_ChuyenKhoan = null!;
        private Button btnPTTT_The = null!;

        public FormThanhToan(int soBan, string tenBan, string maHD)
        {
            _soBan = soBan;
            _tenBan = tenBan;
            _maHD = maHD;

            SetupUI();
            LoadDuLieuHoaDon();
        }

        private void SetupUI()
        {
            this.Text = $"THANH TOÁN HÓA ĐƠN - {_tenBan.ToUpper()} ({_maHD})";
            this.Size = new Size(940, 640);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = ColorBgLight;
            this.Font = new Font("Segoe UI", 9.5f);

            // Header trên cùng
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = ColorDarkHeader, Padding = new Padding(16, 0, 16, 0) };
            Label lblHeader = new Label
            {
                Text = $"THANH TOÁN & IN HÓA ĐƠN   |   {_tenBan.ToUpper()}   |   MÃ HĐ: {_maHD}",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Label lblThuNgan = new Label
            {
                Text = $"Thu ngân: {Session.HoTen}",
                ForeColor = Color.LightGray,
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight
            };
            pnlTop.Controls.Add(lblHeader);
            pnlTop.Controls.Add(lblThuNgan);

            // Chia 2 cột: Trái (Danh sách món) - Phải (Tính tiền & Thanh toán)
            TableLayoutPanel tlpBody = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            tlpBody.Controls.Add(BuildLeftPanel(), 0, 0);
            tlpBody.Controls.Add(BuildRightPanel(), 1, 0);

            this.Controls.Add(tlpBody);
            this.Controls.Add(pnlTop);
        }

        private Panel BuildLeftPanel()
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(12) };

            Label lblTitle = new Label
            {
                Text = "CHI TIẾT MÓN ĐÃ GỌI",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = ColorDarkHeader,
                Dock = DockStyle.Top,
                Height = 28
            };

            dgvChiTiet = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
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
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuong", HeaderText = "SL", FillWeight = 14, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "DonGia", HeaderText = "Đơn giá", FillWeight = 19, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" } });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThanhTien", HeaderText = "T.Tiền", FillWeight = 19, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0", Font = new Font("Segoe UI", 9f, FontStyle.Bold) } });

            Panel pnlBottomLeft = new Panel { Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(0, 8, 0, 0) };
            Button btnXemBill = new Button
            {
                Text = "🖨 XEM TRƯỚC BILL IN NHIỆT (K80)",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(55, 71, 79),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnXemBill.FlatAppearance.BorderSize = 0;
            btnXemBill.Click += (s, e) => HienThiXemTruocHoaDon();
            pnlBottomLeft.Controls.Add(btnXemBill);

            pnl.Controls.Add(dgvChiTiet);
            pnl.Controls.Add(pnlBottomLeft);
            pnl.Controls.Add(lblTitle);
            return pnl;
        }

        private Panel BuildRightPanel()
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(14) };

            // 1. Thông tin khách & Khuyến mãi
            Panel pnlCustomer = new Panel { Dock = DockStyle.Top, Height = 76 };

            Label lblKhach = new Label { Text = "Tên khách hàng:", Location = new Point(0, 4), Size = new Size(120, 24) };
            txtTenKhach = new TextBox { Location = new Point(125, 2), Size = new Size(325, 26), Text = "Khách lẻ" };

            Label lblKM = new Label { Text = "Ưu đãi / Giảm giá:", Location = new Point(0, 40), Size = new Size(120, 24) };
            cboGiamGia = new ComboBox { Location = new Point(125, 38), Size = new Size(325, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cboGiamGia.Items.AddRange(new object[]
            {
                "Không giảm giá (0%)",
                "Thành viên Dokki (Giảm 5%)",
                "Khách hàng VIP (Giảm 10%)",
                "Voucher đối tác (Giảm 15%)",
                "Ưu đãi đặc biệt (Giảm 20%)"
            });
            cboGiamGia.SelectedIndex = 0;
            cboGiamGia.SelectedIndexChanged += (s, e) => TinhToanTien();

            pnlCustomer.Controls.Add(lblKhach);
            pnlCustomer.Controls.Add(txtTenKhach);
            pnlCustomer.Controls.Add(lblKM);
            pnlCustomer.Controls.Add(cboGiamGia);

            // 2. Bảng tổng hợp số tiền
            Panel pnlSummary = new Panel
            {
                Dock = DockStyle.Top,
                Height = 132,
                BackColor = Color.FromArgb(255, 248, 225),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(12, 8, 12, 8)
            };

            lblValTamTinh = AddSummaryRow(pnlSummary, "Tạm tính tiền món:", "0 đ", 8, false);
            lblValGiamGia = AddSummaryRow(pnlSummary, "Giảm giá ưu đãi:", "- 0 đ", 34, false);
            lblValVAT = AddSummaryRow(pnlSummary, "Thuế VAT (8%):", "0 đ", 60, false);
            lblValTongCong = AddSummaryRow(pnlSummary, "KHÁCH CẦN TRẢ:", "0 đ", 90, true);

            // 3. Phương thức thanh toán
            Panel pnlMethod = new Panel { Dock = DockStyle.Top, Height = 68, Padding = new Padding(0, 10, 0, 6) };
            Label lblMethod = new Label { Text = "Phương thức thanh toán:", Dock = DockStyle.Top, Height = 20, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };

            TableLayoutPanel tlpPTTT = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 34, ColumnCount = 3 };
            tlpPTTT.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            tlpPTTT.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3f));
            tlpPTTT.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.4f));

            btnPTTT_TienMat = CreateMethodButton("💵 Tiền mặt", true);
            btnPTTT_ChuyenKhoan = CreateMethodButton("🏦 Chuyển khoản / QR", false);
            btnPTTT_The = CreateMethodButton("💳 Quẹt thẻ", false);

            btnPTTT_TienMat.Click += (s, e) => ChonPhuongThuc("Tiền mặt");
            btnPTTT_ChuyenKhoan.Click += (s, e) => ChonPhuongThuc("Chuyển khoản QR");
            btnPTTT_The.Click += (s, e) => ChonPhuongThuc("Thẻ ngân hàng");

            tlpPTTT.Controls.Add(btnPTTT_TienMat, 0, 0);
            tlpPTTT.Controls.Add(btnPTTT_ChuyenKhoan, 1, 0);
            tlpPTTT.Controls.Add(btnPTTT_The, 2, 0);

            pnlMethod.Controls.Add(lblMethod);
            pnlMethod.Controls.Add(tlpPTTT);

            // 4. Khu vực nhập tiền khách đưa (hoặc thông tin chuyển khoản)
            Panel pnlInputContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 4, 0, 4) };

            pnlTienMat = new Panel { Dock = DockStyle.Fill };
            Label lblKhachDua = new Label { Text = "Tiền khách đưa (VNĐ):", Location = new Point(0, 8), Size = new Size(145, 28), Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            txtKhachDua = new TextBox
            {
                Location = new Point(150, 5),
                Size = new Size(300, 32),
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                TextAlign = HorizontalAlignment.Right,
                ForeColor = ColorDarkHeader
            };
            txtKhachDua.TextChanged += TxtKhachDua_TextChanged;
            txtKhachDua.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
            };

            // Các nút gợi ý mệnh giá nhanh
            FlowLayoutPanel flpQuickCash = new FlowLayoutPanel { Location = new Point(0, 44), Size = new Size(455, 36) };
            Button btnDuTien = new Button
            {
                Text = "Đủ tiền",
                Size = new Size(80, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(232, 245, 233),
                ForeColor = ColorSuccess,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDuTien.Click += (s, e) => { txtKhachDua.Text = ((long)_tongPhaiTra).ToString(); };
            flpQuickCash.Controls.Add(btnDuTien);

            long[] denominations = { 200000, 500000, 1000000, 1500000, 2000000 };
            foreach (long amount in denominations)
            {
                Button btnCash = new Button
                {
                    Text = $"{amount / 1000:N0}k",
                    Size = new Size(68, 30),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(236, 239, 241),
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnCash.Click += (s, e) => { txtKhachDua.Text = amount.ToString(); };
                flpQuickCash.Controls.Add(btnCash);
            }

            Label lblTienThuaTitle = new Label
            {
                Text = "Tiền thừa trả khách:",
                Location = new Point(0, 90),
                Size = new Size(165, 30),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
            };
            lblValTienThua = new Label
            {
                Text = "0 đ",
                Location = new Point(170, 88),
                Size = new Size(280, 32),
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = ColorSuccess,
                TextAlign = ContentAlignment.MiddleRight
            };

            pnlTienMat.Controls.Add(lblKhachDua);
            pnlTienMat.Controls.Add(txtKhachDua);
            pnlTienMat.Controls.Add(flpQuickCash);
            pnlTienMat.Controls.Add(lblTienThuaTitle);
            pnlTienMat.Controls.Add(lblValTienThua);

            pnlChuyenKhoan = new Panel
            {
                Dock = DockStyle.Fill,
                Visible = false,
                BackColor = Color.FromArgb(227, 242, 253),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(12)
            };
            Label lblQRInfo = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(13, 71, 161),
                Text = $"THANH TOÁN CHUYỂN KHOẢN / QUẸT THẺ\n\nNgân hàng: VIETCOMBANK - STK: 9988776655\nChủ TK: DOKKI BUFFET VIETNAM\nNội dung CK: TT {_maHD} {_tenBan}"
            };
            pnlChuyenKhoan.Controls.Add(lblQRInfo);

            pnlInputContainer.Controls.Add(pnlTienMat);
            pnlInputContainer.Controls.Add(pnlChuyenKhoan);

            // 5. Nút xác nhận dưới cùng
            Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(0, 6, 0, 0) };
            Button btnHuy = new Button
            {
                Text = "Hủy",
                Dock = DockStyle.Left,
                Width = 100,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(236, 239, 241),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnHuy.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            Button btnXacNhan = new Button
            {
                Text = "✔ XÁC NHẬN THANH TOÁN & ĐÓNG BÀN",
                Dock = DockStyle.Right,
                Width = 340,
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorPrimary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.Click += BtnXacNhan_Click;

            pnlBottom.Controls.Add(btnHuy);
            pnlBottom.Controls.Add(btnXacNhan);

            pnl.Controls.Add(pnlInputContainer);
            pnl.Controls.Add(pnlMethod);
            pnl.Controls.Add(pnlSummary);
            pnl.Controls.Add(pnlCustomer);
            pnl.Controls.Add(pnlBottom);

            return pnl;
        }

        private Label AddSummaryRow(Panel parent, string title, string initialVal, int top, bool isTotal)
        {
            Label lblLeft = new Label
            {
                Text = title,
                Location = new Point(12, top),
                Size = new Size(190, isTotal ? 30 : 22),
                Font = isTotal ? new Font("Segoe UI", 11.5f, FontStyle.Bold) : new Font("Segoe UI", 9.5f),
                ForeColor = isTotal ? ColorDarkHeader : Color.FromArgb(66, 66, 66)
            };
            Label lblRight = new Label
            {
                Text = initialVal,
                Location = new Point(205, top - (isTotal ? 2 : 0)),
                Size = new Size(230, isTotal ? 32 : 22),
                Font = isTotal ? new Font("Segoe UI", 14f, FontStyle.Bold) : new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = isTotal ? ColorPrimary : ColorDarkHeader,
                TextAlign = ContentAlignment.MiddleRight
            };
            parent.Controls.Add(lblLeft);
            parent.Controls.Add(lblRight);
            return lblRight;
        }

        private Button CreateMethodButton(string text, bool isSelected)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(2, 0, 2, 0),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                BackColor = isSelected ? ColorDarkHeader : Color.FromArgb(236, 239, 241),
                ForeColor = isSelected ? Color.White : ColorDarkHeader
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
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

            // Kiểm tra linh hoạt các cột có trong bảng HoaDon để cập nhật an toàn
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

            // Giải phóng bàn về trạng thái Trống
            DataProvider.ExecuteNonQuery(
                "UPDATE dbo.BanAn SET TrangThai = N'Trống' WHERE SoBan = @SoBan",
                new[] { new SqlParameter("@SoBan", _soBan) });

            // Ghi nhật ký hoạt động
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