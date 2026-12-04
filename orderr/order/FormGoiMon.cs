using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace order
{
    public partial class FormGoiMon : Form
    {
        private readonly Color ColorPrimary = Color.FromArgb(230, 81, 0);
        private readonly Color ColorBgMain = Color.FromArgb(244, 246, 249);
        private readonly Color ColorDarkHeader = Color.FromArgb(38, 50, 56);

        // 3 bộ màu riêng biệt cho 3 trạng thái bàn
        private readonly Color ColorEmptyBg = Color.FromArgb(232, 245, 233); // Xanh lá nhạt
        private readonly Color ColorEmptyAccent = Color.FromArgb(46, 125, 50);   // Xanh lá đậm

        private readonly Color ColorServingBg = Color.FromArgb(255, 224, 178); // Cam nhạt
        private readonly Color ColorServingAccent = Color.FromArgb(230, 81, 0);    // Cam đậm

        private readonly Color ColorBookedBg = Color.FromArgb(227, 242, 253); // Xanh dương nhạt
        private readonly Color ColorBookedAccent = Color.FromArgb(21, 101, 192);  // Xanh dương đậm

        private FlowLayoutPanel flpBanAn = null!;
        private FlowLayoutPanel flpThucDon = null!;
        private ComboBox cboKhuVuc = null!;
        private ComboBox cboTrangThaiBan = null!;
        private ComboBox cboDanhMuc = null!;
        private TextBox txtTimMon = null!;
        private DataGridView dgvOrder = null!;

        private Label lblTenBanChon = null!;
        private Label lblThongTinHD = null!;
        private Label lblTamTinh = null!;
        private Label lblVAT = null!;
        private Label lblTongCong = null!;

        private int _currentSoBan = -1;
        private string _currentTenBan = "";
        private string _currentMaHD = "";
        private DataTable _dtAllMonAn = new DataTable();

        public FormGoiMon()
        {
            InitializeComponent();
            SetupPOSLayout();
            this.Load += FormGoiMon_Load;
        }

        private void FormGoiMon_Load(object? sender, EventArgs e)
        {
            LoadDanhMuc();
            LoadDanhSachMonAn();
            LoadDanhSachBan();
        }

        #region 1. DỰNG GIAO DIỆN 3 PHÂN KHU CHUẨN POS (28% - 42% - 30%)
        private void SetupPOSLayout()
        {
            this.Text = "DOKKI BUFFET - HỆ THỐNG GỌI MÓN & QUẢN LÝ BÀN (POS)";
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1280, 720);
            this.BackColor = ColorBgMain;
            this.Font = new Font("Segoe UI", 9.5f);
            this.DoubleBuffered = true;

            Panel pnlTopBar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = ColorDarkHeader, Padding = new Padding(15, 0, 15, 0) };
            Label lblBrand = new Label
            {
                Text = "DOKKI POS  |  GỌI MÓN TẠI BÀN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Dock = DockStyle.Left,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            Button btnXemHoaDon = new Button
            {
                Text = "📋 HÓA ĐƠN & DOANH THU",
                Dock = DockStyle.Right,
                Width = 210,
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorPrimary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(10, 6, 0, 6)
            };
            btnXemHoaDon.FlatAppearance.BorderSize = 0;
            btnXemHoaDon.Click += (s, e) =>
            {
                using (FormHoaDon frmHD = new FormHoaDon())
                {
                    frmHD.ShowDialog();
                }
            };

            Label lblUser = new Label
            {
                Text = $"Thu ngân: {Session.HoTen} ({Session.ChucVu})   |   {DateTime.Now:dd/MM/yyyy}    ",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 9.5f),
                Dock = DockStyle.Right,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleRight
            };
            pnlTopBar.Controls.Add(lblBrand);
            pnlTopBar.Controls.Add(lblUser);
            pnlTopBar.Controls.Add(btnXemHoaDon);
            pnlTopBar.Controls.Add(lblBrand);
            pnlTopBar.Controls.Add(lblUser);

            TableLayoutPanel tlpMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(8)
            };
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28f));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            tlpMain.Controls.Add(BuildLeftTablePanel(), 0, 0);
            tlpMain.Controls.Add(BuildCenterMenuPanel(), 1, 0);
            tlpMain.Controls.Add(BuildRightOrderPanel(), 2, 0);

            this.Controls.Add(tlpMain);
            this.Controls.Add(pnlTopBar);
        }

        private Panel BuildLeftTablePanel()
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(10) };

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 75 };
            Label lblTitle = new Label { Text = "1. SƠ ĐỒ BÀN ĂN (Chuột phải bàn để đặt trước)", Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = ColorDarkHeader, Dock = DockStyle.Top, Height = 26 };

            TableLayoutPanel tlpFilter = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 38, ColumnCount = 2 };
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

            cboKhuVuc = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cboKhuVuc.Items.AddRange(new object[] { "Tất cả khu vực", "Khu vực Tầng 1", "Khu vực Tầng 2" });
            cboKhuVuc.SelectedIndex = 0;
            cboKhuVuc.SelectedIndexChanged += (s, e) => LoadDanhSachBan();

            cboTrangThaiBan = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThaiBan.Items.AddRange(new object[] { "Tất cả trạng thái", "Trống", "Đang phục vụ", "Đã đặt" });
            cboTrangThaiBan.SelectedIndex = 0;
            cboTrangThaiBan.SelectedIndexChanged += (s, e) => LoadDanhSachBan();

            tlpFilter.Controls.Add(cboKhuVuc, 0, 0);
            tlpFilter.Controls.Add(cboTrangThaiBan, 1, 0);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(tlpFilter);

            flpBanAn = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(250, 250, 250), Padding = new Padding(4) };
            EnableDoubleBuffer(flpBanAn);

            Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 46, Padding = new Padding(0, 6, 0, 0) };
            Button btnChuyenBan = new Button
            {
                Text = "⇄ Chuyển bàn",
                Dock = DockStyle.Left,
                Width = 108,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(236, 239, 241),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnChuyenBan.Click += BtnChuyenBan_Click;

            // Tách 3 nhãn chú thích màu riêng biệt
            FlowLayoutPanel flpLegend = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                Padding = new Padding(0, 9, 0, 0)
            };
            flpLegend.Controls.Add(CreateLegendItem("■ Trống", ColorEmptyAccent));
            flpLegend.Controls.Add(CreateLegendItem("■ Đang ăn", ColorServingAccent));
            flpLegend.Controls.Add(CreateLegendItem("■ Đã đặt", ColorBookedAccent));

            pnlBottom.Controls.Add(btnChuyenBan);
            pnlBottom.Controls.Add(flpLegend);

            pnl.Controls.Add(flpBanAn);
            pnl.Controls.Add(pnlBottom);
            pnl.Controls.Add(pnlHeader);
            return pnl;
        }

        private Label CreateLegendItem(string text, Color color)
        {
            return new Label
            {
                Text = text,
                ForeColor = color,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(4, 0, 2, 0)
            };
        }

        private Panel BuildCenterMenuPanel()
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(10) };

            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 75 };
            Label lblTitle = new Label { Text = "2. THỰC ĐƠN GỌI NHANH (Bấm thẻ để thêm)", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = ColorDarkHeader, Dock = DockStyle.Top, Height = 26 };

            TableLayoutPanel tlpSearch = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 38, ColumnCount = 2 };
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
            tlpSearch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));

            txtTimMon = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10f), PlaceholderText = "🔍 Tìm tên món (vd: ba chi, tok...)" };
            txtTimMon.TextChanged += (s, e) => RenderMenuCards();

            cboDanhMuc = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5f) };
            cboDanhMuc.SelectedIndexChanged += (s, e) => RenderMenuCards();

            tlpSearch.Controls.Add(txtTimMon, 0, 0);
            tlpSearch.Controls.Add(cboDanhMuc, 1, 0);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(tlpSearch);

            flpThucDon = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(250, 250, 250), Padding = new Padding(4) };
            EnableDoubleBuffer(flpThucDon);

            pnl.Controls.Add(flpThucDon);
            pnl.Controls.Add(pnlHeader);
            return pnl;
        }

        private Panel BuildRightOrderPanel()
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(10) };

            Panel pnlOrderHeader = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = ColorPrimary, Padding = new Padding(10, 6, 10, 6) };
            lblTenBanChon = new Label
            {
                Text = "CHƯA CHỌN BÀN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 26
            };
            lblThongTinHD = new Label
            {
                Text = "Bấm vào một bàn bên trái để bắt đầu gọi món",
                ForeColor = Color.FromArgb(255, 235, 238),
                Font = new Font("Segoe UI", 9f),
                Dock = DockStyle.Bottom,
                Height = 22
            };
            pnlOrderHeader.Controls.Add(lblTenBanChon);
            pnlOrderHeader.Controls.Add(lblThongTinHD);

            dgvOrder = new DataGridView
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
                RowTemplate = { Height = 36 },
                ColumnHeadersHeight = 34
            };
            dgvOrder.EnableHeadersVisualStyles = false;
            dgvOrder.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(236, 239, 241);
            dgvOrder.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvOrder.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 243, 224);
            dgvOrder.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvOrder.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaMon", Visible = false });
            dgvOrder.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenMon", HeaderText = "Tên món", FillWeight = 42 });
            dgvOrder.Columns.Add(new DataGridViewButtonColumn { Name = "BtnTru", HeaderText = "", Text = "-", UseColumnTextForButtonValue = true, Width = 28, AutoSizeMode = DataGridViewAutoSizeColumnMode.None });
            dgvOrder.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoLuong", HeaderText = "SL", Width = 34, AutoSizeMode = DataGridViewAutoSizeColumnMode.None, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) } });
            dgvOrder.Columns.Add(new DataGridViewButtonColumn { Name = "BtnCong", HeaderText = "", Text = "+", UseColumnTextForButtonValue = true, Width = 28, AutoSizeMode = DataGridViewAutoSizeColumnMode.None });
            dgvOrder.Columns.Add(new DataGridViewTextBoxColumn { Name = "ThanhTien", HeaderText = "T.Tiền", FillWeight = 24, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N0" } });
            dgvOrder.Columns.Add(new DataGridViewButtonColumn { Name = "BtnNote", HeaderText = "", Text = "✎", UseColumnTextForButtonValue = true, Width = 30, AutoSizeMode = DataGridViewAutoSizeColumnMode.None });
            dgvOrder.Columns.Add(new DataGridViewButtonColumn { Name = "BtnXoa", HeaderText = "", Text = "✕", UseColumnTextForButtonValue = true, Width = 30, AutoSizeMode = DataGridViewAutoSizeColumnMode.None });

            dgvOrder.CellContentClick += DgvOrder_CellContentClick;

            Panel pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 148, Padding = new Padding(0, 8, 0, 0) };

            lblTamTinh = new Label { Text = "Tạm tính: 0 đ", Dock = DockStyle.Top, Height = 22, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9.5f) };
            lblVAT = new Label { Text = "Thuế VAT (8%): 0 đ", Dock = DockStyle.Top, Height = 22, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.DimGray, Font = new Font("Segoe UI", 9f) };
            lblTongCong = new Label { Text = "TỔNG CỘNG: 0 đ", Dock = DockStyle.Top, Height = 34, TextAlign = ContentAlignment.MiddleRight, ForeColor = ColorPrimary, Font = new Font("Segoe UI", 13f, FontStyle.Bold) };

            TableLayoutPanel tlpButtons = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 48, ColumnCount = 2 };
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));

            Button btnBaoBep = new Button
            {
                Text = "LƯU / BÁO BẾP",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 137, 123),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 4, 0)
            };
            btnBaoBep.FlatAppearance.BorderSize = 0;
            btnBaoBep.Click += BtnBaoBep_Click;

            Button btnThanhToan = new Button
            {
                Text = "THANH TOÁN",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorPrimary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(4, 0, 0, 0)
            };
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.Click += BtnThanhToan_Click;

            tlpButtons.Controls.Add(btnBaoBep, 0, 0);
            tlpButtons.Controls.Add(btnThanhToan, 1, 0);

            pnlFooter.Controls.Add(tlpButtons);
            pnlFooter.Controls.Add(lblTongCong);
            pnlFooter.Controls.Add(lblVAT);
            pnlFooter.Controls.Add(lblTamTinh);

            pnl.Controls.Add(dgvOrder);
            pnl.Controls.Add(pnlFooter);
            pnl.Controls.Add(pnlOrderHeader);
            return pnl;
        }
        #endregion

        #region 2. LOAD DỮ LIỆU BÀN ĂN & THỰC ĐƠN TỪ SQL
        private void LoadDanhMuc()
        {
            DataTable dt = DataProvider.ExecuteQuery("SELECT TenDanhMuc FROM dbo.DanhMuc WHERE TrangThai = N'Đang phục vụ'");
            cboDanhMuc.Items.Clear();
            cboDanhMuc.Items.Add("Tất cả danh mục");
            foreach (DataRow row in dt.Rows)
            {
                cboDanhMuc.Items.Add(row["TenDanhMuc"].ToString()!);
            }
            cboDanhMuc.SelectedIndex = 0;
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

                // Gán màu theo đúng 3 trạng thái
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

                // Viền đậm bao quanh bàn đang được chọn mà không làm mất màu trạng thái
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

                // Thanh màu nhận diện trạng thái trên đầu thẻ bàn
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

                // Chuột phải để chuyển nhanh trạng thái Trống <-> Đã đặt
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

        #region 3. XỬ LÝ NGHIỆP VỤ GỌI MÓN, TĂNG GIẢM SỐ LƯỢNG, CHUYỂN BÀN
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
                new SqlParameter("@MaNV", Session.MaNV),
                new SqlParameter("@ThuNgan", Session.HoTen)
            };

            DataProvider.ExecuteNonQuery("EXEC dbo.sp_OrderMon @SoBan, @MaMon, @SoLuong, @GhiChu, @MaNV, @ThuNgan", p);

            LoadChiTietHoaDonCuaBan();
            LoadDanhSachBan();
        }

        private void DgvOrder_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvOrder.Columns[e.ColumnIndex].Name;
            string maMon = dgvOrder.Rows[e.RowIndex].Cells["MaMon"].Value.ToString()!;
            int soLuongHienTai = Convert.ToInt32(dgvOrder.Rows[e.RowIndex].Cells["SoLuong"].Value);
            string tenMon = dgvOrder.Rows[e.RowIndex].Cells["TenMon"].Value.ToString()!.Split('\n')[0];

            if (colName == "BtnCong")
            {
                ThemHoacCapNhatMon(maMon, 1, "");
            }
            else if (colName == "BtnTru")
            {
                if (soLuongHienTai <= 1)
                    XoaMonKhoiHoaDon(maMon);
                else
                    ThemHoacCapNhatMon(maMon, -1, "");
            }
            else if (colName == "BtnXoa")
            {
                XoaMonKhoiHoaDon(maMon);
            }
            else if (colName == "BtnNote")
            {
                string ghiChuCu = dgvOrder.Rows[e.RowIndex].Tag?.ToString() ?? "";
                using (FormGhiChuNhanh frm = new FormGhiChuNhanh(tenMon, ghiChuCu))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        DataProvider.ExecuteNonQuery(
                            "UPDATE dbo.HoaDonChiTiet SET GhiChu = @GhiChu WHERE MaHoaDon = @MaHD AND MaMon = @MaMon",
                            new[] {
                                new SqlParameter("@GhiChu", frm.GhiChuKetQua),
                                new SqlParameter("@MaHD", _currentMaHD),
                                new SqlParameter("@MaMon", maMon)
                            });
                        LoadChiTietHoaDonCuaBan();
                    }
                }
            }
        }

        private void XoaMonKhoiHoaDon(string maMon)
        {
            if (_currentSoBan == -1 || string.IsNullOrEmpty(_currentMaHD)) return;

            DataProvider.ExecuteNonQuery(
                "DELETE FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD AND MaMon = @MaMon",
                new[] {
                    new SqlParameter("@MaHD", _currentMaHD),
                    new SqlParameter("@MaMon", maMon)
                });

            DataTable dtCount = DataProvider.ExecuteQuery(
                "SELECT COUNT(*) FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD",
                new[] { new SqlParameter("@MaHD", _currentMaHD) });

            int soMonConLai = Convert.ToInt32(dtCount.Rows[0][0]);

            if (soMonConLai == 0)
            {
                DataProvider.ExecuteNonQuery(
                    "DELETE FROM dbo.HoaDon WHERE MaHoaDon = @MaHD",
                    new[] { new SqlParameter("@MaHD", _currentMaHD) });

                DataProvider.ExecuteNonQuery(
                    "UPDATE dbo.BanAn SET TrangThai = N'Trống' WHERE SoBan = @SoBan",
                    new[] { new SqlParameter("@SoBan", _currentSoBan) });
            }
            else
            {
                string sqlUpdateHD = @"
                    UPDATE dbo.HoaDon
                    SET TamTinh  = (SELECT ISNULL(SUM(ThanhTien), 0) FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD),
                        TienVAT  = ROUND((SELECT ISNULL(SUM(ThanhTien), 0) FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD) * PhanTramVAT / 100.0, 0),
                        TongTien = (SELECT ISNULL(SUM(ThanhTien), 0) FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD)
                                 + ROUND((SELECT ISNULL(SUM(ThanhTien), 0) FROM dbo.HoaDonChiTiet WHERE MaHoaDon = @MaHD) * PhanTramVAT / 100.0, 0)
                    WHERE MaHoaDon = @MaHD";

                DataProvider.ExecuteNonQuery(sqlUpdateHD, new[] { new SqlParameter("@MaHD", _currentMaHD) });
            }

            LoadChiTietHoaDonCuaBan();
            LoadDanhSachBan();
        }
        private void BtnChuyenBan_Click(object? sender, EventArgs e)
        {
            if (_currentSoBan == -1 || string.IsNullOrEmpty(_currentMaHD))
            {
                MessageBox.Show("Vui lòng chọn một bàn đang có khách để chuyển!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable dtBanTrong = DataProvider.ExecuteQuery("SELECT SoBan, TenBan + ' (' + KhuVuc + ')' AS HienThi FROM dbo.BanAn WHERE TrangThai = N'Trống' ORDER BY SoBan");
            if (dtBanTrong.Rows.Count == 0)
            {
                MessageBox.Show("Hiện không còn bàn trống nào để chuyển!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form frmChon = new Form
            {
                Text = $"Chuyển từ {_currentTenBan} sang bàn mới",
                Size = new Size(340, 170),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };
            ComboBox cboBanMoi = new ComboBox
            {
                DataSource = dtBanTrong,
                DisplayMember = "HienThi",
                ValueMember = "SoBan",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(20, 25),
                Size = new Size(280, 30)
            };
            Button btnOK = new Button
            {
                Text = "Xác nhận chuyển",
                Location = new Point(160, 75),
                Size = new Size(140, 35),
                BackColor = ColorPrimary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOK.Click += (s, ev) =>
            {
                int soBanMoi = Convert.ToInt32(cboBanMoi.SelectedValue);
                DataProvider.ExecuteNonQuery(
                    "EXEC dbo.sp_ChuyenBan @SoBanCu, @SoBanMoi",
                    new[] { new SqlParameter("@SoBanCu", _currentSoBan), new SqlParameter("@SoBanMoi", soBanMoi) });

                DataProvider.ExecuteNonQuery(
                    "INSERT INTO dbo.NhatKyHoatDong (NoiDung) VALUES (@NoiDung)",
                    new[] { new SqlParameter("@NoiDung", $"[{_currentTenBan}] Chuyển bàn sang BÀN {soBanMoi:00}") });

                frmChon.DialogResult = DialogResult.OK;
                frmChon.Close();
            };
            frmChon.Controls.Add(cboBanMoi);
            frmChon.Controls.Add(btnOK);

            if (frmChon.ShowDialog() == DialogResult.OK)
            {
                _currentSoBan = -1;
                _currentMaHD = "";
                lblTenBanChon.Text = "CHƯA CHỌN BÀN";
                lblThongTinHD.Text = "Đã chuyển bàn thành công!";
                dgvOrder.Rows.Clear();
                LoadDanhSachBan();
            }
        }

        private void BtnBaoBep_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentMaHD))
            {
                MessageBox.Show("Bàn này chưa có món nào để báo bếp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataProvider.ExecuteNonQuery(
                "INSERT INTO dbo.NhatKyHoatDong (NoiDung) VALUES (@NoiDung)",
                new[] { new SqlParameter("@NoiDung", $"[{_currentTenBan}] Đã gửi phiếu báo bếp cho hóa đơn {_currentMaHD}") });

            MessageBox.Show($"Đã gửi yêu cầu chế biến của {_currentTenBan} ({_currentMaHD}) xuống Bếp!", "Báo bếp thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnThanhToan_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentMaHD))
            {
                MessageBox.Show("Vui lòng chọn bàn đang có hóa đơn để thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FormThanhToan frmTT = new FormThanhToan(_currentSoBan, _currentTenBan, _currentMaHD))
            {
                if (frmTT.ShowDialog() == DialogResult.OK)
                {
                    _currentSoBan = -1;
                    _currentTenBan = "";
                    _currentMaHD = "";
                    lblTenBanChon.Text = "CHƯA CHỌN BÀN";
                    lblThongTinHD.Text = "Đã thanh toán và đóng bàn thành công!";
                    lblTamTinh.Text = "Tạm tính: 0 đ";
                    lblVAT.Text = "Thuế VAT (8%): 0 đ";
                    lblTongCong.Text = "TỔNG CỘNG: 0 đ";
                    dgvOrder.Rows.Clear();
                    LoadDanhSachBan();
                }
            }
        }
        #endregion

        #region 4. HÀM HỖ TRỢ TÌM KIẾM KHÔNG DẤU & CHỐNG NHẤP NHÁY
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

        private static void EnableDoubleBuffer(Control ctrl)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, ctrl, new object[] { true });
        }
        #endregion
    }
}