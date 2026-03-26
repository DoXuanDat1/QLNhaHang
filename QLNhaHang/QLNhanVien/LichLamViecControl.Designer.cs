namespace QLNhaHang.QLNhanVien
{
    partial class LichLamViecControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cbbMaNV = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnTimKiemMNV = new Guna.UI2.WinForms.Guna2Button();
            this.DvgLichLV = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btnLuu = new Guna.UI2.WinForms.Guna2Button();
            this.btnThem = new Guna.UI2.WinForms.Guna2Button();
            this.btnSua = new Guna.UI2.WinForms.Guna2Button();
            this.cbbCaLam = new Guna.UI2.WinForms.Guna2ComboBox();
            this.DateNgayLam = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.txtTenNV = new Guna.UI2.WinForms.Guna2TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMaLich = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtTimKiemNgayLV = new Guna.UI2.WinForms.Guna2Button();
            this.DateSearchLamViec = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.rdtLapLaiLich = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.DvgLichLV)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbMaNV
            // 
            this.cbbMaNV.BackColor = System.Drawing.Color.Transparent;
            this.cbbMaNV.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbbMaNV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMaNV.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbbMaNV.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbbMaNV.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbbMaNV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbbMaNV.ItemHeight = 30;
            this.cbbMaNV.Location = new System.Drawing.Point(56, 50);
            this.cbbMaNV.Name = "cbbMaNV";
            this.cbbMaNV.Size = new System.Drawing.Size(270, 36);
            this.cbbMaNV.TabIndex = 0;
            this.cbbMaNV.SelectedIndexChanged += new System.EventHandler(this.cbbMaNV_SelectedIndexChanged);
            // 
            // btnTimKiemMNV
            // 
            this.btnTimKiemMNV.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTimKiemMNV.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTimKiemMNV.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTimKiemMNV.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTimKiemMNV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTimKiemMNV.ForeColor = System.Drawing.Color.White;
            this.btnTimKiemMNV.Location = new System.Drawing.Point(356, 50);
            this.btnTimKiemMNV.Name = "btnTimKiemMNV";
            this.btnTimKiemMNV.Size = new System.Drawing.Size(160, 42);
            this.btnTimKiemMNV.TabIndex = 1;
            this.btnTimKiemMNV.Text = "Tìm Kiếm Mã NV";
            this.btnTimKiemMNV.Click += new System.EventHandler(this.btnTimKiemMNV_Click);
            // 
            // DvgLichLV
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.DvgLichLV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.DvgLichLV.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DvgLichLV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DvgLichLV.ColumnHeadersHeight = 17;
            this.DvgLichLV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DvgLichLV.DefaultCellStyle = dataGridViewCellStyle3;
            this.DvgLichLV.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DvgLichLV.Location = new System.Drawing.Point(56, 288);
            this.DvgLichLV.Name = "DvgLichLV";
            this.DvgLichLV.RowHeadersVisible = false;
            this.DvgLichLV.RowHeadersWidth = 51;
            this.DvgLichLV.RowTemplate.Height = 24;
            this.DvgLichLV.Size = new System.Drawing.Size(990, 206);
            this.DvgLichLV.TabIndex = 2;
            this.DvgLichLV.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.DvgLichLV.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.DvgLichLV.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.DvgLichLV.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.DvgLichLV.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.DvgLichLV.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.DvgLichLV.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DvgLichLV.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.DvgLichLV.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.DvgLichLV.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DvgLichLV.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.DvgLichLV.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.DvgLichLV.ThemeStyle.HeaderStyle.Height = 17;
            this.DvgLichLV.ThemeStyle.ReadOnly = false;
            this.DvgLichLV.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.DvgLichLV.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DvgLichLV.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DvgLichLV.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.DvgLichLV.ThemeStyle.RowsStyle.Height = 24;
            this.DvgLichLV.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DvgLichLV.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.DvgLichLV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DvgLichLV_CellClick);
            this.DvgLichLV.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DvgLichLV_CellContentClick);
            this.DvgLichLV.DoubleClick += new System.EventHandler(this.DvgLichLV_DoubleClick);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLuu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLuu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLuu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLuu.Enabled = false;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(718, 522);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(106, 35);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnThem
            // 
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThem.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnThem.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnThem.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnThem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(540, 522);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(106, 35);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSua.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSua.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSua.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSua.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSua.Enabled = false;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(887, 522);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(106, 35);
            this.btnSua.TabIndex = 5;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // cbbCaLam
            // 
            this.cbbCaLam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbbCaLam.BackColor = System.Drawing.Color.Transparent;
            this.cbbCaLam.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbbCaLam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbCaLam.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbbCaLam.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbbCaLam.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbbCaLam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbbCaLam.ItemHeight = 30;
            this.cbbCaLam.Location = new System.Drawing.Point(819, 133);
            this.cbbCaLam.Name = "cbbCaLam";
            this.cbbCaLam.Size = new System.Drawing.Size(225, 36);
            this.cbbCaLam.TabIndex = 9;
            // 
            // DateNgayLam
            // 
            this.DateNgayLam.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.DateNgayLam.Checked = true;
            this.DateNgayLam.CustomFormat = "dd/MM/yyyy";
            this.DateNgayLam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.DateNgayLam.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DateNgayLam.Location = new System.Drawing.Point(819, 207);
            this.DateNgayLam.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.DateNgayLam.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.DateNgayLam.Name = "DateNgayLam";
            this.DateNgayLam.Size = new System.Drawing.Size(225, 36);
            this.DateNgayLam.TabIndex = 10;
            this.DateNgayLam.Value = new System.DateTime(2024, 11, 6, 13, 26, 31, 824);
            this.DateNgayLam.ValueChanged += new System.EventHandler(this.DateNgayLam_ValueChanged);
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
            this.txtTenNV.Location = new System.Drawing.Point(233, 203);
            this.txtTenNV.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTenNV.Name = "txtTenNV";
            this.txtTenNV.PasswordChar = '\0';
            this.txtTenNV.PlaceholderText = "";
            this.txtTenNV.SelectedText = "";
            this.txtTenNV.Size = new System.Drawing.Size(229, 36);
            this.txtTenNV.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(52, 211);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 24);
            this.label1.TabIndex = 12;
            this.label1.Text = "Tên nhân viên";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(646, 141);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 24);
            this.label2.TabIndex = 13;
            this.label2.Text = " Ca làm";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(638, 215);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 24);
            this.label3.TabIndex = 14;
            this.label3.Text = " Ngày làm";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(52, 137);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 24);
            this.label4.TabIndex = 16;
            this.label4.Text = "Mã Lịch";
            // 
            // txtMaLich
            // 
            this.txtMaLich.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMaLich.DefaultText = "";
            this.txtMaLich.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtMaLich.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtMaLich.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMaLich.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMaLich.Enabled = false;
            this.txtMaLich.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMaLich.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMaLich.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtMaLich.Location = new System.Drawing.Point(233, 129);
            this.txtMaLich.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtMaLich.Name = "txtMaLich";
            this.txtMaLich.PasswordChar = '\0';
            this.txtMaLich.PlaceholderText = "Mã lịch tự động";
            this.txtMaLich.SelectedText = "";
            this.txtMaLich.Size = new System.Drawing.Size(229, 36);
            this.txtMaLich.TabIndex = 15;
            // 
            // txtTimKiemNgayLV
            // 
            this.txtTimKiemNgayLV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiemNgayLV.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.txtTimKiemNgayLV.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.txtTimKiemNgayLV.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.txtTimKiemNgayLV.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.txtTimKiemNgayLV.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTimKiemNgayLV.ForeColor = System.Drawing.Color.White;
            this.txtTimKiemNgayLV.Location = new System.Drawing.Point(938, 49);
            this.txtTimKiemNgayLV.Name = "txtTimKiemNgayLV";
            this.txtTimKiemNgayLV.Size = new System.Drawing.Size(106, 35);
            this.txtTimKiemNgayLV.TabIndex = 18;
            this.txtTimKiemNgayLV.Text = "Tìm Kiếm";
            this.txtTimKiemNgayLV.Click += new System.EventHandler(this.txtTimKiemNgayLV_Click);
            // 
            // DateSearchLamViec
            // 
            this.DateSearchLamViec.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.DateSearchLamViec.Checked = true;
            this.DateSearchLamViec.CustomFormat = "dd/M/yyyy";
            this.DateSearchLamViec.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.DateSearchLamViec.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DateSearchLamViec.Location = new System.Drawing.Point(650, 48);
            this.DateSearchLamViec.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.DateSearchLamViec.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.DateSearchLamViec.Name = "DateSearchLamViec";
            this.DateSearchLamViec.Size = new System.Drawing.Size(250, 36);
            this.DateSearchLamViec.TabIndex = 19;
            this.DateSearchLamViec.Value = new System.DateTime(2024, 11, 6, 13, 26, 31, 824);
            // 
            // rdtLapLaiLich
            // 
            this.rdtLapLaiLich.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.rdtLapLaiLich.AutoSize = true;
            this.rdtLapLaiLich.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdtLapLaiLich.Font = new System.Drawing.Font("Microsoft YaHei", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdtLapLaiLich.ForeColor = System.Drawing.Color.Red;
            this.rdtLapLaiLich.Location = new System.Drawing.Point(56, 525);
            this.rdtLapLaiLich.Name = "rdtLapLaiLich";
            this.rdtLapLaiLich.Size = new System.Drawing.Size(190, 28);
            this.rdtLapLaiLich.TabIndex = 20;
            this.rdtLapLaiLich.TabStop = true;
            this.rdtLapLaiLich.Text = "Lặp Lại Hàng Tuần";
            this.rdtLapLaiLich.UseVisualStyleBackColor = true;
            // 
            // LichLamViecControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.rdtLapLaiLich);
            this.Controls.Add(this.DateSearchLamViec);
            this.Controls.Add(this.txtTimKiemNgayLV);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtMaLich);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTenNV);
            this.Controls.Add(this.DateNgayLam);
            this.Controls.Add(this.cbbCaLam);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.DvgLichLV);
            this.Controls.Add(this.btnTimKiemMNV);
            this.Controls.Add(this.cbbMaNV);
            this.Name = "LichLamViecControl";
            this.Size = new System.Drawing.Size(1107, 630);
            this.Load += new System.EventHandler(this.LichLamViecControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DvgLichLV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2ComboBox cbbMaNV;
        private Guna.UI2.WinForms.Guna2Button btnTimKiemMNV;
        private Guna.UI2.WinForms.Guna2DataGridView DvgLichLV;
        private Guna.UI2.WinForms.Guna2Button btnLuu;
        private Guna.UI2.WinForms.Guna2Button btnThem;
        private Guna.UI2.WinForms.Guna2Button btnSua;
        private Guna.UI2.WinForms.Guna2ComboBox cbbCaLam;
        private Guna.UI2.WinForms.Guna2DateTimePicker DateNgayLam;
        private Guna.UI2.WinForms.Guna2TextBox txtTenNV;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2TextBox txtMaLich;
        private Guna.UI2.WinForms.Guna2Button txtTimKiemNgayLV;
        private Guna.UI2.WinForms.Guna2DateTimePicker DateSearchLamViec;
        private System.Windows.Forms.RadioButton rdtLapLaiLich;
    }
}
