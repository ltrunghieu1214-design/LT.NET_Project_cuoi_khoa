namespace Phan_mem_quan_li_nha_hang_dokki
{
    partial class FormQuanLyDanhMucMonAn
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            headerPanel = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            bodyPanel = new Panel();
            split = new SplitContainer();
            categoryPanel = new Panel();
            gridCategories = new DataGridView();
            colCode = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colCount = new DataGridViewTextBoxColumn();
            colNote = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblCategoryHeader = new Label();
            foodsPanel = new Panel();
            gridFoodsInCategory = new DataGridView();
            colFoodCode = new DataGridViewTextBoxColumn();
            colFoodName = new DataGridViewTextBoxColumn();
            colFoodPrice = new DataGridViewTextBoxColumn();
            colFoodUnit = new DataGridViewTextBoxColumn();
            colFoodStatus = new DataGridViewTextBoxColumn();
            lblSelectedCategoryTitle = new Label();
            toolbarPanel = new Panel();
            search = new TextBox();
            btnAdd = new Button();
            btnToggle = new Button();
            btnAddFoodToCategory = new Button();
            headerPanel.SuspendLayout();
            bodyPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)split).BeginInit();
            split.Panel1.SuspendLayout();
            split.Panel2.SuspendLayout();
            split.SuspendLayout();
            categoryPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridCategories).BeginInit();
            foodsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridFoodsInCategory).BeginInit();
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
            lblTitle.Size = new Size(243, 36);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Danh mục món ăn";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10.5F);
            lblSubtitle.ForeColor = Color.FromArgb(105, 105, 112);
            lblSubtitle.Location = new Point(30, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(495, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Quản lý nhóm thực đơn và xem chi tiết các món — Chi nhánh DOKKI EPU";
            // 
            // bodyPanel
            // 
            bodyPanel.BackColor = Color.FromArgb(245, 246, 250);
            bodyPanel.Controls.Add(split);
            bodyPanel.Controls.Add(toolbarPanel);
            bodyPanel.Dock = DockStyle.Fill;
            bodyPanel.Location = new Point(0, 88);
            bodyPanel.Name = "bodyPanel";
            bodyPanel.Padding = new Padding(24, 8, 24, 20);
            bodyPanel.Size = new Size(1200, 672);
            bodyPanel.TabIndex = 1;
            // 
            // split
            // 
            split.BackColor = Color.FromArgb(235, 237, 242);
            split.Dock = DockStyle.Fill;
            split.IsSplitterFixed = true;
            split.Location = new Point(24, 66);
            split.Name = "split";
            // 
            // split.Panel1
            // 
            split.Panel1.Controls.Add(categoryPanel);
            // 
            // split.Panel2
            // 
            split.Panel2.Controls.Add(foodsPanel);
            split.Size = new Size(1152, 586);
            split.SplitterDistance = 650;
            split.SplitterWidth = 14;
            split.TabIndex = 1;
            split.SizeChanged += split_SizeChanged;
            // 
            // categoryPanel
            // 
            categoryPanel.BackColor = Color.White;
            categoryPanel.BorderStyle = BorderStyle.FixedSingle;
            categoryPanel.Controls.Add(gridCategories);
            categoryPanel.Controls.Add(lblCategoryHeader);
            categoryPanel.Dock = DockStyle.Fill;
            categoryPanel.Location = new Point(0, 0);
            categoryPanel.Name = "categoryPanel";
            categoryPanel.Padding = new Padding(12);
            categoryPanel.Size = new Size(630, 586);
            categoryPanel.TabIndex = 0;
            // 
            // gridCategories
            // 
            gridCategories.AllowUserToAddRows = false;
            gridCategories.AllowUserToDeleteRows = false;
            gridCategories.AllowUserToResizeRows = false;
            gridCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCategories.BackgroundColor = Color.White;
            gridCategories.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(126, 20, 25);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.Padding = new Padding(6, 2, 6, 2);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(126, 20, 25);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            gridCategories.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            gridCategories.ColumnHeadersHeight = 40;
            gridCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridCategories.Columns.AddRange(new DataGridViewColumn[] { colCode, colName, colCount, colNote, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(38, 38, 42);
            dataGridViewCellStyle2.Padding = new Padding(6, 2, 6, 2);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 235, 214);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(38, 38, 42);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            gridCategories.DefaultCellStyle = dataGridViewCellStyle2;
            gridCategories.Dock = DockStyle.Fill;
            gridCategories.EnableHeadersVisualStyles = false;
            gridCategories.Font = new Font("Segoe UI", 10F);
            gridCategories.GridColor = Color.FromArgb(235, 235, 238);
            gridCategories.Location = new Point(12, 46);
            gridCategories.MultiSelect = false;
            gridCategories.Name = "gridCategories";
            gridCategories.ReadOnly = true;
            gridCategories.RowHeadersVisible = false;
            gridCategories.RowTemplate.Height = 36;
            gridCategories.ScrollBars = ScrollBars.Vertical;
            gridCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCategories.Size = new Size(624, 526);
            gridCategories.TabIndex = 1;
            gridCategories.SelectionChanged += gridCategories_SelectionChanged;
            // 
            // colCode
            // 
            colCode.FillWeight = 62F;
            colCode.HeaderText = "Mã DM";
            colCode.MinimumWidth = 75;
            colCode.Name = "Code";
            colCode.ReadOnly = true;
            // 
            // colName
            // 
            colName.FillWeight = 135F;
            colName.HeaderText = "Tên danh mục";
            colName.MinimumWidth = 140;
            colName.Name = "Name";
            colName.ReadOnly = true;
            // 
            // colCount
            // 
            colCount.FillWeight = 68F;
            colCount.HeaderText = "Số lượng";
            colCount.MinimumWidth = 78;
            colCount.Name = "Count";
            colCount.ReadOnly = true;
            // 
            // colNote
            // 
            colNote.FillWeight = 135F;
            colNote.HeaderText = "Ghi chú phân loại";
            colNote.MinimumWidth = 140;
            colNote.Name = "Note";
            colNote.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 100F;
            colStatus.HeaderText = "Trạng thái";
            colStatus.MinimumWidth = 112;
            colStatus.Name = "Status";
            colStatus.ReadOnly = true;
            // 
            // lblCategoryHeader
            // 
            lblCategoryHeader.Dock = DockStyle.Top;
            lblCategoryHeader.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCategoryHeader.ForeColor = Color.FromArgb(126, 20, 25);
            lblCategoryHeader.Location = new Point(12, 12);
            lblCategoryHeader.Name = "lblCategoryHeader";
            lblCategoryHeader.Size = new Size(604, 34);
            lblCategoryHeader.TabIndex = 0;
            lblCategoryHeader.Text = "DANH SÁCH DANH MỤC THỰC ĐƠN — Bấm để xem món";
            // 
            // foodsPanel
            // 
            foodsPanel.BackColor = Color.White;
            foodsPanel.BorderStyle = BorderStyle.FixedSingle;
            foodsPanel.Controls.Add(gridFoodsInCategory);
            foodsPanel.Controls.Add(lblSelectedCategoryTitle);
            foodsPanel.Dock = DockStyle.Fill;
            foodsPanel.Location = new Point(0, 0);
            foodsPanel.Name = "foodsPanel";
            foodsPanel.Padding = new Padding(12);
            foodsPanel.Size = new Size(508, 586);
            foodsPanel.TabIndex = 0;
            // 
            // gridFoodsInCategory
            // 
            gridFoodsInCategory.AllowUserToAddRows = false;
            gridFoodsInCategory.AllowUserToDeleteRows = false;
            gridFoodsInCategory.AllowUserToResizeRows = false;
            gridFoodsInCategory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridFoodsInCategory.BackgroundColor = Color.White;
            gridFoodsInCategory.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(126, 20, 25);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.Padding = new Padding(6, 2, 6, 2);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(126, 20, 25);
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            gridFoodsInCategory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            gridFoodsInCategory.ColumnHeadersHeight = 40;
            gridFoodsInCategory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridFoodsInCategory.Columns.AddRange(new DataGridViewColumn[] { colFoodCode, colFoodName, colFoodPrice, colFoodUnit, colFoodStatus });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(38, 38, 42);
            dataGridViewCellStyle4.Padding = new Padding(6, 2, 6, 2);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(255, 235, 214);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(38, 38, 42);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            gridFoodsInCategory.DefaultCellStyle = dataGridViewCellStyle4;
            gridFoodsInCategory.Dock = DockStyle.Fill;
            gridFoodsInCategory.EnableHeadersVisualStyles = false;
            gridFoodsInCategory.Font = new Font("Segoe UI", 10F);
            gridFoodsInCategory.GridColor = Color.FromArgb(235, 235, 238);
            gridFoodsInCategory.Location = new Point(12, 46);
            gridFoodsInCategory.MultiSelect = false;
            gridFoodsInCategory.Name = "gridFoodsInCategory";
            gridFoodsInCategory.ReadOnly = true;
            gridFoodsInCategory.RowHeadersVisible = false;
            gridFoodsInCategory.RowTemplate.Height = 36;
            gridFoodsInCategory.ScrollBars = ScrollBars.Vertical;
            gridFoodsInCategory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridFoodsInCategory.Size = new Size(462, 526);
            gridFoodsInCategory.TabIndex = 1;
            // 
            // colFoodCode
            // 
            colFoodCode.FillWeight = 68F;
            colFoodCode.HeaderText = "Mã món";
            colFoodCode.MinimumWidth = 76;
            colFoodCode.Name = "FoodCode";
            colFoodCode.ReadOnly = true;
            // 
            // colFoodName
            // 
            colFoodName.FillWeight = 150F;
            colFoodName.HeaderText = "Tên món ăn";
            colFoodName.MinimumWidth = 140;
            colFoodName.Name = "FoodName";
            colFoodName.ReadOnly = true;
            // 
            // colFoodPrice
            // 
            colFoodPrice.FillWeight = 82F;
            colFoodPrice.HeaderText = "Giá bán";
            colFoodPrice.MinimumWidth = 90;
            colFoodPrice.Name = "FoodPrice";
            colFoodPrice.ReadOnly = true;
            // 
            // colFoodUnit
            // 
            colFoodUnit.FillWeight = 58F;
            colFoodUnit.HeaderText = "ĐVT";
            colFoodUnit.MinimumWidth = 62;
            colFoodUnit.Name = "FoodUnit";
            colFoodUnit.ReadOnly = true;
            // 
            // colFoodStatus
            // 
            colFoodStatus.FillWeight = 85F;
            colFoodStatus.HeaderText = "Trạng thái";
            colFoodStatus.MinimumWidth = 96;
            colFoodStatus.Name = "FoodStatus";
            colFoodStatus.ReadOnly = true;
            // 
            // lblSelectedCategoryTitle
            // 
            lblSelectedCategoryTitle.Dock = DockStyle.Top;
            lblSelectedCategoryTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSelectedCategoryTitle.ForeColor = Color.FromArgb(126, 20, 25);
            lblSelectedCategoryTitle.Location = new Point(12, 12);
            lblSelectedCategoryTitle.Name = "lblSelectedCategoryTitle";
            lblSelectedCategoryTitle.Size = new Size(462, 34);
            lblSelectedCategoryTitle.TabIndex = 0;
            lblSelectedCategoryTitle.Text = "CÁC MÓN ĂN THUỘC DANH MỤC";
            lblSelectedCategoryTitle.UseMnemonic = false;
            // 
            // toolbarPanel
            // 
            toolbarPanel.BackColor = Color.FromArgb(245, 246, 250);
            toolbarPanel.Controls.Add(btnAddFoodToCategory);
            toolbarPanel.Controls.Add(btnToggle);
            toolbarPanel.Controls.Add(btnAdd);
            toolbarPanel.Controls.Add(search);
            toolbarPanel.Dock = DockStyle.Top;
            toolbarPanel.Location = new Point(24, 8);
            toolbarPanel.Name = "toolbarPanel";
            toolbarPanel.Size = new Size(1152, 58);
            toolbarPanel.TabIndex = 0;
            // 
            // search
            // 
            search.Font = new Font("Segoe UI", 10F);
            search.Location = new Point(4, 10);
            search.Name = "search";
            search.PlaceholderText = "Tìm tên danh mục hoặc mã...";
            search.Size = new Size(340, 25);
            search.TabIndex = 0;
            search.TextChanged += search_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(202, 32, 38);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(352, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(190, 38);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "+ Thêm danh mục";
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
            btnToggle.Location = new Point(550, 4);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(160, 38);
            btnToggle.TabIndex = 2;
            btnToggle.Text = "Đổi trạng thái";
            btnToggle.UseVisualStyleBackColor = false;
            btnToggle.Click += btnToggle_Click;
            // 
            // btnAddFoodToCategory
            // 
            btnAddFoodToCategory.BackColor = Color.FromArgb(46, 155, 92);
            btnAddFoodToCategory.Cursor = Cursors.Hand;
            btnAddFoodToCategory.FlatAppearance.BorderSize = 0;
            btnAddFoodToCategory.FlatStyle = FlatStyle.Flat;
            btnAddFoodToCategory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddFoodToCategory.ForeColor = Color.White;
            btnAddFoodToCategory.Location = new Point(718, 4);
            btnAddFoodToCategory.Name = "btnAddFoodToCategory";
            btnAddFoodToCategory.Size = new Size(215, 38);
            btnAddFoodToCategory.TabIndex = 3;
            btnAddFoodToCategory.Text = "+ Thêm món vào DM";
            btnAddFoodToCategory.UseVisualStyleBackColor = false;
            btnAddFoodToCategory.Click += btnAddFoodToCategory_Click;
            // 
            // FormQuanLyDanhMucMonAn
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
            Name = "FormQuanLyDanhMucMonAn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DOKKI | Quản lý danh mục";
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            bodyPanel.ResumeLayout(false);
            split.Panel1.ResumeLayout(false);
            split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)split).EndInit();
            split.ResumeLayout(false);
            categoryPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridCategories).EndInit();
            foodsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridFoodsInCategory).EndInit();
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
        private Button btnAdd;
        private Button btnToggle;
        private Button btnAddFoodToCategory;
        private SplitContainer split;
        private Panel categoryPanel;
        private Label lblCategoryHeader;
        private DataGridView gridCategories;
        private DataGridViewTextBoxColumn colCode;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colCount;
        private DataGridViewTextBoxColumn colNote;
        private DataGridViewTextBoxColumn colStatus;
        private Panel foodsPanel;
        private Label lblSelectedCategoryTitle;
        private DataGridView gridFoodsInCategory;
        private DataGridViewTextBoxColumn colFoodCode;
        private DataGridViewTextBoxColumn colFoodName;
        private DataGridViewTextBoxColumn colFoodPrice;
        private DataGridViewTextBoxColumn colFoodUnit;
        private DataGridViewTextBoxColumn colFoodStatus;
    }
}
