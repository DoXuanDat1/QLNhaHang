
using QLNhaHang.BaoCaoDoanhThu;
using QLNhaHang.KhachHang;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using QLNhaHang.ThongKeHoaDon;
using QLNhaHang.QuanLyKho;
using QLNhaHang.QLNhanVien;

namespace QLNhaHang.Interface
{
    public partial class Admin : Form
    {
       

        private void Addmenu(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            pnhienthi.Controls.Clear();
            pnhienthi.Controls.Add(userControl);
            userControl.BringToFront();
        }
       
        private void btndoanhthu_Click(object sender, EventArgs e)
        {
            BCMenu mn = new BCMenu(pnhienthi);
            Addmenu(mn);
        }

        private void btndangxuat_Click(object sender, EventArgs e)
        {
            this.Hide();
            Program.MaNV = "";

            // Lấy lại instance của Form1 và đặt lại các trường đăng nhập
            Form1 loginForm = Application.OpenForms["Form1"] as Form1;
            if (loginForm != null)
            {
                loginForm.ResetLoginForm();
                loginForm.Show();
            }
        }

        private void btnkhachhang_Click(object sender, EventArgs e)
        {
            UserControlKhachHang kh = new UserControlKhachHang();
            Addmenu(kh);
        }

    

        private void btnhoadon_Click_1(object sender, EventArgs e)
        {
            UserHoaDon hoaDon = new UserHoaDon();
            Addmenu(hoaDon);
        }

    

        private void btnkho_Click(object sender, EventArgs e)
        {
            QLKho_Control_UI kho = new QLKho_Control_UI();
            Addmenu(kho);
        }

        private void btnnhanvien_Click(object sender, EventArgs e)
        {
           UserControlNhanVien nv = new UserControlNhanVien();
            Addmenu(nv);
        }
    }
}
