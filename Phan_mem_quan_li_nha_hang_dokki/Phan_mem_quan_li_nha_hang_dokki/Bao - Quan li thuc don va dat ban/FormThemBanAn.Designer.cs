namespace Phan_mem_quan_li_nha_hang_dokki
{
    partial class FormThemBanAn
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
            lblNumber = new Label();
            txtNumber = new TextBox();
            lblCap = new Label();
            cbCap = new ComboBox();
            lblArea = new Label();
            cbArea = new ComboBox();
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
            lblTitle.Size = new Size(192, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "THÊM BÀN ĂN MỚI";
            // 
            // lblNumber
            // 
            lblNumber.AutoSize = true;
            lblNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNumber.ForeColor = Color.FromArgb(38, 38, 42);
            lblNumber.Location = new Point(32, 76);
            lblNumber.Name = "lblNumber";
            lblNumber.Size = new Size(56, 19);
            lblNumber.TabIndex = 1;
            lblNumber.Text = "Số bàn";
            // 
            // txtNumber
            // 
            txtNumber.BackColor = Color.FromArgb(240, 240, 240);
            txtNumber.BorderStyle = BorderStyle.FixedSingle;
            txtNumber.Font = new Font("Segoe UI", 10F);
            txtNumber.Location = new Point(197, 73);
            txtNumber.Name = "txtNumber";
            txtNumber.ReadOnly = true;
            txtNumber.Size = new Size(120, 25);
            txtNumber.TabIndex = 2;
            // 
            // lblCap
            // 
            lblCap.AutoSize = true;
            lblCap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCap.ForeColor = Color.FromArgb(38, 38, 42);
            lblCap.Location = new Point(32, 126);
            lblCap.Name = "lblCap";
            lblCap.Size = new Size(139, 19);
            lblCap.TabIndex = 3;
            lblCap.Text = "Sức chứa (người) *";
            // 
            // cbCap
            // 
            cbCap.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCap.Font = new Font("Segoe UI", 10F);
            cbCap.FormattingEnabled = true;
            cbCap.Location = new Point(197, 123);
            cbCap.Name = "cbCap";
            cbCap.Size = new Size(160, 25);
            cbCap.TabIndex = 4;
            // 
            // lblArea
            // 
            lblArea.AutoSize = true;
            lblArea.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblArea.ForeColor = Color.FromArgb(38, 38, 42);
            lblArea.Location = new Point(32, 176);
            lblArea.Name = "lblArea";
            lblArea.Size = new Size(76, 19);
            lblArea.TabIndex = 5;
            lblArea.Text = "Khu vực *";
            // 
            // cbArea
            // 
            cbArea.DropDownStyle = ComboBoxStyle.DropDownList;
            cbArea.Font = new Font("Segoe UI", 10F);
            cbArea.FormattingEnabled = true;
            cbArea.Items.AddRange(new object[] { "Khu vực Tầng 1", "Khu vực Tầng 2", "Khu vực Ngoài trời", "Khu vực VIP" });
            cbArea.Location = new Point(197, 173);
            cbArea.Name = "cbArea";
            cbArea.Size = new Size(235, 25);
            cbArea.TabIndex = 6;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(51, 122, 183);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(179, 256);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(155, 38);
            btnSave.TabIndex = 7;
            btnSave.Text = "💾  Thêm bàn";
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
            btnCancel.Location = new Point(342, 256);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 38);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Huỷ";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormThemBanAn
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 246, 250);
            ClientSize = new Size(464, 321);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(cbArea);
            Controls.Add(lblArea);
            Controls.Add(cbCap);
            Controls.Add(lblCap);
            Controls.Add(txtNumber);
            Controls.Add(lblNumber);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(38, 38, 42);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormThemBanAn";
            StartPosition = FormStartPosition.CenterParent;
            Text = "DOKKI | Thêm bàn ăn mới";
            Load += FormThemBanAn_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblNumber;
        private TextBox txtNumber;
        private Label lblCap;
        private ComboBox cbCap;
        private Label lblArea;
        private ComboBox cbArea;
        private Button btnSave;
        private Button btnCancel;
    }
}
