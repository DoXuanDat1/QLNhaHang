namespace QLNhaHang.QLNhanVien
{
    partial class ChamCongNV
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
            this.btnChamCong = new Guna.UI2.WinForms.Guna2Button();
            this.dateTGvao = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dateTGra = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.TxtMaChamCong = new Guna.UI2.WinForms.Guna2TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTenNV = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbbMaNV = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.DateNgayLam = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.cbbCaLam = new Guna.UI2.WinForms.Guna2ComboBox();
            this.SuspendLayout();
            // 
            // btnChamCong
            // 
            this.btnChamCong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChamCong.BorderRadius = 20;
            this.btnChamCong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnChamCong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnChamCong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnChamCong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnChamCong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnChamCong.ForeColor = System.Drawing.Color.White;
            this.btnChamCong.Location = new System.Drawing.Point(708, 311);
            this.btnChamCong.Name = "btnChamCong";
            this.btnChamCong.Size = new System.Drawing.Size(137, 45);
            this.btnChamCong.TabIndex = 39;
            this.btnChamCong.Text = "Chấm Công";
            this.btnChamCong.Click += new System.EventHandler(this.btnChamCong_Click);
            // 
            // dateTGvao
            // 
            this.dateTGvao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTGvao.Checked = true;
            this.dateTGvao.CustomFormat = "HH:mm";
            this.dateTGvao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dateTGvao.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTGvao.Location = new System.Drawing.Point(620, 110);
            this.dateTGvao.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dateTGvao.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dateTGvao.Name = "dateTGvao";
            this.dateTGvao.ShowUpDown = true;
            this.dateTGvao.Size = new System.Drawing.Size(225, 36);
            this.dateTGvao.TabIndex = 38;
            this.dateTGvao.Value = new System.DateTime(2024, 11, 6, 13, 26, 31, 824);
            // 
            // dateTGra
            // 
            this.dateTGra.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dateTGra.Checked = true;
            this.dateTGra.CustomFormat = "HH:mm";
            this.dateTGra.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dateTGra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTGra.Location = new System.Drawing.Point(620, 197);
            this.dateTGra.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dateTGra.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dateTGra.Name = "dateTGra";
            this.dateTGra.ShowUpDown = true;
            this.dateTGra.Size = new System.Drawing.Size(225, 36);
            this.dateTGra.TabIndex = 37;
            this.dateTGra.Value = new System.DateTime(2024, 11, 6, 13, 26, 31, 824);
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(463, 207);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(111, 24);
            this.label6.TabIndex = 36;
            this.label6.Text = "Thời gian ra";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(463, 115);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(124, 24);
            this.label5.TabIndex = 35;
            this.label5.Text = "Thời gian vào";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(41, 203);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(138, 24);
            this.label3.TabIndex = 34;
            this.label3.Text = "Mã chấm công";
            // 
            // TxtMaChamCong
            // 
            this.TxtMaChamCong.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.TxtMaChamCong.DefaultText = "";
            this.TxtMaChamCong.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.TxtMaChamCong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.TxtMaChamCong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TxtMaChamCong.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.TxtMaChamCong.Enabled = false;
            this.TxtMaChamCong.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TxtMaChamCong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.TxtMaChamCong.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.TxtMaChamCong.Location = new System.Drawing.Point(210, 195);
            this.TxtMaChamCong.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TxtMaChamCong.Name = "TxtMaChamCong";
            this.TxtMaChamCong.PasswordChar = '\0';
            this.TxtMaChamCong.PlaceholderText = "Mã chấm công tự động";
            this.TxtMaChamCong.SelectedText = "";
            this.TxtMaChamCong.Size = new System.Drawing.Size(206, 36);
            this.TxtMaChamCong.TabIndex = 33;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(41, 111);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(129, 24);
            this.label2.TabIndex = 32;
            this.label2.Text = "Tên nhân viên";
            // 
            // txtTenNV
            // 
            this.txtTenNV.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTenNV.DefaultText = "";
            this.txtTenNV.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtTenNV.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtTenNV.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTenNV.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtTenNV.Enabled = false;
            this.txtTenNV.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTenNV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTenNV.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtTenNV.Location = new System.Drawing.Point(210, 103);
            this.txtTenNV.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTenNV.Name = "txtTenNV";
            this.txtTenNV.PasswordChar = '\0';
            this.txtTenNV.PlaceholderText = "";
            this.txtTenNV.SelectedText = "";
            this.txtTenNV.Size = new System.Drawing.Size(206, 36);
            this.txtTenNV.TabIndex = 31;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(40, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 24);
            this.label1.TabIndex = 30;
            this.label1.Text = "Mã nhân viên";
            // 
            // cbbMaNV
            // 
            this.cbbMaNV.BackColor = System.Drawing.Color.Transparent;
            this.cbbMaNV.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbbMaNV.DropDownHeight = 100;
            this.cbbMaNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMaNV.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbbMaNV.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbbMaNV.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbbMaNV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbbMaNV.IntegralHeight = false;
            this.cbbMaNV.ItemHeight = 30;
            this.cbbMaNV.Location = new System.Drawing.Point(210, 24);
            this.cbbMaNV.Name = "cbbMaNV";
            this.cbbMaNV.Size = new System.Drawing.Size(206, 36);
            this.cbbMaNV.TabIndex = 29;
            this.cbbMaNV.SelectedIndexChanged += new System.EventHandler(this.cbbMaNV_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(473, 37);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 24);
            this.label4.TabIndex = 41;
            this.label4.Text = " Ngày làm";
            // 
            // DateNgayLam
            // 
            this.DateNgayLam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.DateNgayLam.Checked = true;
            this.DateNgayLam.CustomFormat = "dd/MM/yyyy";
            this.DateNgayLam.Enabled = false;
            this.DateNgayLam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.DateNgayLam.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DateNgayLam.Location = new System.Drawing.Point(620, 29);
            this.DateNgayLam.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.DateNgayLam.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.DateNgayLam.Name = "DateNgayLam";
            this.DateNgayLam.Size = new System.Drawing.Size(225, 36);
            this.DateNgayLam.TabIndex = 40;
            this.DateNgayLam.Value = new System.DateTime(2024, 11, 6, 13, 26, 31, 824);
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(44, 301);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 24);
            this.label7.TabIndex = 43;
            this.label7.Text = " Ca làm";
            // 
            // cbbCaLam
            // 
            this.cbbCaLam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbCaLam.BackColor = System.Drawing.Color.Transparent;
            this.cbbCaLam.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbbCaLam.DropDownHeight = 100;
            this.cbbCaLam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCaLam.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbbCaLam.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbbCaLam.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbbCaLam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbbCaLam.IntegralHeight = false;
            this.cbbCaLam.ItemHeight = 30;
            this.cbbCaLam.Location = new System.Drawing.Point(208, 293);
            this.cbbCaLam.Name = "cbbCaLam";
            this.cbbCaLam.Size = new System.Drawing.Size(208, 36);
            this.cbbCaLam.TabIndex = 42;
            this.cbbCaLam.SelectedIndexChanged += new System.EventHandler(this.cbbCaLam_SelectedIndexChanged);
            // 
            // ChamCongNV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 380);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cbbCaLam);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.DateNgayLam);
            this.Controls.Add(this.btnChamCong);
            this.Controls.Add(this.dateTGvao);
            this.Controls.Add(this.dateTGra);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TxtMaChamCong);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtTenNV);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbbMaNV);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.MaximumSize = new System.Drawing.Size(902, 427);
            this.MinimumSize = new System.Drawing.Size(902, 427);
            this.Name = "ChamCongNV";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chấm Công";
            this.Load += new System.EventHandler(this.ChamCongNV_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btnChamCong;
        private Guna.UI2.WinForms.Guna2DateTimePicker dateTGvao;
        private Guna.UI2.WinForms.Guna2DateTimePicker dateTGra;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox TxtMaChamCong;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox txtTenNV;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2ComboBox cbbMaNV;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2DateTimePicker DateNgayLam;
        private System.Windows.Forms.Label label7;
        private Guna.UI2.WinForms.Guna2ComboBox cbbCaLam;
    }
}