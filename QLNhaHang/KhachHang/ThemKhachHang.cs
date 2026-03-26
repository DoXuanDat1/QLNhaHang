using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLNhaHang.KhachHang
{
    public partial class ThemKhachHang : Form
    {
        private Classes.Database dtBase = new Classes.Database();
        public ThemKhachHang()
        {
            InitializeComponent();
            
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            
        }

      
        private void luu_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(HoKhachHang.Text) || !Regex.IsMatch(HoKhachHang.Text, @"^[\p{L}\s]+$"))
            {
                MessageBox.Show("Họ Khách Hàng không được bỏ trống và phải chỉ chứa chữ cái hoặc khoảng trắng.");
                return;
            }

            if (string.IsNullOrWhiteSpace(tenKH.Text) || !Regex.IsMatch(tenKH.Text, @"^[\p{L}\s]+$"))
            {
                MessageBox.Show("Tên Khách Hàng không được bỏ trống và phải chỉ chứa chữ cái hoặc khoảng trắng.");
                return;
            }
            if (!nam.Checked && !nu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(sdt.Text) || sdt.Text.Length != 10 || !sdt.Text.All(char.IsDigit))
            {
                MessageBox.Show("Số Điện Thoại phải đủ 10 số và không có chữ cái nào.");
                return;
            }


            var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn thêm khách hàng không?", "Xác nhận lưu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                
                string hoKH = HoKhachHang.Text.Trim();
                string tenKhachHang = tenKH.Text.Trim();
                string soDienThoai = sdt.Text.Trim();
                string ngaySinh = ngays.Text.Trim();
                string email = txtemail.Text.Trim();
                string noiSinh = txtnoisinh.Text.Trim();
                string gioiTinh = nam.Checked ? "Nam" : (nu.Checked ? "Nữ" : "");
                string soCMND = cccd.Text.Trim();

                string insertKhachHangQuery = $"INSERT INTO KhachHang (HoKH,TenKH, SoDienThoai, NgaySinh, Email, NoiSinh, GioiTinh,SoCMND,TrangThai)" +
                                              $"VALUES (N'{hoKH}', N'{tenKhachHang}', N'{soDienThoai}', N'{ngaySinh}',N'{email}',N'{noiSinh}',N'{gioiTinh}',N'{soCMND}',N'{1}')";

                //string insertKhachHangQuery = $"INSERT INTO KhachHang (MaKh, HoKH,TenKH, SoDienThoai, NgaySinh, Email, NoiSinh, GioiTinh,SoCMND) " +
                //                              $"VALUES (N'{maKhachHang}',N'{hoKH}', N'{tenKhachHang}', N'{soDienThoai}', N'{ngaySinh}',N'{email}',N'{noiSinh}',N'{gioiTinh}',N'{soCMND}')";



                try
                {

                    dtBase.ChangeData(insertKhachHangQuery);
                    MessageBox.Show("Khách hàng đã được thêm!!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();

                }
                catch (Exception ex)
                {

                    MessageBox.Show("Có lỗi xảy ra khi cập nhật thông tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void sdt_TextChanged(object sender, EventArgs e)
        {
            
            if (!sdt.Text.All(char.IsDigit))
            {
                MessageBox.Show("Số Điện Thoại chỉ được chứa số.");
                sdt.Text = ""; 
            }
        }

        private void thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
