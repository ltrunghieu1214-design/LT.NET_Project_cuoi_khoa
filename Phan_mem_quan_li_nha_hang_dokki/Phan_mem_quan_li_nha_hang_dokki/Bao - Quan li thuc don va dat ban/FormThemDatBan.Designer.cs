namespace Phan_mem_quan_li_nha_hang_dokki
{
    partial class FormThemDatBan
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
            lblGuest = new Label();
            txtGuest = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblTime = new Label();
            txtTime = new TextBox();
            lblPax = new Label();
            cbPax = new ComboBox();
            lblTable = new Label();
            cbTable = new ComboBox();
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
            lblTitle.Size = new Size(138, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐẶT BÀN MỚI";
            // 
            // lblCode
            // 
            lblCode.AutoSize = true;
            lblCode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCode.ForeColor = Color.FromArgb(38, 38, 42);
            lblCode.Location = new Point(32, 76);
            lblCode.Name = "lblCode";
            lblCode.Size = new Size(89, 19);
            lblCode.TabIndex = 1;
            lblCode.Text = "Mã đặt bàn";
            // 
            // txtCode
            // 
            txtCode.BackColor = Color.FromArgb(240, 240, 240);
            txtCode.BorderStyle = BorderStyle.FixedSingle;
            txtCode.Font = new Font("Segoe UI", 10F);
            txtCode.Location = new Point(187, 73);
            txtCode.Name = "txtCode";
            txtCode.ReadOnly = true;
            txtCode.Size = new Size(150, 25);
            txtCode.TabIndex = 2;
            // 
            // lblGuest
            // 
            lblGuest.AutoSize = true;
            lblGuest.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGuest.ForeColor = Color.FromArgb(38, 38, 42);
            lblGuest.Location = new Point(32, 122);
            lblGuest.Name = "lblGuest";
            lblGuest.Size = new Size(129, 19);
            lblGuest.TabIndex = 3;
            lblGuest.Text = "Tên khách hàng *";
            // 
            // txtGuest
            // 
            txtGuest.BorderStyle = BorderStyle.FixedSingle;
            txtGuest.Font = new Font("Segoe UI", 10F);
            txtGuest.Location = new Point(187, 119);
            txtGuest.Name = "txtGuest";
            txtGuest.Size = new Size(285, 25);
            txtGuest.TabIndex = 4;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPhone.ForeColor = Color.FromArgb(38, 38, 42);
            lblPhone.Location = new Point(32, 168);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(109, 19);
            lblPhone.TabIndex = 5;
            lblPhone.Text = "Số điện thoại *";
            // 
            // txtPhone
            // 
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(187, 165);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "VD: 0912 345 678";
            txtPhone.Size = new Size(220, 25);
            txtPhone.TabIndex = 6;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTime.ForeColor = Color.FromArgb(38, 38, 42);
            lblTime.Location = new Point(32, 214);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(76, 19);
            lblTime.TabIndex = 7;
            lblTime.Text = "Giờ hẹn *";
            // 
            // txtTime
            // 
            txtTime.BorderStyle = BorderStyle.FixedSingle;
            txtTime.Font = new Font("Segoe UI", 10F);
            txtTime.Location = new Point(187, 211);
            txtTime.Name = "txtTime";
            txtTime.PlaceholderText = "VD: 18:30";
            txtTime.Size = new Size(120, 25);
            txtTime.TabIndex = 8;
            // 
            // lblPax
            // 
            lblPax.AutoSize = true;
            lblPax.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPax.ForeColor = Color.FromArgb(38, 38, 42);
            lblPax.Location = new Point(32, 260);
            lblPax.Name = "lblPax";
            lblPax.Size = new Size(80, 19);
            lblPax.TabIndex = 9;
            lblPax.Text = "Số người *";
            // 
            // cbPax
            // 
            cbPax.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPax.Font = new Font("Segoe UI", 10F);
            cbPax.FormattingEnabled = true;
            cbPax.Location = new Point(187, 257);
            cbPax.Name = "cbPax";
            cbPax.Size = new Size(160, 25);
            cbPax.TabIndex = 10;
            // 
            // lblTable
            // 
            lblTable.AutoSize = true;
            lblTable.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTable.ForeColor = Color.FromArgb(38, 38, 42);
            lblTable.Location = new Point(32, 306);
            lblTable.Name = "lblTable";
            lblTable.Size = new Size(85, 19);
            lblTable.TabIndex = 11;
            lblTable.Text = "Chọn bàn *";
            // 
            // cbTable
            // 
            cbTable.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTable.Font = new Font("Segoe UI", 10F);
            cbTable.FormattingEnabled = true;
            cbTable.Location = new Point(187, 303);
            cbTable.Name = "cbTable";
            cbTable.Size = new Size(260, 25);
            cbTable.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(244, 181, 35);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.Black;
            btnSave.Location = new Point(159, 358);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(215, 38);
            btnSave.TabIndex = 13;
            btnSave.Text = "💾  Xác nhận đặt bàn";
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
            btnCancel.Location = new Point(382, 358);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 38);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Huỷ";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // FormThemDatBan
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 246, 250);
            ClientSize = new Size(504, 421);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(cbTable);
            Controls.Add(lblTable);
            Controls.Add(cbPax);
            Controls.Add(lblPax);
            Controls.Add(txtTime);
            Controls.Add(lblTime);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtGuest);
            Controls.Add(lblGuest);
            Controls.Add(txtCode);
            Controls.Add(lblCode);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(38, 38, 42);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormThemDatBan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "DOKKI | Đặt bàn mới";
            Load += FormThemDatBan_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblCode;
        private TextBox txtCode;
        private Label lblGuest;
        private TextBox txtGuest;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblTime;
        private TextBox txtTime;
        private Label lblPax;
        private ComboBox cbPax;
        private Label lblTable;
        private ComboBox cbTable;
        private Button btnSave;
        private Button btnCancel;
    }
}
