namespace Phan_mem_quan_li_nha_hang_dokki
{
    partial class FormQuanLyMonAn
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
            grid = new DataGridView();
            colCode = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            toolbarPanel = new Panel();
            search = new TextBox();
            cbCategory = new ComboBox();
            btnAdd = new Button();
            btnToggle = new Button();
            headerPanel.SuspendLayout();
            bodyPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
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
            lblTitle.Size = new Size(232, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Thực đơn món ăn";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10.5F);
            lblSubtitle.ForeColor = Color.FromArgb(105, 105, 112);
            lblSubtitle.Location = new Point(30, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(465, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Quản lý món ăn toàn hệ thống kinh doanh — Chi nhánh DOKKI EPU";
            // 
            // bodyPanel
            // 
            bodyPanel.BackColor = Color.FromArgb(245, 246, 250);
            bodyPanel.Controls.Add(grid);
            bodyPanel.Controls.Add(toolbarPanel);
            bodyPanel.Dock = DockStyle.Fill;
            bodyPanel.Location = new Point(0, 88);
            bodyPanel.Name = "bodyPanel";
            bodyPanel.Padding = new Padding(28, 8, 28, 20);
            bodyPanel.Size = new Size(1200, 672);
            bodyPanel.TabIndex = 1;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(126, 20, 25);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.Padding = new Padding(6, 2, 6, 2);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(126, 20, 25);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.Columns.AddRange(new DataGridViewColumn[] { colCode, colName, colCategory, colPrice, colUnit, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(38, 38, 42);
            dataGridViewCellStyle2.Padding = new Padding(6, 2, 6, 2);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 235, 214);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(38, 38, 42);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle = dataGridViewCellStyle2;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.Font = new Font("Segoe UI", 10F);
            grid.GridColor = Color.FromArgb(235, 235, 238);
            grid.Location = new Point(28, 66);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 36;
            grid.ScrollBars = ScrollBars.Vertical;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(1144, 586);
            grid.TabIndex = 1;
            // 
            // colCode
            // 
            colCode.FillWeight = 50F;
            colCode.HeaderText = "Mã món";
            colCode.MinimumWidth = 75;
            colCode.Name = "Code";
            colCode.ReadOnly = true;
            // 
            // colName
            // 
            colName.FillWeight = 160F;
            colName.HeaderText = "Tên món ăn";
            colName.MinimumWidth = 180;
            colName.Name = "Name";
            colName.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.FillWeight = 110F;
            colCategory.HeaderText = "Danh mục";
            colCategory.MinimumWidth = 130;
            colCategory.Name = "Category";
            colCategory.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.FillWeight = 70F;
            colPrice.HeaderText = "Giá bán";
            colPrice.MinimumWidth = 90;
            colPrice.Name = "Price";
            colPrice.ReadOnly = true;
            // 
            // colUnit
            // 
            colUnit.FillWeight = 60F;
            colUnit.HeaderText = "Đơn vị tính";
            colUnit.MinimumWidth = 80;
            colUnit.Name = "Unit";
            colUnit.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 70F;
            colStatus.HeaderText = "Trạng thái";
            colStatus.MinimumWidth = 100;
            colStatus.Name = "Status";
            colStatus.ReadOnly = true;
            // 
            // toolbarPanel
            // 
            toolbarPanel.BackColor = Color.FromArgb(245, 246, 250);
            toolbarPanel.Controls.Add(btnToggle);
            toolbarPanel.Controls.Add(btnAdd);
            toolbarPanel.Controls.Add(cbCategory);
            toolbarPanel.Controls.Add(search);
            toolbarPanel.Dock = DockStyle.Top;
            toolbarPanel.Location = new Point(28, 8);
            toolbarPanel.Name = "toolbarPanel";
            toolbarPanel.Size = new Size(1144, 58);
            toolbarPanel.TabIndex = 0;
            // 
            // search
            // 
            search.Font = new Font("Segoe UI", 10F);
            search.Location = new Point(4, 10);
            search.Name = "search";
            search.PlaceholderText = "Tìm tên hoặc mã món ăn...";
            search.Size = new Size(320, 25);
            search.TabIndex = 0;
            search.TextChanged += search_TextChanged;
            // 
            // cbCategory
            // 
            cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategory.Font = new Font("Segoe UI", 10F);
            cbCategory.FormattingEnabled = true;
            cbCategory.Location = new Point(332, 10);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(260, 25);
            cbCategory.TabIndex = 1;
            cbCategory.SelectedIndexChanged += cbCategory_SelectedIndexChanged;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(202, 32, 38);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(600, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(180, 38);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "+ Thêm món mới";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnToggle
            // 
            btnToggle.BackColor = Color.FromArgb(51, 122, 183);
            btnToggle.Cursor = Cursors.Hand;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnToggle.ForeColor = Color.White;
            btnToggle.Location = new Point(788, 4);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(160, 38);
            btnToggle.TabIndex = 3;
            btnToggle.Text = "Đổi trạng thái";
            btnToggle.UseVisualStyleBackColor = false;
            btnToggle.Click += btnToggle_Click;
            // 
            // FormQuanLyMonAn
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
            Name = "FormQuanLyMonAn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DOKKI | Quản lý món ăn";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            bodyPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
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
        private TextBox search;
        private ComboBox cbCategory;
        private Button btnAdd;
        private Button btnToggle;
        private DataGridView grid;
        private DataGridViewTextBoxColumn colCode;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colStatus;
    }
}
