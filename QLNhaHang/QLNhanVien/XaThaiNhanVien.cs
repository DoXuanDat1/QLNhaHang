using QLNhaHang.QuanLyKho.Model;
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
using DocumentFormat.OpenXml.Drawing.Charts;

namespace QLNhaHang.QLNhanVien
{
    public partial class XaThaiNhanVien : Form
    {
        public event Action OnSaveSuccess;
        NhanVien nhanvien = new NhanVien();
        Classes.Database db = new Classes.Database();
        public XaThaiNhanVien( NhanVien nhanVien)
        {
            InitializeComponent();
            this.nhanvien = nhanVien;
        }

        private void XaThaiNhanVien_Load(object sender, EventArgs e)
        {
            if (nhanvien != null)
            {
                txtMaNV.Text = nhanvien.MaNV;
                txtTenNV.Text = nhanvien.TenNV;
            }else
            {
                MessageBox.Show("Chưa có thông tin nhân viên để hiển thị.");
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string MaNV = txtMaNV.Text;
            try
            {
                if (rdtTrangThai.Checked)
                {
                    DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn sa thải nhân viên này không?",
                                          "Xác nhận",
                                          MessageBoxButtons.YesNo,
                                          MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        string xoaNV = "update NhanVien " +
                                       "set TrangThai = 0 " +
                                      $"where MaNV = {MaNV}";
                        string XoaLichNV = $"delete from LichLamViecNhanVien where MaNV = {MaNV}";
                        db.ChangeData(xoaNV);
                        db.ChangeData(XoaLichNV);
                        MessageBox.Show("Xa thải nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        OnSaveSuccess?.Invoke();
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng Click đồng ý để xác nhận xa thải nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            
           
        }
        private bool isHandlingChange = false;
        private void rdtTrangThai_CheckedChanged(object sender, EventArgs e)
        {

            
        }

        private void rdtTrangThai_Click(object sender, EventArgs e)
        {
            
        }

        private void rdtTrangThai_MouseClick(object sender, MouseEventArgs e)
        {
        }
    }
}
