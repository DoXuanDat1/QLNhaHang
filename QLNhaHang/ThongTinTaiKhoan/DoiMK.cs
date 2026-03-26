using QLNhaHang.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLNhaHang.ThongTinTaiKhoan
{ 
    public partial class DoiMK : Form
    {
        Classes.Database dtBase = new Classes.Database();
        private TaiKhoan _taiKhoanForm;
        public DoiMK(TaiKhoan taiKhoanForm)
        {
            InitializeComponent();
            _taiKhoanForm = taiKhoanForm;
        }
        private void btnhuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnxacnhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtmkmoi.Text) || string.IsNullOrWhiteSpace(txtxacnhanmk.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới và xác nhận mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtmkmoi.Text.Trim() != txtxacnhanmk.Text.Trim())
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp với mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNV = Program.MaNV;
            string newPassword = txtmkmoi.Text.Trim();

            string updateQuery = "UPDATE NhanVien SET MatKhau = '" + newPassword + "' WHERE MaNV = '" + maNV + "'";

            try
            {
                dtBase.ChangeData(updateQuery);
                MessageBox.Show("Mật khẩu đã được cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (_taiKhoanForm != null)
                {
                    _taiKhoanForm.UpdatePassword(newPassword);
                }

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình cập nhật mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DoiMK_Load(object sender, EventArgs e)
        {

        }
    }
}
