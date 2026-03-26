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

namespace QLNhaHang.QLNhanVien
{
    public partial class UserControlNhanVien : UserControl
    {
        Classes.Database db = new Classes.Database();

        public UserControlNhanVien()
        {
            InitializeComponent();
        }

        private void BtnThemNV_Click(object sender, EventArgs e)
        {
            AddNhanVien addNhanVien = new AddNhanVien();
            addNhanVien.ShowDialog();
        }

        private void btnSuaThongTinNV_Click(object sender, EventArgs e)
        {
        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }
        private void Addmenu(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            PnHienThiNV.Controls.Clear();
            PnHienThiNV.Controls.Add(userControl);
            userControl.BringToFront();
        }
        private void MenuLich_Click(object sender, EventArgs e)
        {
            LichLamViecControl lichLamViecControl = new LichLamViecControl();
            Addmenu(lichLamViecControl);
        }

        private void MenuLuong_Click(object sender, EventArgs e)
        {
            ChamCongNV chamCongNV = new ChamCongNV();
            chamCongNV.ShowDialog();
        }

        private void MenuThongTin_Click(object sender, EventArgs e)
        {
            ThongTinControl thongTinControl = new ThongTinControl();
            Addmenu(thongTinControl);
        }

        private void BtnThemNV_Click_1(object sender, EventArgs e)
        {

            AddNhanVien addNhanVien = new AddNhanVien();
            addNhanVien.OnSaveSuccess += ShowDS;
            addNhanVien.ShowDialog();
        }

        private void btnSuaThongTinNV_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có dòng nào trong DataGridView được chọn không
                if (DvgDSNhanVien.CurrentRow != null)
                {
                    // Lấy thông tin từ dòng đang chọn
                    NhanVien nhanvien = new NhanVien
                    {
                        MaNV = DvgDSNhanVien.CurrentRow.Cells[0].Value.ToString(),
                        TenNV = DvgDSNhanVien.CurrentRow.Cells[1].Value.ToString(),
                        SĐT = DvgDSNhanVien.CurrentRow.Cells[2].Value.ToString(),
                        NgaySinh = DvgDSNhanVien.CurrentRow.Cells[3].Value.ToString(),
                        ChucVu = DvgDSNhanVien.CurrentRow.Cells[4].Value.ToString(),
                        LuongGio = DvgDSNhanVien.CurrentRow.Cells[5].Value.ToString(),
                        GioiTinh = DvgDSNhanVien.CurrentRow.Cells[6].Value.ToString().Trim(),
                        SoCCCD = DvgDSNhanVien.CurrentRow.Cells[7].Value.ToString(),
                        DiaChi = DvgDSNhanVien.CurrentRow.Cells[8].Value.ToString(),
                        Email = DvgDSNhanVien.CurrentRow.Cells[9].Value.ToString(),
                        NgayVaoLam = DvgDSNhanVien.CurrentRow.Cells[10].Value.ToString(),
                        MatKhau = DvgDSNhanVien.CurrentRow.Cells[11].Value.ToString(),
                        Anh = DvgDSNhanVien.CurrentRow.Cells[12].Value.ToString(),
                    };

                    // Mở form SuaThongTinNV và truyền đối tượng NhanVien vào
                    SuaThongTinNV suaThongTinNV = new SuaThongTinNV(nhanvien);
                    suaThongTinNV.OnSaveSuccess += ShowDS;
                    
                    suaThongTinNV.ShowDialog();
                    

                    // Đăng ký sự kiện để gọi ShowDS khi sửa thành công
                   
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một nhân viên để sửa thông tin.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
        }

        private void MenuTongQuan_Click(object sender, EventArgs e)
        {
            LuongNVControl luongNVControl = new LuongNVControl();
            Addmenu(luongNVControl);
        }

        private void PnHienThiNV_Paint(object sender, PaintEventArgs e)
        {

        }

        public void ShowDS()
        {
            
            DataTable NV = db.ReadData("SELECT MaNV, HoVaTen, SoDienThoai, NgaySinh, " +
                                        "TenChucVu, LuongGio, GioiTinh, SoCMND, DiaChiThuongTru, Email,NgayVaoLam,MatKhau,Anh " +
                                        "FROM NhanVien " +
                                        "JOIN ChucVu ON NhanVien.MaChucVu = ChucVu.MaChucVu" +
                                        " where TrangThai = 1");


            DvgDSNhanVien.DataSource = NV;


            if (NV.Rows.Count > 0)
            {
                
            DvgDSNhanVien.Columns[0].HeaderText = "Mã Nhân Viên";
            DvgDSNhanVien.Columns[1].HeaderText = "Họ và Tên";
            DvgDSNhanVien.Columns[2].HeaderText = "Số Điện Thoại";
            DvgDSNhanVien.Columns[3].HeaderText = "Ngày Sinh";
            DvgDSNhanVien.Columns[4].HeaderText = "Chức Vụ";
            DvgDSNhanVien.Columns[5].HeaderText = "Lương Giờ";
            DvgDSNhanVien.Columns[6].HeaderText = "Giới Tính";
            DvgDSNhanVien.Columns[7].HeaderText = "Số CMND";
            DvgDSNhanVien.Columns[8].HeaderText = "Địa Chỉ Thường Trú";
            DvgDSNhanVien.Columns[9].HeaderText = "Email";
            DvgDSNhanVien.Columns[10].HeaderText = "Ngày vào Làm";
            DvgDSNhanVien.Columns[11].HeaderText = "Mật Khẩu";
            DvgDSNhanVien.Columns[12].HeaderText = "Ảnh";
            }
            
        }
        private void showDVG()
        {
            DvgDSNhanVien.Columns[0].HeaderText = "Mã Nhân Viên";
            DvgDSNhanVien.Columns[1].HeaderText = "Họ và Tên";
            DvgDSNhanVien.Columns[2].HeaderText = "Số Điện Thoại";
            DvgDSNhanVien.Columns[3].HeaderText = "Ngày Sinh";
            DvgDSNhanVien.Columns[4].HeaderText = "Chức Vụ";
            DvgDSNhanVien.Columns[5].HeaderText = "Lương Giờ";
            DvgDSNhanVien.Columns[6].HeaderText = "Giới Tính";
            DvgDSNhanVien.Columns[7].HeaderText = "Số CMND";
            DvgDSNhanVien.Columns[8].HeaderText = "Địa Chỉ Thường Trú";
            DvgDSNhanVien.Columns[9].HeaderText = "Email";
            DvgDSNhanVien.Columns[10].HeaderText = "Ngày vào Làm";
            DvgDSNhanVien.Columns[11].HeaderText = "Mật Khẩu";
            DvgDSNhanVien.Columns[12].HeaderText = "Ảnh";
        }
        private void TongNV()
        {
            DataTable tongNV = db.ReadData("select Count(*) as Tong\r\nfrom NhanVien where TrangThai = 1 ");
            string TongNV = tongNV.Rows[0]["Tong"].ToString();
            textTongNV.Text = TongNV;
        }
        private void ShowMaNV()
        {
            DataTable dataTable = db.ReadData($"select MaNV from NhanVien where TrangThai =1");

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    cbbMaNV.Items.Add(row["MaNV"].ToString());
                }
            }
        }
        private void UserControlNhanVien_Load(object sender, EventArgs e)
        {
            //Hiện thị bảng Danh Sách NV
            ShowDS();

            //Hiện thị tỏng NV
            TongNV();
           ShowMaNV();

           

        }

       
        private void DvgDSNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSuaThongTinNV.Enabled = true;
            btnXoaNV.Enabled = true;
        }

        private void btnTimKiemNV_Click(object sender, EventArgs e)
        {
            string MaNV = cbbMaNV.Text;
            //Tìm kiếm NV theo MNV

            DataTable NV = db.ReadData("SELECT MaNV, HoVaTen, SoDienThoai, NgaySinh, " +
                                       "TenChucVu, LuongGio, GioiTinh, SoCMND, DiaChiThuongTru, Email,NgayVaoLam,MatKhau,Anh " +
                                       "FROM NhanVien " +
                                       "JOIN ChucVu ON NhanVien.MaChucVu = ChucVu.MaChucVu " +
                                       $"where MaNV = '{MaNV}'");
            DvgDSNhanVien.DataSource = NV;
            showDVG();
        }

        private void btnXoaNV_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có dòng nào trong DataGridView được chọn không
                if (DvgDSNhanVien.CurrentRow != null)
                {
                    // Lấy thông tin từ dòng đang chọn
                    NhanVien nhanvien = new NhanVien
                    {
                        MaNV = DvgDSNhanVien.CurrentRow.Cells[0].Value.ToString(),
                        TenNV = DvgDSNhanVien.CurrentRow.Cells[1].Value.ToString(),
                        SĐT = DvgDSNhanVien.CurrentRow.Cells[2].Value.ToString(),
                        NgaySinh = DvgDSNhanVien.CurrentRow.Cells[3].Value.ToString(),
                        ChucVu = DvgDSNhanVien.CurrentRow.Cells[4].Value.ToString(),
                        LuongGio = DvgDSNhanVien.CurrentRow.Cells[5].Value.ToString(),
                        GioiTinh = DvgDSNhanVien.CurrentRow.Cells[6].Value.ToString().Trim(),
                        SoCCCD = DvgDSNhanVien.CurrentRow.Cells[7].Value.ToString(),
                        DiaChi = DvgDSNhanVien.CurrentRow.Cells[8].Value.ToString(),
                        Email = DvgDSNhanVien.CurrentRow.Cells[9].Value.ToString(),
                        NgayVaoLam = DvgDSNhanVien.CurrentRow.Cells[10].Value.ToString(),
                        MatKhau = DvgDSNhanVien.CurrentRow.Cells[11].Value.ToString(),
                        Anh = DvgDSNhanVien.CurrentRow.Cells[12].Value.ToString(),
                    };

                    // Mở form SuaThongTinNV và truyền đối tượng NhanVien vào
                    XaThaiNhanVien xaThaiNhan = new XaThaiNhanVien(nhanvien);
                    xaThaiNhan.OnSaveSuccess += ShowDS;
                    xaThaiNhan.OnSaveSuccess += TongNV;
                    xaThaiNhan.OnSaveSuccess += ShowMaNV;
                    xaThaiNhan.ShowDialog();

                    // Đăng ký sự kiện để gọi ShowDS khi sửa thành công

                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một nhân viên để xa thải.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
        }

        private void textTongNV_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
