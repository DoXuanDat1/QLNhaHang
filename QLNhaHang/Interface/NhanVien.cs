using QLNhaHang.DatBanMonAn;
using QLNhaHang.DGVNhanVien;
using QLNhaHang.Menu;
using QLNhaHang.ThongTinTaiKhoan;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLNhaHang.Interface
{
    public partial class NhanVien : Form
    {

        public NhanVien()
        {
            InitializeComponent();
            UserControlDatBanMonAn defaultMenuPage = new UserControlDatBanMonAn(pnhienthi);
            Addmenu(defaultMenuPage);
        }

        private void btndangxuat_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            Program.MaNV = ""; 

            Form1 loginForm = Application.OpenForms["Form1"] as Form1;
            if (loginForm != null)
            {
                loginForm.ResetLoginForm(); 
                loginForm.Show();
            }
        }


        private void Addmenu(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            pnhienthi.Controls.Clear();
            pnhienthi.Controls.Add(userControl);
            userControl.BringToFront();
        }
        private void btntaikhoan_Click(object sender, EventArgs e)
        {
            TaiKhoan tk = new TaiKhoan();
            Addmenu(tk);
        }

        private void btnlichlamviec_Click(object sender, EventArgs e)
        {
            string manv = Program.MaNV;
            ChiTiet ct = new ChiTiet(manv, true, false);
            Addmenu(ct);
        }

        private void btnchamcong_Click(object sender, EventArgs e)
        {
            string maNV = Program.MaNV;
            ChiTiet ct = new ChiTiet(maNV, false, true);
            Addmenu(ct);
        }

        private void btndatban_Click(object sender, EventArgs e)
        {
            UserControlDatBanMonAn datban = new UserControlDatBanMonAn(pnhienthi);
            Addmenu(datban);
        }
    }
}
