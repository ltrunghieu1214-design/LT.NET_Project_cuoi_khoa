using System;
using System.Drawing;
using System.Windows.Forms;

namespace order
{
    partial class FormHoaDon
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

        private Panel pnlTop;
        private Label lblTitle;
        private Label lblUser;
        private TableLayoutPanel tlpKpi;
        private Panel pnlCard1;
        private Panel pnlStrip1;
        private Label lblKpiTitle1;
        private Label lblKpiDoanhThu;
        private Panel pnlCard2;
        private Panel pnlStrip2;
        private Label lblKpiTitle2;
        private Label lblKpiDaTT;
        private Panel pnlCard3;
        private Panel pnlStrip3;
        private Label lblKpiTitle3;
        private Label lblKpiChuaTT;
        private Panel pnlCard4;
        private Panel pnlStrip4;
        private Label lblKpiTitle4;
        private Label lblKpiTrungBinh;
        private Panel pnlFilter;
        private Panel pnlFilterInner;
        private TextBox txtTimKiem;
        private ComboBox cboTrangThai;
        private ComboBox cboPTTT;
        private Button btnLamMoi;
        private TableLayoutPanel tlpMain;
        private Panel pnlLeft;
        private Label lblGridHeader;
        private DataGridView dgvHoaDon;
        private DataGridViewTextBoxColumn colMaHoaDon;
        private DataGridViewTextBoxColumn colTenBan;
        private DataGridViewTextBoxColumn colThoiGian;
        private DataGridViewTextBoxColumn colTenKhach;
        private DataGridViewTextBoxColumn colTongTien;
        private DataGridViewTextBoxColumn colTrangThai;
        private Panel pnlRight;
        private Panel pnlTopInfo;
        private Label lblDetailHeader;
        private Label lblDetailSub;
        private DataGridView dgvChiTiet;
        private DataGridViewTextBoxColumn colTenMon;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colThanhTien;
        private Panel pnlBottom;
        private Label lblDetTamTinh;
        private Label lblDetGiamGia;
        private Label lblDetVAT;
        private Label lblDetTongCong;
        private Button btnInLaiBill;

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            pnlTop = new Panel();
            lblTitle = new Label();
            lblUser = new Label();
            tlpKpi = new TableLayoutPanel();
            pnlCard1 = new Panel();
            lblKpiDoanhThu = new Label();
            lblKpiTitle1 = new Label();
            pnlStrip1 = new Panel();
            pnlCard2 = new Panel();
            lblKpiDaTT = new Label();
            lblKpiTitle2 = new Label();
            pnlStrip2 = new Panel();
            pnlCard3 = new Panel();
            lblKpiChuaTT = new Label();
            lblKpiTitle3 = new Label();
            pnlStrip3 = new Panel();
            pnlCard4 = new Panel();
            lblKpiTrungBinh = new Label();
            lblKpiTitle4 = new Label();
            pnlStrip4 = new Panel();
            pnlFilter = new Panel();
            pnlFilterInner = new Panel();
            txtTimKiem = new TextBox();
            cboTrangThai = new ComboBox();
            cboPTTT = new ComboBox();
            btnLamMoi = new Button();
            tlpMain = new TableLayoutPanel();
            pnlLeft = new Panel();
            dgvHoaDon = new DataGridView();
            colMaHoaDon = new DataGridViewTextBoxColumn();
            colTenBan = new DataGridViewTextBoxColumn();
            colThoiGian = new DataGridViewTextBoxColumn();
            colTenKhach = new DataGridViewTextBoxColumn();
            colTongTien = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            lblGridHeader = new Label();
            pnlRight = new Panel();
            dgvChiTiet = new DataGridView();
            colTenMon = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            pnlBottom = new Panel();
            btnInLaiBill = new Button();
            lblDetTongCong = new Label();
            lblDetVAT = new Label();
            lblDetGiamGia = new Label();
            lblDetTamTinh = new Label();
            pnlTopInfo = new Panel();
            lblDetailHeader = new Label();
            lblDetailSub = new Label();
            pnlTop.SuspendLayout();
            tlpKpi.SuspendLayout();
            pnlCard1.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard3.SuspendLayout();
            pnlCard4.SuspendLayout();
            pnlFilter.SuspendLayout();
            pnlFilterInner.SuspendLayout();
            tlpMain.SuspendLayout();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            pnlBottom.SuspendLayout();
            pnlTopInfo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(38, 50, 56);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(lblUser);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(16, 0, 16, 0);
            pnlTop.Size = new Size(1224, 50);
            pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Left;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(16, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(353, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ HÓA ĐƠN & DOANH THU BÁN HÀNG";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Dock = DockStyle.Right;
            lblUser.ForeColor = Color.LightGray;
            lblUser.Location = new Point(1081, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(127, 17);
            lblUser.TabIndex = 1;
            lblUser.Text = "Nhân viên: Thu ngân";
            lblUser.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tlpKpi
            // 
            tlpKpi.ColumnCount = 4;
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.Controls.Add(pnlCard1, 0, 0);
            tlpKpi.Controls.Add(pnlCard2, 1, 0);
            tlpKpi.Controls.Add(pnlCard3, 2, 0);
            tlpKpi.Controls.Add(pnlCard4, 3, 0);
            tlpKpi.Dock = DockStyle.Top;
            tlpKpi.Location = new Point(0, 50);
            tlpKpi.Name = "tlpKpi";
            tlpKpi.Padding = new Padding(10, 8, 10, 4);
            tlpKpi.RowCount = 1;
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpi.Size = new Size(1224, 86);
            tlpKpi.TabIndex = 1;
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.White;
            pnlCard1.Controls.Add(lblKpiDoanhThu);
            pnlCard1.Controls.Add(lblKpiTitle1);
            pnlCard1.Controls.Add(pnlStrip1);
            pnlCard1.Dock = DockStyle.Fill;
            pnlCard1.Location = new Point(14, 12);
            pnlCard1.Margin = new Padding(4);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Padding = new Padding(12, 8, 12, 6);
            pnlCard1.Size = new Size(293, 66);
            pnlCard1.TabIndex = 0;
            // 
            // lblKpiDoanhThu
            // 
            lblKpiDoanhThu.Dock = DockStyle.Fill;
            lblKpiDoanhThu.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblKpiDoanhThu.ForeColor = Color.FromArgb(46, 125, 50);
            lblKpiDoanhThu.Location = new Point(17, 28);
            lblKpiDoanhThu.Name = "lblKpiDoanhThu";
            lblKpiDoanhThu.Size = new Size(264, 32);
            lblKpiDoanhThu.TabIndex = 0;
            lblKpiDoanhThu.Text = "0 đ";
            lblKpiDoanhThu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblKpiTitle1
            // 
            lblKpiTitle1.Dock = DockStyle.Top;
            lblKpiTitle1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiTitle1.ForeColor = Color.DimGray;
            lblKpiTitle1.Location = new Point(17, 8);
            lblKpiTitle1.Name = "lblKpiTitle1";
            lblKpiTitle1.Size = new Size(264, 20);
            lblKpiTitle1.TabIndex = 1;
            lblKpiTitle1.Text = "DOANH THU ĐÃ THU";
            // 
            // pnlStrip1
            // 
            pnlStrip1.BackColor = Color.FromArgb(46, 125, 50);
            pnlStrip1.Dock = DockStyle.Left;
            pnlStrip1.Location = new Point(12, 8);
            pnlStrip1.Name = "pnlStrip1";
            pnlStrip1.Size = new Size(5, 52);
            pnlStrip1.TabIndex = 2;
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.White;
            pnlCard2.Controls.Add(lblKpiDaTT);
            pnlCard2.Controls.Add(lblKpiTitle2);
            pnlCard2.Controls.Add(pnlStrip2);
            pnlCard2.Dock = DockStyle.Fill;
            pnlCard2.Location = new Point(315, 12);
            pnlCard2.Margin = new Padding(4);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Padding = new Padding(12, 8, 12, 6);
            pnlCard2.Size = new Size(293, 66);
            pnlCard2.TabIndex = 1;
            // 
            // lblKpiDaTT
            // 
            lblKpiDaTT.Dock = DockStyle.Fill;
            lblKpiDaTT.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblKpiDaTT.ForeColor = Color.FromArgb(21, 101, 192);
            lblKpiDaTT.Location = new Point(17, 28);
            lblKpiDaTT.Name = "lblKpiDaTT";
            lblKpiDaTT.Size = new Size(264, 32);
            lblKpiDaTT.TabIndex = 0;
            lblKpiDaTT.Text = "0 đơn";
            lblKpiDaTT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblKpiTitle2
            // 
            lblKpiTitle2.Dock = DockStyle.Top;
            lblKpiTitle2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiTitle2.ForeColor = Color.DimGray;
            lblKpiTitle2.Location = new Point(17, 8);
            lblKpiTitle2.Name = "lblKpiTitle2";
            lblKpiTitle2.Size = new Size(264, 20);
            lblKpiTitle2.TabIndex = 1;
            lblKpiTitle2.Text = "HÓA ĐƠN HOÀN TẤT";
            // 
            // pnlStrip2
            // 
            pnlStrip2.BackColor = Color.FromArgb(21, 101, 192);
            pnlStrip2.Dock = DockStyle.Left;
            pnlStrip2.Location = new Point(12, 8);
            pnlStrip2.Name = "pnlStrip2";
            pnlStrip2.Size = new Size(5, 52);
            pnlStrip2.TabIndex = 2;
            // 
            // pnlCard3
            // 
            pnlCard3.BackColor = Color.White;
            pnlCard3.Controls.Add(lblKpiChuaTT);
            pnlCard3.Controls.Add(lblKpiTitle3);
            pnlCard3.Controls.Add(pnlStrip3);
            pnlCard3.Dock = DockStyle.Fill;
            pnlCard3.Location = new Point(616, 12);
            pnlCard3.Margin = new Padding(4);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Padding = new Padding(12, 8, 12, 6);
            pnlCard3.Size = new Size(293, 66);
            pnlCard3.TabIndex = 2;
            // 
            // lblKpiChuaTT
            // 
            lblKpiChuaTT.Dock = DockStyle.Fill;
            lblKpiChuaTT.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblKpiChuaTT.ForeColor = Color.FromArgb(230, 81, 0);
            lblKpiChuaTT.Location = new Point(17, 28);
            lblKpiChuaTT.Name = "lblKpiChuaTT";
            lblKpiChuaTT.Size = new Size(264, 32);
            lblKpiChuaTT.TabIndex = 0;
            lblKpiChuaTT.Text = "0 bàn";
            lblKpiChuaTT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblKpiTitle3
            // 
            lblKpiTitle3.Dock = DockStyle.Top;
            lblKpiTitle3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiTitle3.ForeColor = Color.DimGray;
            lblKpiTitle3.Location = new Point(17, 8);
            lblKpiTitle3.Name = "lblKpiTitle3";
            lblKpiTitle3.Size = new Size(264, 20);
            lblKpiTitle3.TabIndex = 1;
            lblKpiTitle3.Text = "BÀN ĐANG PHỤC VỤ";
            // 
            // pnlStrip3
            // 
            pnlStrip3.BackColor = Color.FromArgb(230, 81, 0);
            pnlStrip3.Dock = DockStyle.Left;
            pnlStrip3.Location = new Point(12, 8);
            pnlStrip3.Name = "pnlStrip3";
            pnlStrip3.Size = new Size(5, 52);
            pnlStrip3.TabIndex = 2;
            // 
            // pnlCard4
            // 
            pnlCard4.BackColor = Color.White;
            pnlCard4.Controls.Add(lblKpiTrungBinh);
            pnlCard4.Controls.Add(lblKpiTitle4);
            pnlCard4.Controls.Add(pnlStrip4);
            pnlCard4.Dock = DockStyle.Fill;
            pnlCard4.Location = new Point(917, 12);
            pnlCard4.Margin = new Padding(4);
            pnlCard4.Name = "pnlCard4";
            pnlCard4.Padding = new Padding(12, 8, 12, 6);
            pnlCard4.Size = new Size(293, 66);
            pnlCard4.TabIndex = 3;
            // 
            // lblKpiTrungBinh
            // 
            lblKpiTrungBinh.Dock = DockStyle.Fill;
            lblKpiTrungBinh.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblKpiTrungBinh.ForeColor = Color.FromArgb(38, 50, 56);
            lblKpiTrungBinh.Location = new Point(17, 28);
            lblKpiTrungBinh.Name = "lblKpiTrungBinh";
            lblKpiTrungBinh.Size = new Size(264, 32);
            lblKpiTrungBinh.TabIndex = 0;
            lblKpiTrungBinh.Text = "0 đ";
            lblKpiTrungBinh.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblKpiTitle4
            // 
            lblKpiTitle4.Dock = DockStyle.Top;
            lblKpiTitle4.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiTitle4.ForeColor = Color.DimGray;
            lblKpiTitle4.Location = new Point(17, 8);
            lblKpiTitle4.Name = "lblKpiTitle4";
            lblKpiTitle4.Size = new Size(264, 20);
            lblKpiTitle4.TabIndex = 1;
            lblKpiTitle4.Text = "TRUNG BÌNH / HÓA ĐƠN";
            // 
            // pnlStrip4
            // 
            pnlStrip4.BackColor = Color.FromArgb(38, 50, 56);
            pnlStrip4.Dock = DockStyle.Left;
            pnlStrip4.Location = new Point(12, 8);
            pnlStrip4.Name = "pnlStrip4";
            pnlStrip4.Size = new Size(5, 52);
            pnlStrip4.TabIndex = 2;
            // 
            // pnlFilter
            // 
            pnlFilter.Controls.Add(pnlFilterInner);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 136);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(14, 6, 14, 6);
            pnlFilter.Size = new Size(1224, 52);
            pnlFilter.TabIndex = 2;
            // 
            // pnlFilterInner
            // 
            pnlFilterInner.BackColor = Color.White;
            pnlFilterInner.Controls.Add(txtTimKiem);
            pnlFilterInner.Controls.Add(cboTrangThai);
            pnlFilterInner.Controls.Add(cboPTTT);
            pnlFilterInner.Controls.Add(btnLamMoi);
            pnlFilterInner.Dock = DockStyle.Fill;
            pnlFilterInner.Location = new Point(14, 6);
            pnlFilterInner.Name = "pnlFilterInner";
            pnlFilterInner.Padding = new Padding(10, 6, 10, 6);
            pnlFilterInner.Size = new Size(1196, 40);
            pnlFilterInner.TabIndex = 0;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(10, 8);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "🔍 Tìm mã HĐ (HD...), tên bàn, tên khách...";
            txtTimKiem.Size = new Size(320, 24);
            txtTimKiem.TabIndex = 0;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Đã thanh toán", "Chưa thanh toán" });
            cboTrangThai.Location = new Point(342, 8);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(180, 25);
            cboTrangThai.TabIndex = 1;
            cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
            // 
            // cboPTTT
            // 
            cboPTTT.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPTTT.FormattingEnabled = true;
            cboPTTT.Items.AddRange(new object[] { "Tất cả hình thức TT", "Tiền mặt", "Chuyển khoản QR", "Thẻ ngân hàng" });
            cboPTTT.Location = new Point(534, 8);
            cboPTTT.Name = "cboPTTT";
            cboPTTT.Size = new Size(190, 25);
            cboPTTT.TabIndex = 2;
            cboPTTT.SelectedIndexChanged += cboPTTT_SelectedIndexChanged;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(38, 50, 56);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(738, 6);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(140, 28);
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "↻ Làm mới dữ liệu";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpMain.Controls.Add(pnlLeft, 0, 0);
            tlpMain.Controls.Add(pnlRight, 1, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 188);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(10, 2, 10, 10);
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1224, 493);
            tlpMain.TabIndex = 3;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.Controls.Add(dgvHoaDon);
            pnlLeft.Controls.Add(lblGridHeader);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(14, 6);
            pnlLeft.Margin = new Padding(4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(10);
            pnlLeft.Size = new Size(690, 473);
            pnlLeft.TabIndex = 0;
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.AllowUserToDeleteRows = false;
            dgvHoaDon.AllowUserToResizeRows = false;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.BackgroundColor = Color.White;
            dgvHoaDon.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(236, 239, 241);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dgvHoaDon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHoaDon.ColumnHeadersHeight = 34;
            dgvHoaDon.Columns.AddRange(new DataGridViewColumn[] { colMaHoaDon, colTenBan, colThoiGian, colTenKhach, colTongTien, colTrangThai });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(255, 243, 224);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvHoaDon.DefaultCellStyle = dataGridViewCellStyle4;
            dgvHoaDon.Dock = DockStyle.Fill;
            dgvHoaDon.EnableHeadersVisualStyles = false;
            dgvHoaDon.Location = new Point(10, 38);
            dgvHoaDon.MultiSelect = false;
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.RowHeadersVisible = false;
            dgvHoaDon.RowTemplate.Height = 34;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.Size = new Size(670, 425);
            dgvHoaDon.TabIndex = 0;
            dgvHoaDon.SelectionChanged += DgvHoaDon_SelectionChanged;
            // 
            // colMaHoaDon
            // 
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            colMaHoaDon.DefaultCellStyle = dataGridViewCellStyle2;
            colMaHoaDon.FillWeight = 16F;
            colMaHoaDon.HeaderText = "Mã HĐ";
            colMaHoaDon.Name = "colMaHoaDon";
            colMaHoaDon.ReadOnly = true;
            // 
            // colTenBan
            // 
            colTenBan.FillWeight = 14F;
            colTenBan.HeaderText = "Bàn";
            colTenBan.Name = "colTenBan";
            colTenBan.ReadOnly = true;
            // 
            // colThoiGian
            // 
            colThoiGian.FillWeight = 18F;
            colThoiGian.HeaderText = "Giờ vào / ra";
            colThoiGian.Name = "colThoiGian";
            colThoiGian.ReadOnly = true;
            // 
            // colTenKhach
            // 
            colTenKhach.FillWeight = 18F;
            colTenKhach.HeaderText = "Khách hàng";
            colTenKhach.Name = "colTenKhach";
            colTenKhach.ReadOnly = true;
            // 
            // colTongTien
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle3.Format = "N0";
            colTongTien.DefaultCellStyle = dataGridViewCellStyle3;
            colTongTien.FillWeight = 17F;
            colTongTien.HeaderText = "Tổng tiền";
            colTongTien.Name = "colTongTien";
            colTongTien.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.FillWeight = 17F;
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // lblGridHeader
            // 
            lblGridHeader.Dock = DockStyle.Top;
            lblGridHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGridHeader.ForeColor = Color.FromArgb(38, 50, 56);
            lblGridHeader.Location = new Point(10, 10);
            lblGridHeader.Name = "lblGridHeader";
            lblGridHeader.Size = new Size(670, 28);
            lblGridHeader.TabIndex = 1;
            lblGridHeader.Text = "DANH SÁCH HÓA ĐƠN (Bấm vào từng dòng để xem chi tiết)";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(dgvChiTiet);
            pnlRight.Controls.Add(pnlBottom);
            pnlRight.Controls.Add(pnlTopInfo);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(712, 6);
            pnlRight.Margin = new Padding(4);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(12);
            pnlRight.Size = new Size(498, 473);
            pnlRight.TabIndex = 1;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AllowUserToResizeRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(236, 239, 241);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = SystemColors.WindowText;
            dgvChiTiet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvChiTiet.ColumnHeadersHeight = 32;
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colTenMon, colSoLuong, colDonGia, colThanhTien });
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.Location = new Point(12, 70);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowTemplate.Height = 32;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(474, 226);
            dgvChiTiet.TabIndex = 0;
            // 
            // colTenMon
            // 
            colTenMon.FillWeight = 48F;
            colTenMon.HeaderText = "Tên món";
            colTenMon.Name = "colTenMon";
            colTenMon.ReadOnly = true;
            // 
            // colSoLuong
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoLuong.DefaultCellStyle = dataGridViewCellStyle6;
            colSoLuong.FillWeight = 12F;
            colSoLuong.HeaderText = "SL";
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            // 
            // colDonGia
            // 
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "N0";
            colDonGia.DefaultCellStyle = dataGridViewCellStyle7;
            colDonGia.FillWeight = 20F;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colThanhTien
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle8.Format = "N0";
            colThanhTien.DefaultCellStyle = dataGridViewCellStyle8;
            colThanhTien.FillWeight = 20F;
            colThanhTien.HeaderText = "T.Tiền";
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(btnInLaiBill);
            pnlBottom.Controls.Add(lblDetTongCong);
            pnlBottom.Controls.Add(lblDetVAT);
            pnlBottom.Controls.Add(lblDetGiamGia);
            pnlBottom.Controls.Add(lblDetTamTinh);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(12, 296);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(0, 8, 0, 0);
            pnlBottom.Size = new Size(474, 165);
            pnlBottom.TabIndex = 1;
            // 
            // btnInLaiBill
            // 
            btnInLaiBill.BackColor = Color.FromArgb(38, 50, 56);
            btnInLaiBill.Cursor = Cursors.Hand;
            btnInLaiBill.Dock = DockStyle.Bottom;
            btnInLaiBill.Enabled = false;
            btnInLaiBill.FlatAppearance.BorderSize = 0;
            btnInLaiBill.FlatStyle = FlatStyle.Flat;
            btnInLaiBill.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnInLaiBill.ForeColor = Color.White;
            btnInLaiBill.Location = new Point(0, 119);
            btnInLaiBill.Name = "btnInLaiBill";
            btnInLaiBill.Size = new Size(474, 46);
            btnInLaiBill.TabIndex = 0;
            btnInLaiBill.Text = "🖨 IN LẠI HÓA ĐƠN NHIỆT (K80)";
            btnInLaiBill.UseVisualStyleBackColor = false;
            btnInLaiBill.Click += btnInLaiBill_Click;
            // 
            // lblDetTongCong
            // 
            lblDetTongCong.Dock = DockStyle.Top;
            lblDetTongCong.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDetTongCong.ForeColor = Color.FromArgb(230, 81, 0);
            lblDetTongCong.Location = new Point(0, 74);
            lblDetTongCong.Name = "lblDetTongCong";
            lblDetTongCong.Size = new Size(474, 34);
            lblDetTongCong.TabIndex = 1;
            lblDetTongCong.Text = "TỔNG CỘNG: 0 đ";
            lblDetTongCong.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetVAT
            // 
            lblDetVAT.Dock = DockStyle.Top;
            lblDetVAT.ForeColor = Color.DimGray;
            lblDetVAT.Location = new Point(0, 52);
            lblDetVAT.Name = "lblDetVAT";
            lblDetVAT.Size = new Size(474, 22);
            lblDetVAT.TabIndex = 2;
            lblDetVAT.Text = "Thuế VAT (8%): 0 đ";
            lblDetVAT.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetGiamGia
            // 
            lblDetGiamGia.Dock = DockStyle.Top;
            lblDetGiamGia.ForeColor = Color.FromArgb(46, 125, 50);
            lblDetGiamGia.Location = new Point(0, 30);
            lblDetGiamGia.Name = "lblDetGiamGia";
            lblDetGiamGia.Size = new Size(474, 22);
            lblDetGiamGia.TabIndex = 3;
            lblDetGiamGia.Text = "Giảm giá: - 0 đ";
            lblDetGiamGia.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDetTamTinh
            // 
            lblDetTamTinh.Dock = DockStyle.Top;
            lblDetTamTinh.Location = new Point(0, 8);
            lblDetTamTinh.Name = "lblDetTamTinh";
            lblDetTamTinh.Size = new Size(474, 22);
            lblDetTamTinh.TabIndex = 4;
            lblDetTamTinh.Text = "Tạm tính: 0 đ";
            lblDetTamTinh.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlTopInfo
            // 
            pnlTopInfo.BackColor = Color.FromArgb(230, 81, 0);
            pnlTopInfo.Controls.Add(lblDetailHeader);
            pnlTopInfo.Controls.Add(lblDetailSub);
            pnlTopInfo.Dock = DockStyle.Top;
            pnlTopInfo.Location = new Point(12, 12);
            pnlTopInfo.Name = "pnlTopInfo";
            pnlTopInfo.Padding = new Padding(10, 6, 10, 6);
            pnlTopInfo.Size = new Size(474, 58);
            pnlTopInfo.TabIndex = 2;
            // 
            // lblDetailHeader
            // 
            lblDetailHeader.Dock = DockStyle.Top;
            lblDetailHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblDetailHeader.ForeColor = Color.White;
            lblDetailHeader.Location = new Point(10, 6);
            lblDetailHeader.Name = "lblDetailHeader";
            lblDetailHeader.Size = new Size(454, 24);
            lblDetailHeader.TabIndex = 0;
            lblDetailHeader.Text = "CHI TIẾT HÓA ĐƠN";
            // 
            // lblDetailSub
            // 
            lblDetailSub.Dock = DockStyle.Bottom;
            lblDetailSub.Font = new Font("Segoe UI", 8.5F);
            lblDetailSub.ForeColor = Color.FromArgb(255, 235, 238);
            lblDetailSub.Location = new Point(10, 32);
            lblDetailSub.Name = "lblDetailSub";
            lblDetailSub.Size = new Size(454, 20);
            lblDetailSub.TabIndex = 1;
            lblDetailSub.Text = "Chọn một hóa đơn bên trái để xem danh sách món";
            // 
            // FormHoaDon
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1224, 681);
            Controls.Add(tlpMain);
            Controls.Add(pnlFilter);
            Controls.Add(tlpKpi);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9.5F);
            Name = "FormHoaDon";
            StartPosition = FormStartPosition.CenterParent;
            Text = "DOKKI POS - QUẢN LÝ HÓA ĐƠN & LỊCH SỬ DOANH THU";
            Load += FormHoaDon_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            tlpKpi.ResumeLayout(false);
            pnlCard1.ResumeLayout(false);
            pnlCard2.ResumeLayout(false);
            pnlCard3.ResumeLayout(false);
            pnlCard4.ResumeLayout(false);
            pnlFilter.ResumeLayout(false);
            pnlFilterInner.ResumeLayout(false);
            pnlFilterInner.PerformLayout();
            tlpMain.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            pnlBottom.ResumeLayout(false);
            pnlTopInfo.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}