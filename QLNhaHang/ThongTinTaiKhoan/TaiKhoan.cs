using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QLNhaHang.ThongTinTaiKhoan
{
    public partial class TaiKhoan : UserControl
    {
        Classes.Database dtBase = new Classes.Database();
        private bool isPasswordVisible = true;
        private string imgname;

        public TaiKhoan()
        {
            InitializeComponent();
        }

        private void btndoiMK_Click(object sender, EventArgs e)
        {
            DoiMK doiMK = new DoiMK(this);
            doiMK.ShowDialog();
        }

        public void ReloadInfo()
        {
            thongtin();
        }

        private void thongtin()
        {
            DataTable dt = dtBase.ReadData("SELECT * FROM NhanVien " +
    "JOIN ChucVu ON ChucVu.MaChucVu = NhanVien.MaChucVu " +
    "WHERE MaNV = '" + Program.MaNV + "'"); 

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtmanv.Text = row["MaNV"].ToString();
                txttennv.Text = row["HoVaTen"].ToString();
                txtsdt.Text = row["SoDienThoai"].ToString();
                txtngayvl.Text = Convert.ToDateTime(row["NgayVaoLam"]).ToString("dd/MM/yyyy");
                txtcv.Text = row["TenChucVu"].ToString();
                txtmk.Text = row["MatKhau"].ToString();
                txtvaitro.Text = row["TenChucVu"].ToString();
                txttendangnhap.Text = row["MaNV"].ToString();
                imgname = row["Anh"].ToString();

                if (!string.IsNullOrEmpty(imgname))
                {
                    string imagePath = Path.Combine(Application.StartupPath,"imgNhanVien", imgname);
                    if (File.Exists(imagePath))
                    {
                        pbanhnv.Image = Image.FromFile(imagePath);
                    }
                    else
                    {
                        MessageBox.Show("Ảnh không tồn tại trong thư mục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void TaiKhoan_Load(object sender, EventArgs e)
        {
            thongtin();
            txtmk.UseSystemPasswordChar = true; 
        }

        public void UpdatePassword(string newPassword)
        {
            txtmk.Text = newPassword; 
        }

        private void txtmk_MouseClick(object sender, MouseEventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            txtmk.UseSystemPasswordChar = !isPasswordVisible;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
