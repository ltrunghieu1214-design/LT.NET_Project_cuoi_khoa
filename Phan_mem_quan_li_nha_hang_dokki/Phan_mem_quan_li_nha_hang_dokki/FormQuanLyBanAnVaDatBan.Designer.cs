namespace Phan_mem_quan_li_nha_hang_dokki
{
    partial class FormQuanLyBanAnVaDatBan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            headerPanel = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            bodyPanel = new Panel();
            split = new SplitContainer();
            pnlTableContainer = new Panel();
            pnlTables = new FlowLayoutPanel();
            lblTableTitle = new Label();
            pnlBookingContainer = new Panel();
            gridBookings = new DataGridView();
            colCode = new DataGridViewTextBoxColumn();
            colTime = new DataGridViewTextBoxColumn();
            colGuest = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colPax = new DataGridViewTextBoxColumn();
            colTable = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblBookingTitle = new Label();
            toolbarPanel = new Panel();
            lblLegendTitle = new Label();
            lblEmptyCount = new Label();
            lblServingCount = new Label();
            lblBookedCount = new Label();
            btnAddTable = new Button();
            btnAddBooking = new Button();
            headerPanel.SuspendLayout();
            bodyPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            pnlTableContainer.SuspendLayout();
            pnlBookingContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridBookings).BeginInit();
            toolbarPanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(245, 246, 250);
            headerPanel.Controls.Add(lblSubtitle);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(28, 12, 28, 8);
            headerPanel.Size = new Size(1200, 88);
            headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(38, 38, 42);
            lblTitle.Location = new Point(28, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(219, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Bàn ăn & đặt bàn";
            lblTitle.UseMnemonic = false;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10.5F);
            lblSubtitle.ForeColor = Color.FromArgb(105, 105, 112);
            lblSubtitle.Location = new Point(30, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(462, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Theo dõi sơ đồ bàn và lịch hẹn khách hàng — Chi nhánh DOKKI EPU";
            // 
            // bodyPanel
            // 
            bodyPanel.BackColor = Color.FromArgb(245, 246, 250);
            bodyPanel.Controls.Add(split);
            bodyPanel.Controls.Add(toolbarPanel);
            bodyPanel.Dock = DockStyle.Fill;
            bodyPanel.Location = new Point(0, 88);
            bodyPanel.Name = "bodyPanel";
            bodyPanel.Padding = new Padding(28, 6, 28, 20);
            bodyPanel.Size = new Size(1200, 672);
            bodyPanel.TabIndex = 1;
            // 
            // split
            // 
            split.BackColor = Color.FromArgb(235, 237, 242);
            split.Dock = DockStyle.Fill;
            split.IsSplitterFixed = true;
            split.Location = new Point(28, 64);
            split.Name = "split";
            // 
            // split.Panel1
            // 
            split.Panel1.Controls.Add(pnlTableContainer);
            // 
            // split.Panel2
            // 
            split.Panel2.Controls.Add(pnlBookingContainer);
            split.Size = new Size(1144, 588);
            split.SplitterDistance = 540;
            split.SplitterWidth = 14;
            split.TabIndex = 1;
            split.SizeChanged += split_SizeChanged;
            // 
            // pnlTableContainer
            // 
            pnlTableContainer.BackColor = Color.White;
            pnlTableContainer.Controls.Add(pnlTables);
            pnlTableContainer.Controls.Add(lblTableTitle);
            pnlTableContainer.Dock = DockStyle.Fill;
            pnlTableContainer.Location = new Point(0, 0);
            pnlTableContainer.Name = "pnlTableContainer";
            pnlTableContainer.Padding = new Padding(12);
            pnlTableContainer.Size = new Size(580, 588);
            pnlTableContainer.TabIndex = 0;
            // 
            // pnlTables
            // 
            pnlTables.AutoScroll = true;
            pnlTables.BackColor = Color.White;
            pnlTables.Dock = DockStyle.Fill;
            pnlTables.Location = new Point(12, 44);
            pnlTables.Name = "pnlTables";
            pnlTables.Padding = new Padding(6);
            pnlTables.Size = new Size(556, 532);
            pnlTables.TabIndex = 1;
            // 
            // lblTableTitle
            // 
            lblTableTitle.Dock = DockStyle.Top;
            lblTableTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTableTitle.ForeColor = Color.FromArgb(105, 105, 112);
            lblTableTitle.Location = new Point(12, 12);
            lblTableTitle.Name = "lblTableTitle";
            lblTableTitle.Size = new Size(556, 32);
            lblTableTitle.TabIndex = 0;
            lblTableTitle.Text = "SƠ ĐỒ BÀN ĂN (Bấm vào bàn để đổi trạng thái)";
            // 
            // pnlBookingContainer
            // 
            pnlBookingContainer.BackColor = Color.White;
            pnlBookingContainer.Controls.Add(gridBookings);
            pnlBookingContainer.Controls.Add(lblBookingTitle);
            pnlBookingContainer.Dock = DockStyle.Fill;
            pnlBookingContainer.Location = new Point(0, 0);
            pnlBookingContainer.Name = "pnlBookingContainer";
            pnlBookingContainer.Padding = new Padding(12);
            pnlBookingContainer.Size = new Size(550, 588);
            pnlBookingContainer.TabIndex = 0;
            // 
            // gridBookings
            // 
            gridBookings.AllowUserToAddRows = false;
            gridBookings.AllowUserToDeleteRows = false;
            gridBookings.AllowUserToResizeRows = false;
            gridBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridBookings.BackgroundColor = Color.White;
            gridBookings.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(126, 20, 25);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.Padding = new Padding(6, 2, 6, 2);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(126, 20, 25);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            gridBookings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridBookings.ColumnHeadersHeight = 40;
            gridBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridBookings.Columns.AddRange(new DataGridViewColumn[] { colCode, colTime, colGuest, colPhone, colPax, colTable, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(38, 38, 42);
            dataGridViewCellStyle2.Padding = new Padding(6, 2, 6, 2);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 235, 214);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(38, 38, 42);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            gridBookings.DefaultCellStyle = dataGridViewCellStyle2;
            gridBookings.Dock = DockStyle.Fill;
            gridBookings.EnableHeadersVisualStyles = false;
            gridBookings.Font = new Font("Segoe UI", 10F);
            gridBookings.GridColor = Color.FromArgb(235, 235, 238);
            gridBookings.Location = new Point(12, 44);
            gridBookings.MultiSelect = false;
            gridBookings.Name = "gridBookings";
            gridBookings.ReadOnly = true;
            gridBookings.RowHeadersVisible = false;
            gridBookings.RowTemplate.Height = 36;
            gridBookings.ScrollBars = ScrollBars.Both;
            gridBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridBookings.Size = new Size(526, 532);
            gridBookings.TabIndex = 1;
            // 
            // colCode
            // 
            colCode.FillWeight = 62F;
            colCode.HeaderText = "Mã";
            colCode.MinimumWidth = 72;
            colCode.Name = "Code";
            colCode.ReadOnly = true;
            // 
            // colTime
            // 
            colTime.FillWeight = 58F;
            colTime.HeaderText = "Giờ";
            colTime.MinimumWidth = 65;
            colTime.Name = "Time";
            colTime.ReadOnly = true;
            // 
            // colGuest
            // 
            colGuest.FillWeight = 120F;
            colGuest.HeaderText = "Khách hàng";
            colGuest.MinimumWidth = 120;
            colGuest.Name = "Guest";
            colGuest.ReadOnly = true;
            // 
            // colPhone
            // 
            colPhone.FillWeight = 95F;
            colPhone.HeaderText = "Điện thoại";
            colPhone.MinimumWidth = 105;
            colPhone.Name = "Phone";
            colPhone.ReadOnly = true;
            // 
            // colPax
            // 
            colPax.FillWeight = 78F;
            colPax.HeaderText = "Số khách";
            colPax.MinimumWidth = 85;
            colPax.Name = "Pax";
            colPax.ReadOnly = true;
            // 
            // colTable
            // 
            colTable.FillWeight = 68F;
            colTable.HeaderText = "Bàn";
            colTable.MinimumWidth = 75;
            colTable.Name = "Table";
            colTable.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 105F;
            colStatus.HeaderText = "Trạng thái";
            colStatus.MinimumWidth = 115;
            colStatus.Name = "Status";
            colStatus.ReadOnly = true;
            // 
            // lblBookingTitle
            // 
            lblBookingTitle.Dock = DockStyle.Top;
            lblBookingTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBookingTitle.ForeColor = Color.FromArgb(105, 105, 112);
            lblBookingTitle.Location = new Point(12, 12);
            lblBookingTitle.Name = "lblBookingTitle";
            lblBookingTitle.Size = new Size(526, 32);
            lblBookingTitle.TabIndex = 0;
            lblBookingTitle.Text = "DANH SÁCH KHÁCH ĐẶT BÀN TRONG NGÀY";
            // 
            // toolbarPanel
            // 
            toolbarPanel.BackColor = Color.FromArgb(245, 246, 250);
            toolbarPanel.Controls.Add(btnAddBooking);
            toolbarPanel.Controls.Add(btnAddTable);
            toolbarPanel.Controls.Add(lblBookedCount);
            toolbarPanel.Controls.Add(lblServingCount);
            toolbarPanel.Controls.Add(lblEmptyCount);
            toolbarPanel.Controls.Add(lblLegendTitle);
            toolbarPanel.Dock = DockStyle.Top;
            toolbarPanel.Location = new Point(28, 6);
            toolbarPanel.Name = "toolbarPanel";
            toolbarPanel.Size = new Size(1144, 58);
            toolbarPanel.TabIndex = 0;
            // 
            // lblLegendTitle
            // 
            lblLegendTitle.AutoSize = true;
            lblLegendTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLegendTitle.Location = new Point(3, 15);
            lblLegendTitle.Name = "lblLegendTitle";
            lblLegendTitle.Size = new Size(92, 19);
            lblLegendTitle.TabIndex = 0;
            lblLegendTitle.Text = "TRẠNG THÁI:";
            // 
            // lblEmptyCount
            // 
            lblEmptyCount.AutoSize = true;
            lblEmptyCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEmptyCount.ForeColor = Color.FromArgb(46, 155, 92);
            lblEmptyCount.Location = new Point(108, 15);
            lblEmptyCount.Name = "lblEmptyCount";
            lblEmptyCount.Size = new Size(60, 19);
            lblEmptyCount.TabIndex = 1;
            lblEmptyCount.Text = "● Trống";
            // 
            // lblServingCount
            // 
            lblServingCount.AutoSize = true;
            lblServingCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblServingCount.ForeColor = Color.FromArgb(202, 32, 38);
            lblServingCount.Location = new Point(235, 15);
            lblServingCount.Name = "lblServingCount";
            lblServingCount.Size = new Size(115, 19);
            lblServingCount.TabIndex = 2;
            lblServingCount.Text = "● Đang phục vụ";
            // 
            // lblBookedCount
            // 
            lblBookedCount.AutoSize = true;
            lblBookedCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBookedCount.ForeColor = Color.FromArgb(244, 181, 35);
            lblBookedCount.Location = new Point(425, 15);
            lblBookedCount.Name = "lblBookedCount";
            lblBookedCount.Size = new Size(106, 19);
            lblBookedCount.TabIndex = 3;
            lblBookedCount.Text = "● Đã đặt trước";
            // 
            // btnAddTable
            // 
            btnAddTable.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddTable.BackColor = Color.FromArgb(51, 122, 183);
            btnAddTable.Cursor = Cursors.Hand;
            btnAddTable.FlatAppearance.BorderSize = 0;
            btnAddTable.FlatStyle = FlatStyle.Flat;
            btnAddTable.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddTable.ForeColor = Color.White;
            btnAddTable.Location = new Point(824, 4);
            btnAddTable.Name = "btnAddTable";
            btnAddTable.Size = new Size(140, 38);
            btnAddTable.TabIndex = 4;
            btnAddTable.Text = "+ Thêm bàn";
            btnAddTable.UseVisualStyleBackColor = false;
            btnAddTable.Click += btnAddTable_Click;
            // 
            // btnAddBooking
            // 
            btnAddBooking.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddBooking.BackColor = Color.FromArgb(244, 181, 35);
            btnAddBooking.Cursor = Cursors.Hand;
            btnAddBooking.FlatAppearance.BorderSize = 0;
            btnAddBooking.FlatStyle = FlatStyle.Flat;
            btnAddBooking.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddBooking.ForeColor = Color.Black;
            btnAddBooking.Location = new Point(972, 4);
            btnAddBooking.Name = "btnAddBooking";
            btnAddBooking.Size = new Size(168, 38);
            btnAddBooking.TabIndex = 5;
            btnAddBooking.Text = "+ Đặt bàn mới";
            btnAddBooking.UseVisualStyleBackColor = false;
            btnAddBooking.Click += btnAddBooking_Click;
            // 
            // FormQuanLyBanAnVaDatBan
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 246, 250);
            ClientSize = new Size(1200, 760);
            Controls.Add(bodyPanel);
            Controls.Add(headerPanel);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(38, 38, 42);
            MinimumSize = new Size(1100, 700);
            Name = "FormQuanLyBanAnVaDatBan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DOKKI | Bàn ăn & đặt bàn";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            bodyPanel.ResumeLayout(false);
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            pnlTableContainer.ResumeLayout(false);
            pnlBookingContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridBookings).EndInit();
            toolbarPanel.ResumeLayout(false);
            toolbarPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel headerPanel;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel bodyPanel;
        private Panel toolbarPanel;
        private Label lblLegendTitle;
        private Label lblEmptyCount;
        private Label lblServingCount;
        private Label lblBookedCount;
        private Button btnAddTable;
        private Button btnAddBooking;
        private SplitContainer split;
        private Panel pnlTableContainer;
        private Label lblTableTitle;
        private FlowLayoutPanel pnlTables;
        private Panel pnlBookingContainer;
        private Label lblBookingTitle;
        private DataGridView gridBookings;
        private DataGridViewTextBoxColumn colCode;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colGuest;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colPax;
        private DataGridViewTextBoxColumn colTable;
        private DataGridViewTextBoxColumn colStatus;
    }
}
