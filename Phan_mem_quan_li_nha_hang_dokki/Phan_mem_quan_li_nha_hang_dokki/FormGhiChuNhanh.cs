using System;
using System.Drawing;
using System.Windows.Forms;

namespace order
{
    public class FormGhiChuNhanh : Form
    {
        public string GhiChuKetQua { get; private set; } = string.Empty;
        private TextBox txtGhiChu;

        public FormGhiChuNhanh(string tenMon, string ghiChuHienTai)
        {
            this.Text = "Ghi chú bếp";
            this.Size = new Size(400, 290);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            Label lblTitle = new Label
            {
                Text = $"Ghi chú cho món: {tenMon}",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(230, 81, 0),
                Location = new Point(16, 14),
                Size = new Size(355, 25)
            };
            this.Controls.Add(lblTitle);

            FlowLayoutPanel flpTags = new FlowLayoutPanel
            {
                Location = new Point(16, 46),
                Size = new Size(355, 82)
            };

            string[] quickTags = { "Ít cay", "Cay vừa", "Cay nhiều", "Không hành", "Lên món ngay", "Ướp lạnh" };
            foreach (string tag in quickTags)
            {
                Button btnTag = new Button
                {
                    Text = tag,
                    AutoSize = true,
                    Height = 30,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(255, 243, 224),
                    ForeColor = Color.FromArgb(230, 81, 0),
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0, 0, 6, 6)
                };
                btnTag.FlatAppearance.BorderColor = Color.FromArgb(255, 183, 77);
                btnTag.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtGhiChu.Text))
                        txtGhiChu.Text = tag;
                    else if (!txtGhiChu.Text.Contains(tag))
                        txtGhiChu.Text += ", " + tag;
                };
                flpTags.Controls.Add(btnTag);
            }
            this.Controls.Add(flpTags);

            txtGhiChu = new TextBox
            {
                Text = ghiChuHienTai,
                Location = new Point(16, 138),
                Size = new Size(352, 45),
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(txtGhiChu);

            Button btnXoaTrang = new Button
            {
                Text = "Xóa ghi chú",
                Location = new Point(16, 198),
                Size = new Size(100, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(236, 239, 241)
            };
            btnXoaTrang.Click += (s, e) => txtGhiChu.Clear();

            Button btnLuu = new Button
            {
                Text = "Lưu ghi chú",
                Location = new Point(248, 198),
                Size = new Size(120, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(230, 81, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Click += (s, e) =>
            {
                GhiChuKetQua = txtGhiChu.Text.Trim();
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            this.Controls.Add(btnXoaTrang);
            this.Controls.Add(btnLuu);
        }
    }
}