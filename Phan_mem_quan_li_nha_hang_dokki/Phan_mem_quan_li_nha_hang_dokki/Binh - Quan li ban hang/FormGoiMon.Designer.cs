using System;
using System.Drawing;
using System.Windows.Forms;

namespace order
{
    partial class FormGoiMon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private Panel pnlTopBar;
        private Label lblBrand;
        private Label lblUser;
        private Button btnXemHoaDon;
        private TableLayoutPanel tlpMain;

        // Cột 1: Sơ đồ bàn
        private Panel pnlLeft;
        private Panel pnlLeftHeader;
        private Label lblLeftTitle;
        private TableLayoutPanel tlpFilterBan;
        private ComboBox cboKhuVuc;
        private ComboBox cboTrangThaiBan;
        private FlowLayoutPanel flpBanAn;
        private Panel pnlLeftBottom;
        private Button btnChuyenBan;
        private FlowLayoutPanel flpLegend;
        private Label lblLegendTrong;
        private Label lblLegendDangAn;
        private Label lblLegendDaDat;

        // Cột 2: Thực đơn
        private Panel pnlCenter;
        private Panel pnlCenterHeader;
        private Label lblCenterTitle;
        private TableLayoutPanel tlpSearchMenu;
        private TextBox txtTimMon;
        private ComboBox cboDanhMuc;
        private FlowLayoutPanel flpThucDon;

        // Cột 3: Order & Thanh toán
        private Panel pnlRight;
        private Panel pnlOrderHeader;
        private Label lblTenBanChon;
        private Label lblThongTinHD;
        private DataGridView dgvOrder;
        private DataGridViewTextBoxColumn colMaMon;
        private DataGridViewTextBoxColumn colTenMon;
        private DataGridViewButtonColumn colBtnTru;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewButtonColumn colBtnCong;
        private DataGridViewTextBoxColumn colThanhTien;
        private DataGridViewButtonColumn colBtnNote;
        private DataGridViewButtonColumn colBtnXoa;
        private Panel pnlOrderFooter;
        private Label lblTamTinh;
        private Label lblVAT;
        private Label lblTongCong;
        private TableLayoutPanel tlpButtons;
        private Button btnBaoBep;
        private Button btnThanhToan;

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlTopBar = new Panel();
            lblBrand = new Label();
            lblUser = new Label();
            btnXemHoaDon = new Button();
            tlpMain = new TableLayoutPanel();
            pnlLeft = new Panel();
            flpBanAn = new FlowLayoutPanel();
            pnlLeftBottom = new Panel();
            btnChuyenBan = new Button();
            flpLegend = new FlowLayoutPanel();
            lblLegendTrong = new Label();
            lblLegendDangAn = new Label();
            lblLegendDaDat = new Label();
            pnlLeftHeader = new Panel();
            lblLeftTitle = new Label();
            tlpFilterBan = new TableLayoutPanel();
            cboKhuVuc = new ComboBox();
            cboTrangThaiBan = new ComboBox();
            pnlCenter = new Panel();
            flpThucDon = new FlowLayoutPanel();
            pnlCenterHeader = new Panel();
            lblCenterTitle = new Label();
            tlpSearchMenu = new TableLayoutPanel();
            txtTimMon = new TextBox();
            cboDanhMuc = new ComboBox();
            pnlRight = new Panel();
            dgvOrder = new DataGridView();
            colMaMon = new DataGridViewTextBoxColumn();
            colTenMon = new DataGridViewTextBoxColumn();
            colBtnTru = new DataGridViewButtonColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colBtnCong = new DataGridViewButtonColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            colBtnNote = new DataGridViewButtonColumn();
            colBtnXoa = new DataGridViewButtonColumn();
            pnlOrderFooter = new Panel();
            tlpButtons = new TableLayoutPanel();
            btnBaoBep = new Button();
            btnThanhToan = new Button();
            lblTongCong = new Label();
            lblVAT = new Label();
            lblTamTinh = new Label();
            pnlOrderHeader = new Panel();
            lblTenBanChon = new Label();
            lblThongTinHD = new Label();
            pnlTopBar.SuspendLayout();
            tlpMain.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlLeftBottom.SuspendLayout();
            flpLegend.SuspendLayout();
            pnlLeftHeader.SuspendLayout();
            tlpFilterBan.SuspendLayout();
            pnlCenter.SuspendLayout();
            pnlCenterHeader.SuspendLayout();
            tlpSearchMenu.SuspendLayout();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
            pnlOrderFooter.SuspendLayout();
            tlpButtons.SuspendLayout();
            pnlOrderHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.FromArgb(38, 50, 56);
            pnlTopBar.Controls.Add(lblBrand);
            pnlTopBar.Controls.Add(lblUser);
            pnlTopBar.Controls.Add(btnXemHoaDon);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Padding = new Padding(15, 0, 15, 0);
            pnlTopBar.Size = new Size(1264, 48);
            pnlTopBar.TabIndex = 1;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Dock = DockStyle.Left;
            lblBrand.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(15, 0);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(254, 21);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "DOKKI POS  |  GỌI MÓN TẠI BÀN";
            lblBrand.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Dock = DockStyle.Right;
            lblUser.Font = new Font("Segoe UI", 9.5F);
            lblUser.ForeColor = Color.LightGray;
            lblUser.Location = new Point(900, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(139, 17);
            lblUser.TabIndex = 1;
            lblUser.Text = "Thu ngân: Nhân viên   ";
            lblUser.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnXemHoaDon
            // 
            btnXemHoaDon.BackColor = Color.FromArgb(230, 81, 0);
            btnXemHoaDon.Cursor = Cursors.Hand;
            btnXemHoaDon.Dock = DockStyle.Right;
            btnXemHoaDon.FlatAppearance.BorderSize = 0;
            btnXemHoaDon.FlatStyle = FlatStyle.Flat;
            btnXemHoaDon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXemHoaDon.ForeColor = Color.White;
            btnXemHoaDon.Location = new Point(1039, 0);
            btnXemHoaDon.Margin = new Padding(10, 6, 0, 6);
            btnXemHoaDon.Name = "btnXemHoaDon";
            btnXemHoaDon.Size = new Size(210, 48);
            btnXemHoaDon.TabIndex = 2;
            btnXemHoaDon.Text = "📋 HÓA ĐƠN & DOANH THU";
            btnXemHoaDon.UseVisualStyleBackColor = false;
            btnXemHoaDon.Click += btnXemHoaDon_Click;
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 3;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpMain.Controls.Add(pnlLeft, 0, 0);
            tlpMain.Controls.Add(pnlCenter, 1, 0);
            tlpMain.Controls.Add(pnlRight, 2, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 48);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(8);
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1264, 633);
            tlpMain.TabIndex = 0;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.Controls.Add(flpBanAn);
            pnlLeft.Controls.Add(pnlLeftBottom);
            pnlLeft.Controls.Add(pnlLeftHeader);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(12, 12);
            pnlLeft.Margin = new Padding(4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(10);
            pnlLeft.Size = new Size(341, 609);
            pnlLeft.TabIndex = 0;
            // 
            // flpBanAn
            // 
            flpBanAn.AutoScroll = true;
            flpBanAn.BackColor = Color.FromArgb(250, 250, 250);
            flpBanAn.Dock = DockStyle.Fill;
            flpBanAn.Location = new Point(10, 85);
            flpBanAn.Name = "flpBanAn";
            flpBanAn.Padding = new Padding(4);
            flpBanAn.Size = new Size(321, 468);
            flpBanAn.TabIndex = 0;
            // 
            // pnlLeftBottom
            // 
            pnlLeftBottom.Controls.Add(btnChuyenBan);
            pnlLeftBottom.Controls.Add(flpLegend);
            pnlLeftBottom.Dock = DockStyle.Bottom;
            pnlLeftBottom.Location = new Point(10, 553);
            pnlLeftBottom.Name = "pnlLeftBottom";
            pnlLeftBottom.Padding = new Padding(0, 6, 0, 0);
            pnlLeftBottom.Size = new Size(321, 46);
            pnlLeftBottom.TabIndex = 1;
            // 
            // btnChuyenBan
            // 
            btnChuyenBan.BackColor = Color.FromArgb(236, 239, 241);
            btnChuyenBan.Cursor = Cursors.Hand;
            btnChuyenBan.Dock = DockStyle.Left;
            btnChuyenBan.FlatStyle = FlatStyle.Flat;
            btnChuyenBan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChuyenBan.Location = new Point(0, 6);
            btnChuyenBan.Name = "btnChuyenBan";
            btnChuyenBan.Size = new Size(108, 40);
            btnChuyenBan.TabIndex = 0;
            btnChuyenBan.Text = "⇄ Chuyển bàn";
            btnChuyenBan.UseVisualStyleBackColor = false;
            btnChuyenBan.Click += BtnChuyenBan_Click;
            // 
            // flpLegend
            // 
            flpLegend.AutoSize = true;
            flpLegend.Controls.Add(lblLegendTrong);
            flpLegend.Controls.Add(lblLegendDangAn);
            flpLegend.Controls.Add(lblLegendDaDat);
            flpLegend.Dock = DockStyle.Right;
            flpLegend.Location = new Point(129, 6);
            flpLegend.Name = "flpLegend";
            flpLegend.Padding = new Padding(0, 9, 0, 0);
            flpLegend.Size = new Size(192, 40);
            flpLegend.TabIndex = 1;
            flpLegend.WrapContents = false;
            // 
            // lblLegendTrong
            // 
            lblLegendTrong.AutoSize = true;
            lblLegendTrong.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLegendTrong.ForeColor = Color.FromArgb(46, 125, 50);
            lblLegendTrong.Location = new Point(4, 9);
            lblLegendTrong.Margin = new Padding(4, 0, 2, 0);
            lblLegendTrong.Name = "lblLegendTrong";
            lblLegendTrong.Size = new Size(52, 15);
            lblLegendTrong.TabIndex = 0;
            lblLegendTrong.Text = "■ Trống";
            // 
            // lblLegendDangAn
            // 
            lblLegendDangAn.AutoSize = true;
            lblLegendDangAn.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLegendDangAn.ForeColor = Color.FromArgb(230, 81, 0);
            lblLegendDangAn.Location = new Point(62, 9);
            lblLegendDangAn.Margin = new Padding(4, 0, 2, 0);
            lblLegendDangAn.Name = "lblLegendDangAn";
            lblLegendDangAn.Size = new Size(65, 15);
            lblLegendDangAn.TabIndex = 1;
            lblLegendDangAn.Text = "■ Đang ăn";
            // 
            // lblLegendDaDat
            // 
            lblLegendDaDat.AutoSize = true;
            lblLegendDaDat.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLegendDaDat.ForeColor = Color.FromArgb(21, 101, 192);
            lblLegendDaDat.Location = new Point(133, 9);
            lblLegendDaDat.Margin = new Padding(4, 0, 2, 0);
            lblLegendDaDat.Name = "lblLegendDaDat";
            lblLegendDaDat.Size = new Size(57, 15);
            lblLegendDaDat.TabIndex = 2;
            lblLegendDaDat.Text = "■ Đã đặt";
            // 
            // pnlLeftHeader
            // 
            pnlLeftHeader.Controls.Add(lblLeftTitle);
            pnlLeftHeader.Controls.Add(tlpFilterBan);
            pnlLeftHeader.Dock = DockStyle.Top;
            pnlLeftHeader.Location = new Point(10, 10);
            pnlLeftHeader.Name = "pnlLeftHeader";
            pnlLeftHeader.Size = new Size(321, 75);
            pnlLeftHeader.TabIndex = 2;
            // 
            // lblLeftTitle
            // 
            lblLeftTitle.Dock = DockStyle.Top;
            lblLeftTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblLeftTitle.ForeColor = Color.FromArgb(38, 50, 56);
            lblLeftTitle.Location = new Point(0, 0);
            lblLeftTitle.Name = "lblLeftTitle";
            lblLeftTitle.Size = new Size(321, 26);
            lblLeftTitle.TabIndex = 0;
            lblLeftTitle.Text = "1. SƠ ĐỒ BÀN ĂN (Chuột phải bàn để đặt trước)";
            // 
            // tlpFilterBan
            // 
            tlpFilterBan.ColumnCount = 2;
            tlpFilterBan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilterBan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFilterBan.Controls.Add(cboKhuVuc, 0, 0);
            tlpFilterBan.Controls.Add(cboTrangThaiBan, 1, 0);
            tlpFilterBan.Dock = DockStyle.Bottom;
            tlpFilterBan.Location = new Point(0, 37);
            tlpFilterBan.Name = "tlpFilterBan";
            tlpFilterBan.RowCount = 1;
            tlpFilterBan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFilterBan.Size = new Size(321, 38);
            tlpFilterBan.TabIndex = 1;
            // 
            // cboKhuVuc
            // 
            cboKhuVuc.Dock = DockStyle.Fill;
            cboKhuVuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhuVuc.Items.AddRange(new object[] { "Tất cả khu vực", "Khu vực Tầng 1", "Khu vực Tầng 2" });
            cboKhuVuc.Location = new Point(3, 3);
            cboKhuVuc.Name = "cboKhuVuc";
            cboKhuVuc.Size = new Size(154, 25);
            cboKhuVuc.TabIndex = 0;
            cboKhuVuc.SelectedIndexChanged += cboKhuVuc_SelectedIndexChanged;
            // 
            // cboTrangThaiBan
            // 
            cboTrangThaiBan.Dock = DockStyle.Fill;
            cboTrangThaiBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiBan.Items.AddRange(new object[] { "Tất cả trạng thái", "Trống", "Đang phục vụ", "Đã đặt" });
            cboTrangThaiBan.Location = new Point(163, 3);
            cboTrangThaiBan.Name = "cboTrangThaiBan";
            cboTrangThaiBan.Size = new Size(155, 25);
            cboTrangThaiBan.TabIndex = 1;
            cboTrangThaiBan.SelectedIndexChanged += cboTrangThaiBan_SelectedIndexChanged;
            // 
            // pnlCenter
            // 
            pnlCenter.BackColor = Color.White;
            pnlCenter.Controls.Add(flpThucDon);
            pnlCenter.Controls.Add(pnlCenterHeader);
            pnlCenter.Dock = DockStyle.Fill;
            pnlCenter.Location = new Point(361, 12);
            pnlCenter.Margin = new Padding(4);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Padding = new Padding(10);
            pnlCenter.Size = new Size(516, 609);
            pnlCenter.TabIndex = 1;
            // 
            // flpThucDon
            // 
            flpThucDon.AutoScroll = true;
            flpThucDon.BackColor = Color.FromArgb(250, 250, 250);
            flpThucDon.Dock = DockStyle.Fill;
            flpThucDon.Location = new Point(10, 85);
            flpThucDon.Name = "flpThucDon";
            flpThucDon.Padding = new Padding(4);
            flpThucDon.Size = new Size(496, 514);
            flpThucDon.TabIndex = 0;
            // 
            // pnlCenterHeader
            // 
            pnlCenterHeader.Controls.Add(lblCenterTitle);
            pnlCenterHeader.Controls.Add(tlpSearchMenu);
            pnlCenterHeader.Dock = DockStyle.Top;
            pnlCenterHeader.Location = new Point(10, 10);
            pnlCenterHeader.Name = "pnlCenterHeader";
            pnlCenterHeader.Size = new Size(496, 75);
            pnlCenterHeader.TabIndex = 1;
            // 
            // lblCenterTitle
            // 
            lblCenterTitle.Dock = DockStyle.Top;
            lblCenterTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCenterTitle.ForeColor = Color.FromArgb(38, 50, 56);
            lblCenterTitle.Location = new Point(0, 0);
            lblCenterTitle.Name = "lblCenterTitle";
            lblCenterTitle.Size = new Size(496, 26);
            lblCenterTitle.TabIndex = 0;
            lblCenterTitle.Text = "2. THỰC ĐƠN GỌI NHANH (Bấm thẻ để thêm)";
            // 
            // tlpSearchMenu
            // 
            tlpSearchMenu.ColumnCount = 2;
            tlpSearchMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tlpSearchMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tlpSearchMenu.Controls.Add(txtTimMon, 0, 0);
            tlpSearchMenu.Controls.Add(cboDanhMuc, 1, 0);
            tlpSearchMenu.Dock = DockStyle.Bottom;
            tlpSearchMenu.Location = new Point(0, 37);
            tlpSearchMenu.Name = "tlpSearchMenu";
            tlpSearchMenu.RowCount = 1;
            tlpSearchMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSearchMenu.Size = new Size(496, 38);
            tlpSearchMenu.TabIndex = 1;
            // 
            // txtTimMon
            // 
            txtTimMon.Dock = DockStyle.Fill;
            txtTimMon.Font = new Font("Segoe UI", 10F);
            txtTimMon.Location = new Point(3, 3);
            txtTimMon.Name = "txtTimMon";
            txtTimMon.PlaceholderText = "🔍 Tìm tên món (vd: ba chi, tok...)";
            txtTimMon.Size = new Size(251, 25);
            txtTimMon.TabIndex = 0;
            txtTimMon.TextChanged += txtTimMon_TextChanged;
            // 
            // cboDanhMuc
            // 
            cboDanhMuc.Dock = DockStyle.Fill;
            cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDanhMuc.Font = new Font("Segoe UI", 9.5F);
            cboDanhMuc.Location = new Point(260, 3);
            cboDanhMuc.Name = "cboDanhMuc";
            cboDanhMuc.Size = new Size(233, 25);
            cboDanhMuc.TabIndex = 1;
            cboDanhMuc.SelectedIndexChanged += cboDanhMuc_SelectedIndexChanged;
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(dgvOrder);
            pnlRight.Controls.Add(pnlOrderFooter);
            pnlRight.Controls.Add(pnlOrderHeader);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(885, 12);
            pnlRight.Margin = new Padding(4);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(10);
            pnlRight.Size = new Size(367, 609);
            pnlRight.TabIndex = 2;
            // 
            // dgvOrder
            // 
            dgvOrder.AllowUserToAddRows = false;
            dgvOrder.AllowUserToDeleteRows = false;
            dgvOrder.AllowUserToResizeRows = false;
            dgvOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrder.BackgroundColor = Color.White;
            dgvOrder.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(236, 239, 241);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dgvOrder.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvOrder.ColumnHeadersHeight = 34;
            dgvOrder.Columns.AddRange(new DataGridViewColumn[] { colMaMon, colTenMon, colBtnTru, colSoLuong, colBtnCong, colThanhTien, colBtnNote, colBtnXoa });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(255, 243, 224);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvOrder.DefaultCellStyle = dataGridViewCellStyle4;
            dgvOrder.Dock = DockStyle.Fill;
            dgvOrder.EnableHeadersVisualStyles = false;
            dgvOrder.Location = new Point(10, 74);
            dgvOrder.Name = "dgvOrder";
            dgvOrder.ReadOnly = true;
            dgvOrder.RowHeadersVisible = false;
            dgvOrder.RowTemplate.Height = 36;
            dgvOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrder.Size = new Size(347, 377);
            dgvOrder.TabIndex = 0;
            dgvOrder.CellContentClick += DgvOrder_CellContentClick;
            // 
            // colMaMon
            // 
            colMaMon.HeaderText = "MaMon";
            colMaMon.Name = "colMaMon";
            colMaMon.ReadOnly = true;
            colMaMon.Visible = false;
            // 
            // colTenMon
            // 
            colTenMon.FillWeight = 42F;
            colTenMon.HeaderText = "Tên món";
            colTenMon.Name = "colTenMon";
            colTenMon.ReadOnly = true;
            // 
            // colBtnTru
            // 
            colBtnTru.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colBtnTru.HeaderText = "";
            colBtnTru.Name = "colBtnTru";
            colBtnTru.ReadOnly = true;
            colBtnTru.Text = "-";
            colBtnTru.UseColumnTextForButtonValue = true;
            colBtnTru.Width = 28;
            // 
            // colSoLuong
            // 
            colSoLuong.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            colSoLuong.DefaultCellStyle = dataGridViewCellStyle2;
            colSoLuong.HeaderText = "SL";
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            colSoLuong.Width = 34;
            // 
            // colBtnCong
            // 
            colBtnCong.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colBtnCong.HeaderText = "";
            colBtnCong.Name = "colBtnCong";
            colBtnCong.ReadOnly = true;
            colBtnCong.Text = "+";
            colBtnCong.UseColumnTextForButtonValue = true;
            colBtnCong.Width = 28;
            // 
            // colThanhTien
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N0";
            colThanhTien.DefaultCellStyle = dataGridViewCellStyle3;
            colThanhTien.FillWeight = 24F;
            colThanhTien.HeaderText = "T.Tiền";
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // colBtnNote
            // 
            colBtnNote.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colBtnNote.HeaderText = "";
            colBtnNote.Name = "colBtnNote";
            colBtnNote.ReadOnly = true;
            colBtnNote.Text = "✎";
            colBtnNote.UseColumnTextForButtonValue = true;
            colBtnNote.Width = 30;
            // 
            // colBtnXoa
            // 
            colBtnXoa.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colBtnXoa.HeaderText = "";
            colBtnXoa.Name = "colBtnXoa";
            colBtnXoa.ReadOnly = true;
            colBtnXoa.Text = "✕";
            colBtnXoa.UseColumnTextForButtonValue = true;
            colBtnXoa.Width = 30;
            // 
            // pnlOrderFooter
            // 
            pnlOrderFooter.Controls.Add(tlpButtons);
            pnlOrderFooter.Controls.Add(lblTongCong);
            pnlOrderFooter.Controls.Add(lblVAT);
            pnlOrderFooter.Controls.Add(lblTamTinh);
            pnlOrderFooter.Dock = DockStyle.Bottom;
            pnlOrderFooter.Location = new Point(10, 451);
            pnlOrderFooter.Name = "pnlOrderFooter";
            pnlOrderFooter.Padding = new Padding(0, 8, 0, 0);
            pnlOrderFooter.Size = new Size(347, 148);
            pnlOrderFooter.TabIndex = 1;
            // 
            // tlpButtons
            // 
            tlpButtons.ColumnCount = 2;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpButtons.Controls.Add(btnBaoBep, 0, 0);
            tlpButtons.Controls.Add(btnThanhToan, 1, 0);
            tlpButtons.Dock = DockStyle.Bottom;
            tlpButtons.Location = new Point(0, 100);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.RowCount = 1;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpButtons.Size = new Size(347, 48);
            tlpButtons.TabIndex = 0;
            // 
            // btnBaoBep
            // 
            btnBaoBep.BackColor = Color.FromArgb(0, 137, 123);
            btnBaoBep.Cursor = Cursors.Hand;
            btnBaoBep.Dock = DockStyle.Fill;
            btnBaoBep.FlatAppearance.BorderSize = 0;
            btnBaoBep.FlatStyle = FlatStyle.Flat;
            btnBaoBep.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBaoBep.ForeColor = Color.White;
            btnBaoBep.Location = new Point(0, 0);
            btnBaoBep.Margin = new Padding(0, 0, 4, 0);
            btnBaoBep.Name = "btnBaoBep";
            btnBaoBep.Size = new Size(152, 48);
            btnBaoBep.TabIndex = 0;
            btnBaoBep.Text = "LƯU / BÁO BẾP";
            btnBaoBep.UseVisualStyleBackColor = false;
            btnBaoBep.Click += BtnBaoBep_Click;
            // 
            // btnThanhToan
            // 
            btnThanhToan.BackColor = Color.FromArgb(230, 81, 0);
            btnThanhToan.Cursor = Cursors.Hand;
            btnThanhToan.Dock = DockStyle.Fill;
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(160, 0);
            btnThanhToan.Margin = new Padding(4, 0, 0, 0);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(187, 48);
            btnThanhToan.TabIndex = 1;
            btnThanhToan.Text = "THANH TOÁN";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += BtnThanhToan_Click;
            // 
            // lblTongCong
            // 
            lblTongCong.Dock = DockStyle.Top;
            lblTongCong.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTongCong.ForeColor = Color.FromArgb(230, 81, 0);
            lblTongCong.Location = new Point(0, 52);
            lblTongCong.Name = "lblTongCong";
            lblTongCong.Size = new Size(347, 34);
            lblTongCong.TabIndex = 1;
            lblTongCong.Text = "TỔNG CỘNG: 0 đ";
            lblTongCong.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVAT
            // 
            lblVAT.Dock = DockStyle.Top;
            lblVAT.Font = new Font("Segoe UI", 9F);
            lblVAT.ForeColor = Color.DimGray;
            lblVAT.Location = new Point(0, 30);
            lblVAT.Name = "lblVAT";
            lblVAT.Size = new Size(347, 22);
            lblVAT.TabIndex = 2;
            lblVAT.Text = "Thuế VAT (8%): 0 đ";
            lblVAT.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTamTinh
            // 
            lblTamTinh.Dock = DockStyle.Top;
            lblTamTinh.Font = new Font("Segoe UI", 9.5F);
            lblTamTinh.Location = new Point(0, 8);
            lblTamTinh.Name = "lblTamTinh";
            lblTamTinh.Size = new Size(347, 22);
            lblTamTinh.TabIndex = 3;
            lblTamTinh.Text = "Tạm tính: 0 đ";
            lblTamTinh.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlOrderHeader
            // 
            pnlOrderHeader.BackColor = Color.FromArgb(230, 81, 0);
            pnlOrderHeader.Controls.Add(lblTenBanChon);
            pnlOrderHeader.Controls.Add(lblThongTinHD);
            pnlOrderHeader.Dock = DockStyle.Top;
            pnlOrderHeader.Location = new Point(10, 10);
            pnlOrderHeader.Name = "pnlOrderHeader";
            pnlOrderHeader.Padding = new Padding(10, 6, 10, 6);
            pnlOrderHeader.Size = new Size(347, 64);
            pnlOrderHeader.TabIndex = 2;
            // 
            // lblTenBanChon
            // 
            lblTenBanChon.Dock = DockStyle.Top;
            lblTenBanChon.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTenBanChon.ForeColor = Color.White;
            lblTenBanChon.Location = new Point(10, 6);
            lblTenBanChon.Name = "lblTenBanChon";
            lblTenBanChon.Size = new Size(327, 26);
            lblTenBanChon.TabIndex = 0;
            lblTenBanChon.Text = "CHƯA CHỌN BÀN";
            // 
            // lblThongTinHD
            // 
            lblThongTinHD.Dock = DockStyle.Bottom;
            lblThongTinHD.Font = new Font("Segoe UI", 9F);
            lblThongTinHD.ForeColor = Color.FromArgb(255, 235, 238);
            lblThongTinHD.Location = new Point(10, 36);
            lblThongTinHD.Name = "lblThongTinHD";
            lblThongTinHD.Size = new Size(327, 22);
            lblThongTinHD.TabIndex = 1;
            lblThongTinHD.Text = "Bấm vào một bàn bên trái để bắt đầu gọi món";
            // 
            // FormGoiMon
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1264, 681);
            Controls.Add(tlpMain);
            Controls.Add(pnlTopBar);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(1280, 718);
            Name = "FormGoiMon";
            Text = "DOKKI BUFFET - HỆ THỐNG GỌI MÓN & QUẢN LÝ BÀN (POS)";
            WindowState = FormWindowState.Maximized;
            Load += FormGoiMon_Load;
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            tlpMain.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlLeftBottom.ResumeLayout(false);
            pnlLeftBottom.PerformLayout();
            flpLegend.ResumeLayout(false);
            flpLegend.PerformLayout();
            pnlLeftHeader.ResumeLayout(false);
            tlpFilterBan.ResumeLayout(false);
            pnlCenter.ResumeLayout(false);
            pnlCenterHeader.ResumeLayout(false);
            tlpSearchMenu.ResumeLayout(false);
            tlpSearchMenu.PerformLayout();
            pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            pnlOrderFooter.ResumeLayout(false);
            tlpButtons.ResumeLayout(false);
            pnlOrderHeader.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}