namespace Phan_mem_quan_li_nha_hang_dokki
{
    partial class FormThemMonAn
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
            lblTitle = new Label();
            lblCode = new Label();
            txtCode = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblCat = new Label();
            cbCat = new ComboBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblUnit = new Label();
            txtUnit = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(126, 20, 25);
            lblTitle.Location = new Point(32, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(203, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "THÊM MÓN ĂN MỚI";
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCode.ForeColor = Color.FromArgb(38, 38, 42);
            lblCode.Location = new Point(32, 76);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(96, 19);
            lblCode.TabIndex = 1;
            lblCode.Text = "Mã món ăn *";
            // 
            // txtCode
            // 
            txtCode.BorderStyle = BorderStyle.FixedSingle;
            txtCode.Font = new Font("Segoe UI", 10F);
            txtCode.Location = new Point(172, 73);
            txtCode.Name = "txtCode";
            txtCode.PlaceholderText = "VD: MA036";
            txtCode.Size = new Size(200, 25);
            txtCode.TabIndex = 2;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(38, 38, 42);
            lblName.Location = new Point(32, 122);
            lblName.Name = "lblName";
            lblName.Size = new Size(100, 19);
            lblName.TabIndex = 3;
            lblName.Text = "Tên món ăn *";
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(172, 119);
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 25);
            txtName.TabIndex = 4;
            // 
            // lblCat
            // 
            lblCat.AutoSize = true;
            lblCat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCat.ForeColor = Color.FromArgb(38, 38, 42);
            lblCat.Location = new Point(32, 168);
            lblCat.Name = "lblCat";
            lblCat.Size = new Size(86, 19);
            lblCat.TabIndex = 5;
            lblCat.Text = "Danh mục *";
            // 
            // cbCat
            // 
            cbCat.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCat.Font = new Font("Segoe UI", 10F);
            cbCat.FormattingEnabled = true;
            cbCat.Location = new Point(172, 165);
            cbCat.Name = "cbCat";
            cbCat.Size = new Size(300, 25);
            cbCat.TabIndex = 6;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPrice.ForeColor = Color.FromArgb(38, 38, 42);
            lblPrice.Location = new Point(32, 214);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(92, 19);
            lblPrice.TabIndex = 7;
            lblPrice.Text = "Giá bán (đ) *";
            // 
            // txtPrice
            // 
            txtPrice.BorderStyle = BorderStyle.FixedSingle;
            txtPrice.Font = new Font("Segoe UI", 10F);
            txtPrice.Location = new Point(172, 211);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "VD: 59000";
            txtPrice.Size = new Size(200, 25);
            txtPrice.TabIndex = 8;
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUnit.ForeColor = Color.FromArgb(38, 38, 42);
            lblUnit.Location = new Point(32, 260);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(93, 19);
            lblUnit.TabIndex = 9;
            lblUnit.Text = "Đơn vị tính *";
            // 
            // txtUnit
            // 
            txtUnit.BorderStyle = BorderStyle.FixedSingle;
            txtUnit.Font = new Font("Segoe UI", 10F);
            txtUnit.Location = new Point(172, 257);
            txtUnit.Name = "txtUnit";
            txtUnit.PlaceholderText = "VD: Phần, Đĩa 200g...";
            txtUnit.Size = new Size(200, 25);
            txtUnit.TabIndex = 10;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(202, 32, 38);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(199, 336);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(175, 38);
            btnSave.TabIndex = 11;
            btnSave.Text = "💾  Lưu món ăn";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(105, 105, 112);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(382, 336);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 38);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Huỷ";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormThemMonAn
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 246, 250);
            ClientSize = new Size(504, 401);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtUnit);
            Controls.Add(lblUnit);
            Controls.Add(txtPrice);
            Controls.Add(lblPrice);
            Controls.Add(cbCat);
            Controls.Add(lblCat);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(txtCode);
            Controls.Add(lblCode);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(38, 38, 42);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormThemMonAn";
            StartPosition = FormStartPosition.CenterParent;
            Text = "DOKKI | Thêm món ăn mới";
            Load += FormThemMonAn_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblName;
        private TextBox txtName;
        private Label lblCat;
        private ComboBox cbCat;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblUnit;
        private TextBox txtUnit;
        private Button btnSave;
        private Button btnCancel;
    }
}
