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
using static QLNhaHang.QLNhanVien.UserControlNhanVien;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Text.RegularExpressions;
using System.IO;

namespace QLNhaHang.QLNhanVien
{
    public partial class SuaThongTinNV : Form
    {
        public event Action OnSaveSuccess;
        NhanVien nhanvien = new NhanVien();
        string imageName = "";
        Classes.Database db = new Classes.Database();

        public SuaThongTinNV(NhanVien nhanvien)
        {
            InitializeComponent();
            this.nhanvien = nhanvien;
        }

        public bool IsValidEmail(string email)
        {
            // Biểu thức chính quy để kiểm tra email
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void PanThongTin_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private string GetMaChucVu(string TenCV)
        {
            DataTable tenCV = db.ReadData("Select MaChucVu from ChucVu " +
                                          "where TenChucVu = N'" + TenCV + "'");
            string MaCV = "";
            if (tenCV.Rows.Count > 0)
            {
                MaCV = tenCV.Rows[0]["MaChucVu"].ToString();
            }
            return MaCV;
        }

        private void getTenChucVu()
        {
            DataTable tenCV = db.ReadData("Select TenChucVu from ChucVu ");

            if (tenCV.Rows.Count > 0)
            {
                foreach (DataRow row in tenCV.Rows)
                {
                    cbbChucVu.Items.Add(row["TenChucVu"].ToString());
                }
            }
        }

        private void UpdateNV()
        {
            int maNV = int.Parse(txtMaNV.Text);
            string hoVaTen = txtTenNV.Text;
            string soDienThoai = txtSoDtNV.Text;

            // Dùng DateTime, không dùng ToString trực tiếp
            DateTime ngaySinh = DtNgaySInh.Value;
            DateTime ngayVaoLam = DtNgayVaoLam.Value;

            string chucVu = cbbChucVu.Text;
            float luongGio;
            bool isParsed = float.TryParse(txtLuongNV.Text, out luongGio);
            string gioiTinh = rdNam.Checked ? "Nam" : rdNu.Checked ? "Nữ" : "";
            string MaChucVu = GetMaChucVu(chucVu);
            string soCMND = txtCCCD.Text;
            string diaChiThuongTru = txtDiaChi.Text;
            string email = txtEmail.Text;
            string MatKhau = txtMatKhau.Text;
            string Anh = imageName;

            txtTenNV.Enabled = false;

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Email không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra các trường bắt buộc
            if (
                string.IsNullOrWhiteSpace(hoVaTen) ||
                string.IsNullOrWhiteSpace(diaChiThuongTru) ||
                string.IsNullOrWhiteSpace(soDienThoai) ||
                string.IsNullOrWhiteSpace(chucVu) ||
                string.IsNullOrWhiteSpace(txtLuongNV.Text) ||
                string.IsNullOrWhiteSpace(soCMND) ||
                string.IsNullOrWhiteSpace(gioiTinh) ||
                string.IsNullOrWhiteSpace(email)
            )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!isParsed)
            {
                MessageBox.Show("Lương giờ phải là một số hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Chuẩn hoá ngày cho SQL
                string ngaySinhSql = ngaySinh.ToString("yyyy-MM-dd");
                string ngayVaoLamSql = ngayVaoLam.ToString("yyyy-MM-dd");

                // Câu lệnh SQL để cập nhật nhân viên
                string query =
                    $"UPDATE NhanVien SET " +
                    $"HoVaTen = N'{hoVaTen}', " +
                    $"SoDienThoai = N'{soDienThoai}', " +
                    $"NgaySinh = '{ngaySinhSql}', " +
                    $"MaChucVu = N'{MaChucVu}', " +
                    $"LuongGio = {luongGio}, " +
                    $"GioiTinh = N'{gioiTinh}', " +
                    $"SoCMND = N'{soCMND}', " +
                    $"DiaChiThuongTru = N'{diaChiThuongTru}', " +
                    $"Email = N'{email}', " +
                    $"NgayVaoLam = '{ngayVaoLamSql}', " +
                    $"Anh = N'{Anh}', " +
                    $"MatKhau = N'{MatKhau}' " +
                    $"WHERE MaNV = {maNV}";

                db.ChangeData(query);

                MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                OnSaveSuccess?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SuaThongTinNV_Load(object sender, EventArgs e)
        {
            getTenChucVu();

            if (nhanvien != null)
            {
                txtMaNV.Text = nhanvien.MaNV;
                txtTenNV.Text = nhanvien.TenNV;
                txtSoDtNV.Text = nhanvien.SĐT;
                txtCCCD.Text = nhanvien.SoCCCD;
                txtDiaChi.Text = nhanvien.DiaChi;
                txtLuongNV.Text = nhanvien.LuongGio;
                txtEmail.Text = nhanvien.Email;
                txtMatKhau.Text = nhanvien.MatKhau;

                // Parse ngày sinh & ngày vào làm nếu có
                DateTime tmp;
                if (DateTime.TryParse(nhanvien.NgaySinh, out tmp))
                    DtNgaySInh.Value = tmp;

                if (DateTime.TryParse(nhanvien.NgayVaoLam, out tmp))
                    DtNgayVaoLam.Value = tmp;

                if (nhanvien.GioiTinh == "Nam")
                {
                    rdNam.Checked = true;
                }
                else if (nhanvien.GioiTinh == "Nữ")
                {
                    rdNu.Checked = true;
                }
                else
                {
                    MessageBox.Show("Giới tính không hợp lệ: " + nhanvien.GioiTinh);
                }

                imageName = nhanvien.Anh;
                cbbChucVu.Text = nhanvien.ChucVu;

                string imageFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "imgNhanVien");
                string imagePath = Path.Combine(imageFolderPath, imageName);

                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    piBImageNV.Image = Image.FromFile(imagePath);
                }
                else
                {
                    piBImageNV.Image = null;
                }
            }
            else
            {
                MessageBox.Show("Chưa có thông tin nhân viên để hiển thị.");
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            UpdateNV();
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            string[] image;
            OpenFileDialog imageFile = new OpenFileDialog();
            imageFile.Filter = "Bimap Images|*.bmp|JPEG images|*.jpg|All Files|*.*";
            imageFile.FilterIndex = 2;
            imageFile.InitialDirectory = Application.StartupPath + "\\Images\\Hang";
            if (imageFile.ShowDialog() == DialogResult.OK)
            {
                piBImageNV.Image = Image.FromFile(imageFile.FileName);
                image = imageFile.FileName.ToString().Split('\\');
                imageName = image[image.Length - 1];
            }
        }

        private void txtSoDtNV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtLuongNV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCCCD_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
