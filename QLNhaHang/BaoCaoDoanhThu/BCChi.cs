using QLNhaHang.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLNhaHang.BaoCaoDoanhThu
{
    public partial class BCChi : UserControl
    {
        Classes.Database dtBase = new Classes.Database();
        private Panel _pnhienthi;
        private bool isLuongMode = false;
        private bool isLoaded = false;

        private int? selectedMonth = null;
        private int? selectedQuarter = null;
        private int? selectedYear = null;


        public BCChi(Panel pnhienthi)
        {
            InitializeComponent();
            _pnhienthi = pnhienthi;
            layngay();
        }

        private void layngay()
        {
            lbngayhientai.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void addmenu(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            _pnhienthi.Controls.Clear();
            _pnhienthi.Controls.Add(userControl);
            userControl.BringToFront();
        }

        private void btntrolai_Click(object sender, EventArgs e)
        {
            BCMenu mn = new BCMenu(_pnhienthi);
            addmenu(mn);
        }

        private void Addmenu(UserControl control = null)
        {
            gdgvTC.Controls.Clear();
            if (control != null)
            {
                control.Dock = DockStyle.Fill;
                gdgvTC.Controls.Add(control);
            }
        }
        private void tongchi()
        {
            lbtongthu1.Text = "Tổng Chi:";

            decimal tongChiHangHoa = 0;
            decimal tongChiLuong = 0;

            if (gdgvTC.DataSource is DataTable dt && dt.Rows.Count > 0)
            {
                // Tính Tổng Chi Hàng Hóa
                if (dt.Columns.Contains("DonGia") && dt.Columns.Contains("SoLuong"))
                {
                    tongChiHangHoa = dt.AsEnumerable().Sum(row => Convert.ToDecimal(row["DonGia"]) * Convert.ToInt32(row["SoLuong"]));
                }

                // Tính Tổng Chi Lương
                if (dt.Columns.Contains("Luong"))
                {
                    tongChiLuong = dt.AsEnumerable().Sum(row => Convert.ToDecimal(row["Luong"]));
                }

                // Hiển thị kết quả trên hai dòng
                lbtongthu.Text = $"Hàng Hóa: {tongChiHangHoa:N0}\nLương: {tongChiLuong:N0}";
            }
            else
            {
                lbtongthu.Text = "Hàng Hóa: 0\nLương: 0";
            }

            // Định dạng cột "NgayNhap" nếu tồn tại
            if (gdgvTC.Columns.Contains("NgayNhap"))
            {
                gdgvTC.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }


        private void rbbaocao_CheckedChanged(object sender, EventArgs e)
        {
            Addmenu();
        }

        private void btnluong_Click(object sender, EventArgs e)
        {
            SaveCurrentFilters();
            isLuongMode = true;
            SetControlStatesForLuongMode();
            ApplySavedFilters();

        }

        private void btnhanghoa_Click(object sender, EventArgs e)
        {
            SaveCurrentFilters();
            isLuongMode = false;
            SetControlStatesForHangHoaMode();
            ApplySavedFilters();

        }


        private void SaveCurrentFilters()
        {
            selectedMonth = cbthang.SelectedIndex;
            selectedQuarter = cbquy.SelectedIndex;
            selectedYear = cbnam.SelectedIndex;
        }

        private void ApplySavedFilters()
        {
            if (selectedMonth.HasValue && selectedMonth.Value >= 0)
            {
                cbthang.SelectedIndex = selectedMonth.Value;
                cbthang_SelectedIndexChanged(null, null);
            }
            else if (selectedQuarter.HasValue && selectedQuarter.Value >= 0)
            {
                cbquy.SelectedIndex = selectedQuarter.Value;
                cbquy_SelectedIndexChanged(null, null);
            }
            else if (selectedYear.HasValue && selectedYear.Value >= 0)
            {
                cbnam.SelectedIndex = selectedYear.Value;
                cbnam_SelectedIndexChanged(null, null);
            }
        }


        private void SetControlStatesForLuongMode()
        {
            cbthang.Enabled = true;
            cbquy.Enabled = true;
            cbnam.Enabled = true;
            rbngayhomnay.Enabled = false;
        }

        private void SetControlStatesForHangHoaMode()
        {
            rbngayhomnay.Enabled = true;
            cbthang.Enabled = true;
            cbquy.Enabled = true;
            cbnam.Enabled = true;
        }

        private void BCChi_Load(object sender, EventArgs e)
        {
            List<string> list = new List<string> { "1", "2", "3", "4", "5",
        "6", "7", "8", "9", "10", "11", "12"};
            cbthang.DataSource = list;

            List<string> lst = new List<string> { "1", "2", "3", "4" };
            cbquy.DataSource = lst;

            int currentYear = DateTime.Now.Year;
            List<string> years = new List<string>();
            for (int i = 0; i < 5; i++)
            {
                years.Add((currentYear - i).ToString());
            }
            cbnam.DataSource = years;

            isLoaded = true;
        }

        private void cbthang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;

            if (cbthang.SelectedItem != null)
            {
                rbngayhomnay.Checked = false;
                cbquy.SelectedIndex = -1;
                cbnam.SelectedIndex = -1;

                int selectedMonth;

                if (int.TryParse(cbthang.SelectedItem.ToString(), out selectedMonth))
                {
                    DataTable dt;
                    int year = DateTime.Today.Year;

                    if (isLuongMode)
                    {
                        dt = dtBase.ReadData($@"
                    SELECT NhanVien.MaNV, HoVaTen, SoDienThoai, NgaySinh, BangLuong.Thang, sum(BangLuong.LuongThang) as Luong
                    FROM NhanVien 
                    JOIN BangLuong ON BangLuong.MaNV = NhanVien.MaNV
                    WHERE BangLuong.Thang = {selectedMonth} AND BangLuong.Nam = {year}
                    Group by NhanVien.MaNV, HoVaTen, SoDienThoai, NgaySinh, BangLuong.Thang");
                    }
                    else
                    {
                        dt = dtBase.ReadData($@"
                    SELECT MaChiTietHDNhap, ChiTietHDNhap.MaHoaDon, HoaDonNhap.MaNhaCungCap, HoaDonNhap.NgayNhap, MaNguyenLieu, SoLuong, DonGia 
                    FROM ChiTietHDNhap 
                    JOIN HoaDonNhap ON HoaDonNhap.MaHoaDon = ChiTietHDNhap.MaHoaDon 
                    WHERE MONTH(NgayNhap) = {selectedMonth} AND YEAR(NgayNhap) = {year}");
                    }

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        gdgvTC.DataSource = dt;
                        tongchi();
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu cho tháng này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn tháng hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void cbquy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;

            if (cbquy.SelectedItem != null)
            {
                rbngayhomnay.Checked = false;
                cbthang.SelectedIndex = -1;
                cbnam.SelectedIndex = -1;

                int selectedQuy;

                if (int.TryParse(cbquy.SelectedItem.ToString(), out selectedQuy))
                {
                    DataTable dt;
                    int year = DateTime.Today.Year;

                    if (isLuongMode)
                    {
                        dt = dtBase.ReadData($@"
                    SELECT NhanVien.MaNV, HoVaTen, SoDienThoai, NgaySinh, BangLuong.Thang,sum(BangLuong.LuongThang) as Luong
                    FROM NhanVien 
                    JOIN BangLuong ON BangLuong.MaNV = NhanVien.MaNV
                    WHERE ((BangLuong.Thang - 1) / 3 + 1) = {selectedQuy} AND BangLuong.Nam = {year}
                    Group by NhanVien.MaNV, HoVaTen, SoDienThoai, NgaySinh, BangLuong.Thang");
                    }
                    else
                    {
                        dt = dtBase.ReadData($@"
                    SELECT MaChiTietHDNhap, ChiTietHDNhap.MaHoaDon, HoaDonNhap.MaNhaCungCap, HoaDonNhap.NgayNhap, MaNguyenLieu, SoLuong, DonGia
                    FROM ChiTietHDNhap
                    JOIN HoaDonNhap ON HoaDonNhap.MaHoaDon = ChiTietHDNhap.MaHoaDon 
                    WHERE (MONTH(HoaDonNhap.NgayNhap) - 1) / 3 + 1 = {selectedQuy}
                    AND YEAR(HoaDonNhap.NgayNhap) = {year}");
                    }

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        gdgvTC.DataSource = dt;
                        tongchi();
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu cho quý này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn quý hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void cbnam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;

            if (cbnam.SelectedItem != null)
            {
                rbngayhomnay.Checked = false;
                cbquy.SelectedIndex = -1;
                cbthang.SelectedIndex = -1;

                int selectedYear;

                if (int.TryParse(cbnam.SelectedItem.ToString(), out selectedYear))
                {
                    DataTable dt;

                    if (isLuongMode)
                    {
                        dt = dtBase.ReadData($@"
                        SELECT NhanVien.MaNV, HoVaTen, SoDienThoai, NgaySinh, BangLuong.Nam, SUM(BangLuong.LuongThang) as Luong
                        FROM NhanVien
                        JOIN BangLuong ON BangLuong.MaNV = NhanVien.MaNV
                        WHERE BangLuong.Nam = {selectedYear}
                        GROUP BY NhanVien.MaNV, HoVaTen, SoDienThoai, NgaySinh, BangLuong.Nam");
                    }
                    else
                    {
                        dt = dtBase.ReadData($@"
                    SELECT MaChiTietHDNhap, ChiTietHDNhap.MaHoaDon, HoaDonNhap.MaNhaCungCap, HoaDonNhap.NgayNhap, MaNguyenLieu, SoLuong, DonGia 
                    FROM ChiTietHDNhap 
                    JOIN HoaDonNhap ON HoaDonNhap.MaHoaDon = ChiTietHDNhap.MaHoaDon 
                    WHERE YEAR(HoaDonNhap.NgayNhap) = {selectedYear}");
                    }

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        gdgvTC.DataSource = dt;
                        tongchi();
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu cho năm này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn năm hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void rbngayhomnay_CheckedChanged(object sender, EventArgs e)
        {
            if (rbngayhomnay.Checked)
            {
                cbthang.SelectedIndex = -1;
                cbquy.SelectedIndex = -1;
                cbnam.SelectedIndex = -1;
                DateTime today = DateTime.Today;
                string todayString = today.ToString("yyyy-MM-dd");

                DataTable dt = dtBase.ReadData($@"
            SELECT MaChiTietHDNhap, ChiTietHDNhap.MaHoaDon, HoaDonNhap.MaNhaCungCap,HoaDonNhap.NgayNhap, MaNguyenLieu, SoLuong, DonGia 
            FROM ChiTietHDNhap 
            JOIN HoaDonNhap ON HoaDonNhap.MaHoaDon = ChiTietHDNhap.MaHoaDon 
            WHERE NgayNhap = '{todayString}'");

                gdgvTC.DataSource = dt;
                tongchi();
            }
        }

    }
}
