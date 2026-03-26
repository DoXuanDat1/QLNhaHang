namespace QLNhaHang.BaoCaoDoanhThu
{
    partial class BCMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnthu = new Guna.UI2.WinForms.Guna2Button();
            this.btnchi = new Guna.UI2.WinForms.Guna2Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btnthu, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnchi, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1197, 677);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btnthu
            // 
            this.btnthu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnthu.FillColor = System.Drawing.Color.Violet;
            this.btnthu.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnthu.ForeColor = System.Drawing.Color.White;
            this.btnthu.Location = new System.Drawing.Point(3, 3);
            this.btnthu.Name = "btnthu";
            this.btnthu.Size = new System.Drawing.Size(592, 671);
            this.btnthu.TabIndex = 0;
            this.btnthu.Text = "Thu";
            this.btnthu.Click += new System.EventHandler(this.btnthu_Click);
            // 
            // btnchi
            // 
            this.btnchi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnchi.FillColor = System.Drawing.Color.Aqua;
            this.btnchi.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnchi.ForeColor = System.Drawing.Color.Black;
            this.btnchi.Location = new System.Drawing.Point(601, 3);
            this.btnchi.Name = "btnchi";
            this.btnchi.Size = new System.Drawing.Size(593, 671);
            this.btnchi.TabIndex = 1;
            this.btnchi.Text = "Chi";
            this.btnchi.Click += new System.EventHandler(this.btnchi_Click);
            // 
            // BCMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "BCMenu";
            this.Size = new System.Drawing.Size(1197, 677);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private Guna.UI2.WinForms.Guna2Button btnthu;
        private Guna.UI2.WinForms.Guna2Button btnchi;
    }
}
