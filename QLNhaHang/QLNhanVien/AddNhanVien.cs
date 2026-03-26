using QLNhaHang.Classes;
using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QLNhaHang.QLNhanVien
{
    public partial class AddNhanVien : Form
    {
        string imageName = "";
        Classes.Database db = new Classes.Database();
        public event Action OnSaveSuccess;

        public AddNhanVien()
        {
            InitializeComponent();
        }

        // Kiểm tra email hợp lệ
        public bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Lấy mã chức vụ từ tên chức vụ
        private string GetMaChucVu(string TenCV)
        {
            DataTable tenCV = db.ReadData("SELECT MaChucVu FROM ChucVu WHERE TenChucVu = N'" + TenCV + "'");
            string MaCV = "";
            if (tenCV.Rows.Count > 0)
            {
                MaCV = tenCV.Rows[0]["MaChucVu"].ToString();
            }
            return MaCV;
        }

        // Load danh sách chức vụ vào combobox
        private void getTenChucVu()
        {
            DataTable tenCV = db.ReadData("SELECT TenChucVu FROM ChucVu");
            cbbChucVu.Items.Clear();

            if (tenCV.Rows.Count > 0)
            {
                foreach (DataRow row in tenCV.Rows)
                {
                    cbbChucVu.Items.Add(row["TenChucVu"].ToString());
                }
            }
        }

        // Sinh mã nhân viên ngẫu nhiên không trùng
        private string GenerateMaNhanVien()
        {
            Random rand = new Random();
            string maNhanVien;
            bool exists;

            do
            {
                int randomNumber = rand.Next(0, 100);
                maNhanVien = "8386" + randomNumber.ToString("D2");

                DataTable dt = db.ReadData($"SELECT COUNT(*) FROM NhanVien WHERE MaNV = N'{maNhanVien}'");
                exists = dt.Rows[0][0].ToString() != "0";
            } while (exists);

            return maNhanVien;
        }

        // Lưu nhân viên mới
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string hoVaTen = txtTenNV.Text.Trim();
            string soDienThoai = txtSoDtNV.Text.Trim();
            string ngaySinh = dtNgaySinh.Value.ToString("yyyy-MM-dd");   // ✅ chuẩn định dạng SQL
            string chucVu = cbbChucVu.Text.Trim();
            string ngayVaoLam = DtNgayVaoLam.Value.ToString("yyyy-MM-dd"); // ✅ chuẩn định dạng SQL
            string soCMND = txtCCCD.Text.Trim();
            string diaChiThuongTru = txtDiaChi.Text.Trim();
            string email = txtEmail.Text.Trim();
            string Anh = imageName;
            string MatKhau = txtMatKhau.Text.Trim();
            string gioiTinh = rdNam.Checked ? "Nam" : rdNu.Checked ? "Nữ" : "";
            string MaChucVu = GetMaChucVu(chucVu);
            bool TrangThai = true;

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Email không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(hoVaTen) || string.IsNullOrWhiteSpace(soDienThoai) ||
                string.IsNullOrWhiteSpace(chucVu) || string.IsNullOrWhiteSpace(txtLuongNV.Text) ||
                string.IsNullOrWhiteSpace(soCMND) || string.IsNullOrWhiteSpace(gioiTinh) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(diaChiThuongTru))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!float.TryParse(txtLuongNV.Text, out float luongGio))
            {
                MessageBox.Show("Lương giờ phải là một số hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string NewMaNV = GenerateMaNhanVien();

                string query =
                    "INSERT INTO NhanVien (MaNV, HoVaTen, SoDienThoai, NgaySinh, MaChucVu, LuongGio, GioiTinh, SoCMND, DiaChiThuongTru, Email, NgayVaoLam, Anh, MatKhau, TrangThai) " +
                    $"VALUES (N'{NewMaNV}', N'{hoVaTen}', N'{soDienThoai}', '{ngaySinh}', N'{MaChucVu}', {luongGio}, " +
                    $"N'{gioiTinh}', N'{soCMND}', N'{diaChiThuongTru}', N'{email}', '{ngayVaoLam}', N'{Anh}', N'{MatKhau}', {(TrangThai ? 1 : 0)})";

                db.ChangeData(query);

                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                OnSaveSuccess?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddNhanVien_Load(object sender, EventArgs e)
        {
            getTenChucVu();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] image;
            OpenFileDialog imageFile = new OpenFileDialog();
            imageFile.Filter = "Bitmap Images|*.bmp|JPEG images|*.jpg|All Files|*.*";
            imageFile.FilterIndex = 2;
            imageFile.InitialDirectory = Application.StartupPath + "\\Images\\Hang";
            if (imageFile.ShowDialog() == DialogResult.OK)
            {
                piBImageNV.Image = Image.FromFile(imageFile.FileName);
                image = imageFile.FileName.ToString().Split('\\');
                imageName = image[image.Length - 1];
            }
        }

        // Giới hạn ký tự số cho SĐT
        private void txtSoDtNV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;

            if (txtSoDtNV.Text.Length >= 10 && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        // Giới hạn số cho lương
        private void txtLuongNV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        // Giới hạn số cho CCCD
        private void txtCCCD_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        // Các event rỗng không cần xử lý
        private void piBImageNV_Click(object sender, EventArgs e) { }
        private void txtEmail_TextChanged(object sender, EventArgs e) { }
        private void txtLuongNV_TextChanged(object sender, EventArgs e) { }
        private void txtCCCD_TextChanged(object sender, EventArgs e) { }
    }
}
