using System;
using System.Drawing;
using System.Windows.Forms;

namespace order
{
    partial class FormThanhToan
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
        private Label lblHeader;
        private Label lblThuNgan;
        private TableLayoutPanel tlpBody;

        // Cột trái
        private Panel pnlLeft;
        private Label lblTitleLeft;
        private DataGridView dgvChiTiet;
        private DataGridViewTextBoxColumn colTenMon;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colThanhTien;
        private Panel pnlBottomLeft;
        private Button btnXemBill;

        // Cột phải
        private Panel pnlRight;
        private Panel pnlCustomer;
        private Label lblKhach;
        private TextBox txtTenKhach;
        private Label lblKM;
        private ComboBox cboGiamGia;

        private Panel pnlSummary;
        private Label lblTitleTamTinh;
        private Label lblValTamTinh;
        private Label lblTitleGiamGia;
        private Label lblValGiamGia;
        private Label lblTitleVAT;
        private Label lblValVAT;
        private Label lblTitleTongCong;
        private Label lblValTongCong;

        private Panel pnlMethod;
        private Label lblMethod;
        private TableLayoutPanel tlpPTTT;
        private Button btnPTTT_TienMat;
        private Button btnPTTT_ChuyenKhoan;
        private Button btnPTTT_The;

        private Panel pnlInputContainer;
        private Panel pnlTienMat;
        private Label lblKhachDua;
        private TextBox txtKhachDua;
        private FlowLayoutPanel flpQuickCash;
        private Button btnDuTien;
        private Button btn200k;
        private Button btn500k;
        private Button btn1000k;
        private Button btn1500k;
        private Button btn2000k;
        private Label lblTienThuaTitle;
        private Label lblValTienThua;

        private Panel pnlChuyenKhoan;
        private Label lblQRInfo;

        private Panel pnlBottom;
        private Button btnHuy;
        private Button btnXacNhan;

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pnlTop = new Panel();
            lblHeader = new Label();
            lblThuNgan = new Label();
            tlpBody = new TableLayoutPanel();
            pnlLeft = new Panel();
            dgvChiTiet = new DataGridView();
            colTenMon = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            pnlBottomLeft = new Panel();
            btnXemBill = new Button();
            lblTitleLeft = new Label();
            pnlRight = new Panel();
            pnlInputContainer = new Panel();
            pnlTienMat = new Panel();
            lblKhachDua = new Label();
            txtKhachDua = new TextBox();
            flpQuickCash = new FlowLayoutPanel();
            btnDuTien = new Button();
            btn200k = new Button();
            btn500k = new Button();
            btn1000k = new Button();
            btn1500k = new Button();
            btn2000k = new Button();
            lblTienThuaTitle = new Label();
            lblValTienThua = new Label();
            pnlChuyenKhoan = new Panel();
            lblQRInfo = new Label();
            pnlMethod = new Panel();
            lblMethod = new Label();
            tlpPTTT = new TableLayoutPanel();
            btnPTTT_TienMat = new Button();
            btnPTTT_ChuyenKhoan = new Button();
            btnPTTT_The = new Button();
            pnlSummary = new Panel();
            lblTitleTamTinh = new Label();
            lblValTamTinh = new Label();
            lblTitleGiamGia = new Label();
            lblValGiamGia = new Label();
            lblTitleVAT = new Label();
            lblValVAT = new Label();
            lblTitleTongCong = new Label();
            lblValTongCong = new Label();
            pnlCustomer = new Panel();
            lblKhach = new Label();
            txtTenKhach = new TextBox();
            lblKM = new Label();
            cboGiamGia = new ComboBox();
            pnlBottom = new Panel();
            btnHuy = new Button();
            btnXacNhan = new Button();
            pnlTop.SuspendLayout();
            tlpBody.SuspendLayout();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            pnlBottomLeft.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlInputContainer.SuspendLayout();
            pnlTienMat.SuspendLayout();
            flpQuickCash.SuspendLayout();
            pnlChuyenKhoan.SuspendLayout();
            pnlMethod.SuspendLayout();
            tlpPTTT.SuspendLayout();
            pnlSummary.SuspendLayout();
            pnlCustomer.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(38, 50, 56);
            pnlTop.Controls.Add(lblHeader);
            pnlTop.Controls.Add(lblThuNgan);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(16, 0, 16, 0);
            pnlTop.Size = new Size(924, 54);
            pnlTop.TabIndex = 1;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Dock = DockStyle.Left;
            lblHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(16, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(221, 21);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "THANH TOÁN & IN HÓA ĐƠN";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblThuNgan
            // 
            lblThuNgan.AutoSize = true;
            lblThuNgan.Dock = DockStyle.Right;
            lblThuNgan.ForeColor = Color.LightGray;
            lblThuNgan.Location = new Point(781, 0);
            lblThuNgan.Name = "lblThuNgan";
            lblThuNgan.Size = new Size(127, 17);
            lblThuNgan.TabIndex = 1;
            lblThuNgan.Text = "Thu ngân: Nhân viên";
            lblThuNgan.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tlpBody
            // 
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            tlpBody.Controls.Add(pnlLeft, 0, 0);
            tlpBody.Controls.Add(pnlRight, 1, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Location = new Point(0, 54);
            tlpBody.Name = "tlpBody";
            tlpBody.Padding = new Padding(10);
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.Size = new Size(924, 547);
            tlpBody.TabIndex = 0;
            // 
            // pnlLeft
            // 
            pnlLeft.BackColor = Color.White;
            pnlLeft.Controls.Add(dgvChiTiet);
            pnlLeft.Controls.Add(pnlBottomLeft);
            pnlLeft.Controls.Add(lblTitleLeft);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(14, 14);
            pnlLeft.Margin = new Padding(4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Padding = new Padding(12);
            pnlLeft.Size = new Size(407, 519);
            pnlLeft.TabIndex = 0;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AllowUserToResizeRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(236, 239, 241);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dgvChiTiet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvChiTiet.ColumnHeadersHeight = 32;
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colTenMon, colSoLuong, colDonGia, colThanhTien });
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.Location = new Point(12, 40);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowTemplate.Height = 32;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(383, 417);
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
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoLuong.DefaultCellStyle = dataGridViewCellStyle2;
            colSoLuong.FillWeight = 14F;
            colSoLuong.HeaderText = "SL";
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            // 
            // colDonGia
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N0";
            colDonGia.DefaultCellStyle = dataGridViewCellStyle3;
            colDonGia.FillWeight = 19F;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colThanhTien
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle4.Format = "N0";
            colThanhTien.DefaultCellStyle = dataGridViewCellStyle4;
            colThanhTien.FillWeight = 19F;
            colThanhTien.HeaderText = "T.Tiền";
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // pnlBottomLeft
            // 
            pnlBottomLeft.Controls.Add(btnXemBill);
            pnlBottomLeft.Dock = DockStyle.Bottom;
            pnlBottomLeft.Location = new Point(12, 457);
            pnlBottomLeft.Name = "pnlBottomLeft";
            pnlBottomLeft.Padding = new Padding(0, 8, 0, 0);
            pnlBottomLeft.Size = new Size(383, 50);
            pnlBottomLeft.TabIndex = 1;
            // 
            // btnXemBill
            // 
            btnXemBill.BackColor = Color.FromArgb(55, 71, 79);
            btnXemBill.Cursor = Cursors.Hand;
            btnXemBill.Dock = DockStyle.Fill;
            btnXemBill.FlatAppearance.BorderSize = 0;
            btnXemBill.FlatStyle = FlatStyle.Flat;
            btnXemBill.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXemBill.ForeColor = Color.White;
            btnXemBill.Location = new Point(0, 8);
            btnXemBill.Name = "btnXemBill";
            btnXemBill.Size = new Size(383, 42);
            btnXemBill.TabIndex = 0;
            btnXemBill.Text = "🖨 XEM TRƯỚC BILL IN NHIỆT (K80)";
            btnXemBill.UseVisualStyleBackColor = false;
            btnXemBill.Click += btnXemBill_Click;
            // 
            // lblTitleLeft
            // 
            lblTitleLeft.Dock = DockStyle.Top;
            lblTitleLeft.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTitleLeft.ForeColor = Color.FromArgb(38, 50, 56);
            lblTitleLeft.Location = new Point(12, 12);
            lblTitleLeft.Name = "lblTitleLeft";
            lblTitleLeft.Size = new Size(383, 28);
            lblTitleLeft.TabIndex = 2;
            lblTitleLeft.Text = "CHI TIẾT MÓN ĐÃ GỌI";
            // 
            // pnlRight
            // 
            pnlRight.BackColor = Color.White;
            pnlRight.Controls.Add(pnlInputContainer);
            pnlRight.Controls.Add(pnlMethod);
            pnlRight.Controls.Add(pnlSummary);
            pnlRight.Controls.Add(pnlCustomer);
            pnlRight.Controls.Add(pnlBottom);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(429, 14);
            pnlRight.Margin = new Padding(4);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(14);
            pnlRight.Size = new Size(481, 519);
            pnlRight.TabIndex = 1;
            // 
            // pnlInputContainer
            // 
            pnlInputContainer.Controls.Add(pnlTienMat);
            pnlInputContainer.Controls.Add(pnlChuyenKhoan);
            pnlInputContainer.Dock = DockStyle.Fill;
            pnlInputContainer.Location = new Point(14, 290);
            pnlInputContainer.Name = "pnlInputContainer";
            pnlInputContainer.Padding = new Padding(0, 4, 0, 4);
            pnlInputContainer.Size = new Size(453, 161);
            pnlInputContainer.TabIndex = 0;
            // 
            // pnlTienMat
            // 
            pnlTienMat.Controls.Add(lblKhachDua);
            pnlTienMat.Controls.Add(txtKhachDua);
            pnlTienMat.Controls.Add(flpQuickCash);
            pnlTienMat.Controls.Add(lblTienThuaTitle);
            pnlTienMat.Controls.Add(lblValTienThua);
            pnlTienMat.Dock = DockStyle.Fill;
            pnlTienMat.Location = new Point(0, 4);
            pnlTienMat.Name = "pnlTienMat";
            pnlTienMat.Size = new Size(453, 153);
            pnlTienMat.TabIndex = 0;
            // 
            // lblKhachDua
            // 
            lblKhachDua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKhachDua.Location = new Point(0, 8);
            lblKhachDua.Name = "lblKhachDua";
            lblKhachDua.Size = new Size(145, 28);
            lblKhachDua.TabIndex = 0;
            lblKhachDua.Text = "Tiền khách đưa (VNĐ):";
            // 
            // txtKhachDua
            // 
            txtKhachDua.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtKhachDua.ForeColor = Color.FromArgb(38, 50, 56);
            txtKhachDua.Location = new Point(150, 5);
            txtKhachDua.Name = "txtKhachDua";
            txtKhachDua.Size = new Size(300, 31);
            txtKhachDua.TabIndex = 1;
            txtKhachDua.TextAlign = HorizontalAlignment.Right;
            txtKhachDua.TextChanged += TxtKhachDua_TextChanged;
            txtKhachDua.KeyPress += txtKhachDua_KeyPress;
            // 
            // flpQuickCash
            // 
            flpQuickCash.Controls.Add(btnDuTien);
            flpQuickCash.Controls.Add(btn200k);
            flpQuickCash.Controls.Add(btn500k);
            flpQuickCash.Controls.Add(btn1000k);
            flpQuickCash.Controls.Add(btn1500k);
            flpQuickCash.Controls.Add(btn2000k);
            flpQuickCash.Location = new Point(0, 44);
            flpQuickCash.Name = "flpQuickCash";
            flpQuickCash.Size = new Size(455, 36);
            flpQuickCash.TabIndex = 2;
            // 
            // btnDuTien
            // 
            btnDuTien.BackColor = Color.FromArgb(232, 245, 233);
            btnDuTien.Cursor = Cursors.Hand;
            btnDuTien.FlatStyle = FlatStyle.Flat;
            btnDuTien.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnDuTien.ForeColor = Color.FromArgb(46, 125, 50);
            btnDuTien.Location = new Point(3, 3);
            btnDuTien.Name = "btnDuTien";
            btnDuTien.Size = new Size(80, 30);
            btnDuTien.TabIndex = 0;
            btnDuTien.Text = "Đủ tiền";
            btnDuTien.UseVisualStyleBackColor = false;
            btnDuTien.Click += btnDuTien_Click;
            // 
            // btn200k
            // 
            btn200k.BackColor = Color.FromArgb(236, 239, 241);
            btn200k.Cursor = Cursors.Hand;
            btn200k.FlatStyle = FlatStyle.Flat;
            btn200k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn200k.Location = new Point(89, 3);
            btn200k.Name = "btn200k";
            btn200k.Size = new Size(68, 30);
            btn200k.TabIndex = 1;
            btn200k.Tag = "200000";
            btn200k.Text = "200k";
            btn200k.UseVisualStyleBackColor = false;
            btn200k.Click += btnQuickCash_Click;
            // 
            // btn500k
            // 
            btn500k.BackColor = Color.FromArgb(236, 239, 241);
            btn500k.Cursor = Cursors.Hand;
            btn500k.FlatStyle = FlatStyle.Flat;
            btn500k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn500k.Location = new Point(163, 3);
            btn500k.Name = "btn500k";
            btn500k.Size = new Size(68, 30);
            btn500k.TabIndex = 2;
            btn500k.Tag = "500000";
            btn500k.Text = "500k";
            btn500k.UseVisualStyleBackColor = false;
            btn500k.Click += btnQuickCash_Click;
            // 
            // btn1000k
            // 
            btn1000k.BackColor = Color.FromArgb(236, 239, 241);
            btn1000k.Cursor = Cursors.Hand;
            btn1000k.FlatStyle = FlatStyle.Flat;
            btn1000k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn1000k.Location = new Point(237, 3);
            btn1000k.Name = "btn1000k";
            btn1000k.Size = new Size(68, 30);
            btn1000k.TabIndex = 3;
            btn1000k.Tag = "1000000";
            btn1000k.Text = "1,000k";
            btn1000k.UseVisualStyleBackColor = false;
            btn1000k.Click += btnQuickCash_Click;
            // 
            // btn1500k
            // 
            btn1500k.BackColor = Color.FromArgb(236, 239, 241);
            btn1500k.Cursor = Cursors.Hand;
            btn1500k.FlatStyle = FlatStyle.Flat;
            btn1500k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn1500k.Location = new Point(311, 3);
            btn1500k.Name = "btn1500k";
            btn1500k.Size = new Size(68, 30);
            btn1500k.TabIndex = 4;
            btn1500k.Tag = "1500000";
            btn1500k.Text = "1,500k";
            btn1500k.UseVisualStyleBackColor = false;
            btn1500k.Click += btnQuickCash_Click;
            // 
            // btn2000k
            // 
            btn2000k.BackColor = Color.FromArgb(236, 239, 241);
            btn2000k.Cursor = Cursors.Hand;
            btn2000k.FlatStyle = FlatStyle.Flat;
            btn2000k.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn2000k.Location = new Point(3, 39);
            btn2000k.Name = "btn2000k";
            btn2000k.Size = new Size(68, 30);
            btn2000k.TabIndex = 5;
            btn2000k.Tag = "2000000";
            btn2000k.Text = "2,000k";
            btn2000k.UseVisualStyleBackColor = false;
            btn2000k.Click += btnQuickCash_Click;
            // 
            // lblTienThuaTitle
            // 
            lblTienThuaTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTienThuaTitle.Location = new Point(0, 90);
            lblTienThuaTitle.Name = "lblTienThuaTitle";
            lblTienThuaTitle.Size = new Size(165, 30);
            lblTienThuaTitle.TabIndex = 3;
            lblTienThuaTitle.Text = "Tiền thừa trả khách:";
            // 
            // lblValTienThua
            // 
            lblValTienThua.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblValTienThua.ForeColor = Color.FromArgb(46, 125, 50);
            lblValTienThua.Location = new Point(170, 88);
            lblValTienThua.Name = "lblValTienThua";
            lblValTienThua.Size = new Size(280, 32);
            lblValTienThua.TabIndex = 4;
            lblValTienThua.Text = "0 đ";
            lblValTienThua.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlChuyenKhoan
            // 
            pnlChuyenKhoan.BackColor = Color.FromArgb(227, 242, 253);
            pnlChuyenKhoan.BorderStyle = BorderStyle.FixedSingle;
            pnlChuyenKhoan.Controls.Add(lblQRInfo);
            pnlChuyenKhoan.Dock = DockStyle.Fill;
            pnlChuyenKhoan.Location = new Point(0, 4);
            pnlChuyenKhoan.Name = "pnlChuyenKhoan";
            pnlChuyenKhoan.Padding = new Padding(12);
            pnlChuyenKhoan.Size = new Size(453, 153);
            pnlChuyenKhoan.TabIndex = 1;
            pnlChuyenKhoan.Visible = false;
            // 
            // lblQRInfo
            // 
            lblQRInfo.Dock = DockStyle.Fill;
            lblQRInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblQRInfo.ForeColor = Color.FromArgb(13, 71, 161);
            lblQRInfo.Location = new Point(12, 12);
            lblQRInfo.Name = "lblQRInfo";
            lblQRInfo.Size = new Size(427, 127);
            lblQRInfo.TabIndex = 0;
            lblQRInfo.Text = "THANH TOÁN CHUYỂN KHOẢN / QUẸT THẺ\r\n\r\nNgân hàng: VIETCOMBANK - STK: 9988776655\r\nChủ TK: DOKKI BUFFET VIETNAM";
            lblQRInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMethod
            // 
            pnlMethod.Controls.Add(lblMethod);
            pnlMethod.Controls.Add(tlpPTTT);
            pnlMethod.Dock = DockStyle.Top;
            pnlMethod.Location = new Point(14, 222);
            pnlMethod.Name = "pnlMethod";
            pnlMethod.Padding = new Padding(0, 10, 0, 6);
            pnlMethod.Size = new Size(453, 68);
            pnlMethod.TabIndex = 1;
            // 
            // lblMethod
            // 
            lblMethod.Dock = DockStyle.Top;
            lblMethod.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMethod.Location = new Point(0, 10);
            lblMethod.Name = "lblMethod";
            lblMethod.Size = new Size(453, 20);
            lblMethod.TabIndex = 0;
            lblMethod.Text = "Phương thức thanh toán:";
            // 
            // tlpPTTT
            // 
            tlpPTTT.ColumnCount = 3;
            tlpPTTT.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
            tlpPTTT.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
            tlpPTTT.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.4F));
            tlpPTTT.Controls.Add(btnPTTT_TienMat, 0, 0);
            tlpPTTT.Controls.Add(btnPTTT_ChuyenKhoan, 1, 0);
            tlpPTTT.Controls.Add(btnPTTT_The, 2, 0);
            tlpPTTT.Dock = DockStyle.Bottom;
            tlpPTTT.Location = new Point(0, 28);
            tlpPTTT.Name = "tlpPTTT";
            tlpPTTT.RowCount = 1;
            tlpPTTT.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPTTT.Size = new Size(453, 34);
            tlpPTTT.TabIndex = 1;
            // 
            // btnPTTT_TienMat
            // 
            btnPTTT_TienMat.BackColor = Color.FromArgb(38, 50, 56);
            btnPTTT_TienMat.Cursor = Cursors.Hand;
            btnPTTT_TienMat.Dock = DockStyle.Fill;
            btnPTTT_TienMat.FlatAppearance.BorderSize = 0;
            btnPTTT_TienMat.FlatStyle = FlatStyle.Flat;
            btnPTTT_TienMat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPTTT_TienMat.ForeColor = Color.White;
            btnPTTT_TienMat.Location = new Point(2, 0);
            btnPTTT_TienMat.Margin = new Padding(2, 0, 2, 0);
            btnPTTT_TienMat.Name = "btnPTTT_TienMat";
            btnPTTT_TienMat.Size = new Size(146, 34);
            btnPTTT_TienMat.TabIndex = 0;
            btnPTTT_TienMat.Text = "💵 Tiền mặt";
            btnPTTT_TienMat.UseVisualStyleBackColor = false;
            btnPTTT_TienMat.Click += btnPTTT_TienMat_Click;
            // 
            // btnPTTT_ChuyenKhoan
            // 
            btnPTTT_ChuyenKhoan.BackColor = Color.FromArgb(236, 239, 241);
            btnPTTT_ChuyenKhoan.Cursor = Cursors.Hand;
            btnPTTT_ChuyenKhoan.Dock = DockStyle.Fill;
            btnPTTT_ChuyenKhoan.FlatAppearance.BorderSize = 0;
            btnPTTT_ChuyenKhoan.FlatStyle = FlatStyle.Flat;
            btnPTTT_ChuyenKhoan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPTTT_ChuyenKhoan.ForeColor = Color.FromArgb(38, 50, 56);
            btnPTTT_ChuyenKhoan.Location = new Point(152, 0);
            btnPTTT_ChuyenKhoan.Margin = new Padding(2, 0, 2, 0);
            btnPTTT_ChuyenKhoan.Name = "btnPTTT_ChuyenKhoan";
            btnPTTT_ChuyenKhoan.Size = new Size(146, 34);
            btnPTTT_ChuyenKhoan.TabIndex = 1;
            btnPTTT_ChuyenKhoan.Text = "🏦 Chuyển khoản / QR";
            btnPTTT_ChuyenKhoan.UseVisualStyleBackColor = false;
            btnPTTT_ChuyenKhoan.Click += btnPTTT_ChuyenKhoan_Click;
            // 
            // btnPTTT_The
            // 
            btnPTTT_The.BackColor = Color.FromArgb(236, 239, 241);
            btnPTTT_The.Cursor = Cursors.Hand;
            btnPTTT_The.Dock = DockStyle.Fill;
            btnPTTT_The.FlatAppearance.BorderSize = 0;
            btnPTTT_The.FlatStyle = FlatStyle.Flat;
            btnPTTT_The.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPTTT_The.ForeColor = Color.FromArgb(38, 50, 56);
            btnPTTT_The.Location = new Point(302, 0);
            btnPTTT_The.Margin = new Padding(2, 0, 2, 0);
            btnPTTT_The.Name = "btnPTTT_The";
            btnPTTT_The.Size = new Size(149, 34);
            btnPTTT_The.TabIndex = 2;
            btnPTTT_The.Text = "💳 Quẹt thẻ";
            btnPTTT_The.UseVisualStyleBackColor = false;
            btnPTTT_The.Click += btnPTTT_The_Click;
            // 
            // pnlSummary
            // 
            pnlSummary.BackColor = Color.FromArgb(255, 248, 225);
            pnlSummary.BorderStyle = BorderStyle.FixedSingle;
            pnlSummary.Controls.Add(lblTitleTamTinh);
            pnlSummary.Controls.Add(lblValTamTinh);
            pnlSummary.Controls.Add(lblTitleGiamGia);
            pnlSummary.Controls.Add(lblValGiamGia);
            pnlSummary.Controls.Add(lblTitleVAT);
            pnlSummary.Controls.Add(lblValVAT);
            pnlSummary.Controls.Add(lblTitleTongCong);
            pnlSummary.Controls.Add(lblValTongCong);
            pnlSummary.Dock = DockStyle.Top;
            pnlSummary.Location = new Point(14, 90);
            pnlSummary.Name = "pnlSummary";
            pnlSummary.Padding = new Padding(12, 8, 12, 8);
            pnlSummary.Size = new Size(453, 132);
            pnlSummary.TabIndex = 2;
            // 
            // lblTitleTamTinh
            // 
            lblTitleTamTinh.Font = new Font("Segoe UI", 9.5F);
            lblTitleTamTinh.ForeColor = Color.FromArgb(66, 66, 66);
            lblTitleTamTinh.Location = new Point(12, 8);
            lblTitleTamTinh.Name = "lblTitleTamTinh";
            lblTitleTamTinh.Size = new Size(190, 22);
            lblTitleTamTinh.TabIndex = 0;
            lblTitleTamTinh.Text = "Tạm tính tiền món:";
            // 
            // lblValTamTinh
            // 
            lblValTamTinh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValTamTinh.ForeColor = Color.FromArgb(38, 50, 56);
            lblValTamTinh.Location = new Point(205, 8);
            lblValTamTinh.Name = "lblValTamTinh";
            lblValTamTinh.Size = new Size(230, 22);
            lblValTamTinh.TabIndex = 1;
            lblValTamTinh.Text = "0 đ";
            lblValTamTinh.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTitleGiamGia
            // 
            lblTitleGiamGia.Font = new Font("Segoe UI", 9.5F);
            lblTitleGiamGia.ForeColor = Color.FromArgb(66, 66, 66);
            lblTitleGiamGia.Location = new Point(12, 34);
            lblTitleGiamGia.Name = "lblTitleGiamGia";
            lblTitleGiamGia.Size = new Size(190, 22);
            lblTitleGiamGia.TabIndex = 2;
            lblTitleGiamGia.Text = "Giảm giá ưu đãi:";
            // 
            // lblValGiamGia
            // 
            lblValGiamGia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValGiamGia.ForeColor = Color.FromArgb(38, 50, 56);
            lblValGiamGia.Location = new Point(205, 34);
            lblValGiamGia.Name = "lblValGiamGia";
            lblValGiamGia.Size = new Size(230, 22);
            lblValGiamGia.TabIndex = 3;
            lblValGiamGia.Text = "- 0 đ";
            lblValGiamGia.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTitleVAT
            // 
            lblTitleVAT.Font = new Font("Segoe UI", 9.5F);
            lblTitleVAT.ForeColor = Color.FromArgb(66, 66, 66);
            lblTitleVAT.Location = new Point(12, 60);
            lblTitleVAT.Name = "lblTitleVAT";
            lblTitleVAT.Size = new Size(190, 22);
            lblTitleVAT.TabIndex = 4;
            lblTitleVAT.Text = "Thuế VAT (8%):";
            // 
            // lblValVAT
            // 
            lblValVAT.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValVAT.ForeColor = Color.FromArgb(38, 50, 56);
            lblValVAT.Location = new Point(205, 60);
            lblValVAT.Name = "lblValVAT";
            lblValVAT.Size = new Size(230, 22);
            lblValVAT.TabIndex = 5;
            lblValVAT.Text = "0 đ";
            lblValVAT.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTitleTongCong
            // 
            lblTitleTongCong.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTitleTongCong.ForeColor = Color.FromArgb(38, 50, 56);
            lblTitleTongCong.Location = new Point(12, 90);
            lblTitleTongCong.Name = "lblTitleTongCong";
            lblTitleTongCong.Size = new Size(190, 30);
            lblTitleTongCong.TabIndex = 6;
            lblTitleTongCong.Text = "KHÁCH CẦN TRẢ:";
            // 
            // lblValTongCong
            // 
            lblValTongCong.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblValTongCong.ForeColor = Color.FromArgb(230, 81, 0);
            lblValTongCong.Location = new Point(205, 88);
            lblValTongCong.Name = "lblValTongCong";
            lblValTongCong.Size = new Size(230, 32);
            lblValTongCong.TabIndex = 7;
            lblValTongCong.Text = "0 đ";
            lblValTongCong.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlCustomer
            // 
            pnlCustomer.Controls.Add(lblKhach);
            pnlCustomer.Controls.Add(txtTenKhach);
            pnlCustomer.Controls.Add(lblKM);
            pnlCustomer.Controls.Add(cboGiamGia);
            pnlCustomer.Dock = DockStyle.Top;
            pnlCustomer.Location = new Point(14, 14);
            pnlCustomer.Name = "pnlCustomer";
            pnlCustomer.Size = new Size(453, 76);
            pnlCustomer.TabIndex = 3;
            // 
            // lblKhach
            // 
            lblKhach.Location = new Point(0, 4);
            lblKhach.Name = "lblKhach";
            lblKhach.Size = new Size(120, 24);
            lblKhach.TabIndex = 0;
            lblKhach.Text = "Tên khách hàng:";
            // 
            // txtTenKhach
            // 
            txtTenKhach.Location = new Point(125, 2);
            txtTenKhach.Name = "txtTenKhach";
            txtTenKhach.Size = new Size(325, 24);
            txtTenKhach.TabIndex = 1;
            txtTenKhach.Text = "Khách lẻ";
            // 
            // lblKM
            // 
            lblKM.Location = new Point(0, 40);
            lblKM.Name = "lblKM";
            lblKM.Size = new Size(120, 24);
            lblKM.TabIndex = 2;
            lblKM.Text = "Ưu đãi / Giảm giá:";
            // 
            // cboGiamGia
            // 
            cboGiamGia.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGiamGia.Items.AddRange(new object[] { "Không giảm giá (0%)", "Thành viên Dokki (Giảm 5%)", "Khách hàng VIP (Giảm 10%)", "Voucher đối tác (Giảm 15%)", "Ưu đãi đặc biệt (Giảm 20%)" });
            cboGiamGia.Location = new Point(125, 38);
            cboGiamGia.Name = "cboGiamGia";
            cboGiamGia.Size = new Size(325, 25);
            cboGiamGia.TabIndex = 3;
            cboGiamGia.SelectedIndexChanged += cboGiamGia_SelectedIndexChanged;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(btnHuy);
            pnlBottom.Controls.Add(btnXacNhan);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(14, 451);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(0, 6, 0, 0);
            pnlBottom.Size = new Size(453, 54);
            pnlBottom.TabIndex = 4;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(236, 239, 241);
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.Dock = DockStyle.Left;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHuy.Location = new Point(0, 6);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(100, 48);
            btnHuy.TabIndex = 0;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.FromArgb(230, 81, 0);
            btnXacNhan.Cursor = Cursors.Hand;
            btnXacNhan.Dock = DockStyle.Right;
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.FlatStyle = FlatStyle.Flat;
            btnXacNhan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(113, 6);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(340, 48);
            btnXacNhan.TabIndex = 1;
            btnXacNhan.Text = "✔ XÁC NHẬN THANH TOÁN & ĐÓNG BÀN";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += BtnXacNhan_Click;
            // 
            // FormThanhToan
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(924, 601);
            Controls.Add(tlpBody);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormThanhToan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "THANH TOÁN HÓA ĐƠN";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            tlpBody.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            pnlBottomLeft.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlInputContainer.ResumeLayout(false);
            pnlTienMat.ResumeLayout(false);
            pnlTienMat.PerformLayout();
            flpQuickCash.ResumeLayout(false);
            pnlChuyenKhoan.ResumeLayout(false);
            pnlMethod.ResumeLayout(false);
            tlpPTTT.ResumeLayout(false);
            pnlSummary.ResumeLayout(false);
            pnlCustomer.ResumeLayout(false);
            pnlCustomer.PerformLayout();
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}