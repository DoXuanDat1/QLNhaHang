using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace QLNhaHang.Menu
{
    public partial class UserMenuItem : UserControl
    {
        Classes.Database dtbase = new Classes.Database();
        public event EventHandler MonUpdated;
        public event EventHandler MonDeleted;
        public UserMenuItem()
        {
            InitializeComponent();
            this.DoubleClick += UserMenuItem_DoubleClick;
        }

        public string TenMon
        {
            get { return txtTenMon.Text; }
            set { txtTenMon.Text = value; }
        }

        public string GiaTien
        {
            get { return txtGiaTien.Text; }
            set { txtGiaTien.Text = value; }
        }

        public string Anh
        {
            get { return ptbAnh.ImageLocation; }
            set { ptbAnh.ImageLocation = value; }
        }

        private void UserMenuItem_DoubleClick(object sender, EventArgs e)
        {
            string tenMon = this.TenMon;
            string giaTien = this.GiaTien;
            string anh = this.Anh;

            DataTable dt = dtbase.ReadData($"SELECT MaDanhMuc FROM MonAn WHERE TenMonAn = N'{this.TenMon}'");
            if (dt.Rows.Count > 0)
            {
                string maDanhMuc = dt.Rows[0]["MaDanhMuc"].ToString();
                DataTable dm = dtbase.ReadData($"SELECT TenDanhMuc FROM DanhMuc WHERE MaDanhMuc = {maDanhMuc}");
                string tendm = dm.Rows[0]["TenDanhMuc"].ToString();

                SuaMon suaMon = new SuaMon(tenMon, giaTien, anh, tendm);
                suaMon.MonUpdated += SuaMon_MonUpdated;
                suaMon.MonDeleted += SuaMon_MonDeleted;
                suaMon.Show();
            }

        }
        public void SuaMon_MonUpdated(object sender, EventArgs e)
        {
            SuaMon suaMon = sender as SuaMon;
            if (suaMon != null)
            {
                this.TenMon = suaMon.TenMon;
                this.GiaTien = suaMon.GiaTien;
                this.Anh = suaMon.Anh;
                
                 MonUpdated?.Invoke(this, EventArgs.Empty);
            }
        }
        public void SuaMon_MonDeleted(object sender, EventArgs e)
        {
            SuaMon suaMon = sender as SuaMon;
            if (suaMon != null)
            {
                this.Parent.Controls.Remove(this);
                MonDeleted?.Invoke(this, EventArgs.Empty);
            }
        }

        private void ptbAnh_Click(object sender, EventArgs e)
        {

        }
    }
}
