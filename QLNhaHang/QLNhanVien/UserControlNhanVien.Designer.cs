namespace QLNhaHang.QLNhanVien
{
    partial class UserControlNhanVien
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControlNhanVien));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MenuThongTin = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuLich = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuLuong = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuTongQuan = new System.Windows.Forms.ToolStripMenuItem();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.PnHienThiNV = new Guna.UI2.WinForms.Guna2Panel();
            this.btnXoaNV = new Guna.UI2.WinForms.Guna2Button();
            this.cbbMaNV = new Guna.UI2.WinForms.Guna2ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnTimKiemNV = new Guna.UI2.WinForms.Guna2Button();
            this.DvgDSNhanVien = new Guna.UI2.WinForms.Guna2DataGridView();
            this.BtnThemNV = new Guna.UI2.WinForms.Guna2Button();
            this.btnSuaThongTinNV = new Guna.UI2.WinForms.Guna2Button();
            this.textTongNV = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.PnHienThiNV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DvgDSNhanVien)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(116, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(214, 29);
            this.label1.TabIndex = 22;
            this.label1.Text = "Quản Lý Nhân Sự";
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.panel1);
            this.guna2Panel1.Controls.Add(this.label1);
            this.guna2Panel1.Controls.Add(this.guna2Panel3);
            this.guna2Panel1.Controls.Add(this.guna2PictureBox1);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(1025, 93);
            this.guna2Panel1.TabIndex = 23;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 83);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1025, 10);
            this.panel1.TabIndex = 25;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2Panel3.Controls.Add(this.menuStrip1);
            this.guna2Panel3.Location = new System.Drawing.Point(401, 42);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(621, 35);
            this.guna2Panel3.TabIndex = 23;
            this.guna2Panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel3_Paint);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.menuStrip1.BackColor = System.Drawing.SystemColors.Control;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuThongTin,
            this.MenuLich,
            this.MenuLuong,
            this.MenuTongQuan});
            this.menuStrip1.Location = new System.Drawing.Point(0, -1);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(580, 36);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // MenuThongTin
            // 
            this.MenuThongTin.Name = "MenuThongTin";
            this.MenuThongTin.Size = new System.Drawing.Size(118, 32);
            this.MenuThongTin.Text = "Thông tin";
            this.MenuThongTin.Click += new System.EventHandler(this.MenuThongTin_Click);
            // 
            // MenuLich
            // 
            this.MenuLich.Name = "MenuLich";
            this.MenuLich.Size = new System.Drawing.Size(149, 32);
            this.MenuLich.Text = "Lịch làm việc";
            this.MenuLich.Click += new System.EventHandler(this.MenuLich_Click);
            // 
            // MenuLuong
            // 
            this.MenuLuong.Name = "MenuLuong";
            this.MenuLuong.Size = new System.Drawing.Size(133, 32);
            this.MenuLuong.Text = "Chấm Công";
            this.MenuLuong.Click += new System.EventHandler(this.MenuLuong_Click);
            // 
            // MenuTongQuan
            // 
            this.MenuTongQuan.Name = "MenuTongQuan";
            this.MenuTongQuan.Size = new System.Drawing.Size(172, 32);
            this.MenuTongQuan.Text = "Thiết lập lương";
            this.MenuTongQuan.Click += new System.EventHandler(this.MenuTongQuan_Click);
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox1.Image")));
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(20, 17);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(78, 56);
            this.guna2PictureBox1.TabIndex = 15;
            this.guna2PictureBox1.TabStop = false;
            // 
            // PnHienThiNV
            // 
            this.PnHienThiNV.Controls.Add(this.btnXoaNV);
            this.PnHienThiNV.Controls.Add(this.cbbMaNV);
            this.PnHienThiNV.Controls.Add(this.label3);
            this.PnHienThiNV.Controls.Add(this.label2);
            this.PnHienThiNV.Controls.Add(this.btnTimKiemNV);
            this.PnHienThiNV.Controls.Add(this.DvgDSNhanVien);
            this.PnHienThiNV.Controls.Add(this.BtnThemNV);
            this.PnHienThiNV.Controls.Add(this.btnSuaThongTinNV);
            this.PnHienThiNV.Controls.Add(this.textTongNV);
            this.PnHienThiNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnHienThiNV.Location = new System.Drawing.Point(0, 93);
            this.PnHienThiNV.Name = "PnHienThiNV";
            this.PnHienThiNV.Size = new System.Drawing.Size(1025, 631);
            this.PnHienThiNV.TabIndex = 24;
            this.PnHienThiNV.Paint += new System.Windows.Forms.PaintEventHandler(this.PnHienThiNV_Paint);
            // 
            // btnXoaNV
            // 
            this.btnXoaNV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXoaNV.BackColor = System.Drawing.SystemColors.Control;
            this.btnXoaNV.BorderColor = System.Drawing.Color.Empty;
            this.btnXoaNV.BorderRadius = 20;
            this.btnXoaNV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaNV.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnXoaNV.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnXoaNV.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnXoaNV.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnXoaNV.Enabled = false;
            this.btnXoaNV.FillColor = System.Drawing.Color.DeepSkyBlue;
            this.btnXoaNV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnXoaNV.ForeColor = System.Drawing.Color.White;
            this.btnXoaNV.ImageSize = new System.Drawing.Size(22, 22);
            this.btnXoaNV.Location = new System.Drawing.Point(844, 192);
            this.btnXoaNV.Name = "btnXoaNV";
            this.btnXoaNV.Size = new System.Drawing.Size(144, 45);
            this.btnXoaNV.TabIndex = 43;
            this.btnXoaNV.Text = "Sa Thải NV";
            this.btnXoaNV.Click += new System.EventHandler(this.btnXoaNV_Click);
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
            this.cbbMaNV.Location = new System.Drawing.Point(39, 190);
            this.cbbMaNV.Name = "cbbMaNV";
            this.cbbMaNV.Size = new System.Drawing.Size(270, 36);
            this.cbbMaNV.TabIndex = 33;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(41, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(188, 22);
            this.label3.TabIndex = 32;
            this.label3.Text = "Danh Sách Nhân Viên";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(41, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(168, 22);
            this.label2.TabIndex = 31;
            this.label2.Text = "Tổng Số Nhân Viên";
            // 
            // btnTimKiemNV
            // 
            this.btnTimKiemNV.BackColor = System.Drawing.SystemColors.Control;
            this.btnTimKiemNV.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnTimKiemNV.BorderColor = System.Drawing.SystemColors.Control;
            this.btnTimKiemNV.BorderRadius = 40;
            this.btnTimKiemNV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKiemNV.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTimKiemNV.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTimKiemNV.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTimKiemNV.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTimKiemNV.FillColor = System.Drawing.SystemColors.Control;
            this.btnTimKiemNV.Font = new System.Drawing.Font("Segoe UI", 16.2F);
            this.btnTimKiemNV.ForeColor = System.Drawing.SystemColors.Control;
            this.btnTimKiemNV.Image = ((System.Drawing.Image)(resources.GetObject("btnTimKiemNV.Image")));
            this.btnTimKiemNV.ImageSize = new System.Drawing.Size(32, 32);
            this.btnTimKiemNV.Location = new System.Drawing.Point(315, 192);
            this.btnTimKiemNV.Name = "btnTimKiemNV";
            this.btnTimKiemNV.PressedColor = System.Drawing.SystemColors.Control;
            this.btnTimKiemNV.Size = new System.Drawing.Size(60, 40);
            this.btnTimKiemNV.TabIndex = 30;
            this.btnTimKiemNV.Click += new System.EventHandler(this.btnTimKiemNV_Click);
            // 
            // DvgDSNhanVien
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.DvgDSNhanVien.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DvgDSNhanVien.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DvgDSNhanVien.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DvgDSNhanVien.ColumnHeadersHeight = 17;
            this.DvgDSNhanVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DvgDSNhanVien.DefaultCellStyle = dataGridViewCellStyle3;
            this.DvgDSNhanVien.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DvgDSNhanVien.Location = new System.Drawing.Point(45, 260);
            this.DvgDSNhanVien.Name = "DvgDSNhanVien";
            this.DvgDSNhanVien.RowHeadersVisible = false;
            this.DvgDSNhanVien.RowHeadersWidth = 51;
            this.DvgDSNhanVien.RowTemplate.Height = 24;
            this.DvgDSNhanVien.Size = new System.Drawing.Size(943, 332);
            this.DvgDSNhanVien.TabIndex = 29;
            this.DvgDSNhanVien.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.DvgDSNhanVien.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.DvgDSNhanVien.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.DvgDSNhanVien.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.DvgDSNhanVien.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.DvgDSNhanVien.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.DvgDSNhanVien.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DvgDSNhanVien.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.DvgDSNhanVien.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.DvgDSNhanVien.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DvgDSNhanVien.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.DvgDSNhanVien.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.DvgDSNhanVien.ThemeStyle.HeaderStyle.Height = 17;
            this.DvgDSNhanVien.ThemeStyle.ReadOnly = false;
            this.DvgDSNhanVien.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.DvgDSNhanVien.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DvgDSNhanVien.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DvgDSNhanVien.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.DvgDSNhanVien.ThemeStyle.RowsStyle.Height = 24;
            this.DvgDSNhanVien.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DvgDSNhanVien.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.DvgDSNhanVien.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DvgDSNhanVien_CellContentClick);
            // 
            // BtnThemNV
            // 
            this.BtnThemNV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnThemNV.BackColor = System.Drawing.SystemColors.Control;
            this.BtnThemNV.BorderColor = System.Drawing.Color.Empty;
            this.BtnThemNV.BorderRadius = 20;
            this.BtnThemNV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnThemNV.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.BtnThemNV.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.BtnThemNV.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.BtnThemNV.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.BtnThemNV.FillColor = System.Drawing.Color.DeepSkyBlue;
            this.BtnThemNV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BtnThemNV.ForeColor = System.Drawing.Color.White;
            this.BtnThemNV.ImageSize = new System.Drawing.Size(22, 22);
            this.BtnThemNV.Location = new System.Drawing.Point(526, 192);
            this.BtnThemNV.Name = "BtnThemNV";
            this.BtnThemNV.Size = new System.Drawing.Size(144, 45);
            this.BtnThemNV.TabIndex = 28;
            this.BtnThemNV.Text = "Thêm Nhân Viên";
            this.BtnThemNV.Click += new System.EventHandler(this.BtnThemNV_Click_1);
            // 
            // btnSuaThongTinNV
            // 
            this.btnSuaThongTinNV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSuaThongTinNV.BackColor = System.Drawing.SystemColors.Control;
            this.btnSuaThongTinNV.BorderRadius = 20;
            this.btnSuaThongTinNV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSuaThongTinNV.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSuaThongTinNV.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSuaThongTinNV.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSuaThongTinNV.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSuaThongTinNV.Enabled = false;
            this.btnSuaThongTinNV.FillColor = System.Drawing.Color.DeepSkyBlue;
            this.btnSuaThongTinNV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSuaThongTinNV.ForeColor = System.Drawing.Color.White;
            this.btnSuaThongTinNV.ImageSize = new System.Drawing.Size(22, 22);
            this.btnSuaThongTinNV.Location = new System.Drawing.Point(688, 192);
            this.btnSuaThongTinNV.Name = "btnSuaThongTinNV";
            this.btnSuaThongTinNV.Size = new System.Drawing.Size(141, 45);
            this.btnSuaThongTinNV.TabIndex = 27;
            this.btnSuaThongTinNV.Text = "Sửa Thông Tin";
            this.btnSuaThongTinNV.Click += new System.EventHandler(this.btnSuaThongTinNV_Click_1);
            // 
            // textTongNV
            // 
            this.textTongNV.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textTongNV.DefaultText = "";
            this.textTongNV.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.textTongNV.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.textTongNV.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.textTongNV.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.textTongNV.Enabled = false;
            this.textTongNV.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textTongNV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textTongNV.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.textTongNV.Location = new System.Drawing.Point(256, 39);
            this.textTongNV.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textTongNV.Name = "textTongNV";
            this.textTongNV.PasswordChar = '\0';
            this.textTongNV.PlaceholderText = "";
            this.textTongNV.SelectedText = "";
            this.textTongNV.Size = new System.Drawing.Size(229, 37);
            this.textTongNV.TabIndex = 25;
            this.textTongNV.TextChanged += new System.EventHandler(this.textTongNV_TextChanged);
            // 
            // UserControlNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.PnHienThiNV);
            this.Controls.Add(this.guna2Panel1);
            this.Name = "UserControlNhanVien";
            this.Size = new System.Drawing.Size(1025, 724);
            this.Load += new System.EventHandler(this.UserControlNhanVien_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel3.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.PnHienThiNV.ResumeLayout(false);
            this.PnHienThiNV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DvgDSNhanVien)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel PnHienThiNV;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2Button btnTimKiemNV;
        private Guna.UI2.WinForms.Guna2DataGridView DvgDSNhanVien;
        private Guna.UI2.WinForms.Guna2Button BtnThemNV;
        private Guna.UI2.WinForms.Guna2Button btnSuaThongTinNV;
        private Guna.UI2.WinForms.Guna2TextBox textTongNV;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenuThongTin;
        private System.Windows.Forms.ToolStripMenuItem MenuLich;
        private System.Windows.Forms.ToolStripMenuItem MenuLuong;
        private System.Windows.Forms.ToolStripMenuItem MenuTongQuan;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2ComboBox cbbMaNV;
        private Guna.UI2.WinForms.Guna2Button btnXoaNV;
    }
}
