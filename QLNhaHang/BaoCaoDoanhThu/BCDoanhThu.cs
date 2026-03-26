using QLNhaHang.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QLNhaHang.BaoCaoDoanhThu
{
    public partial class BCDoanhThu : UserControl
    {
        Classes.Database dtBase = new Classes.Database();
        private Panel pnhienthi;
        private bool isLoaded = false;

        public BCDoanhThu(Panel pnhienthi)
        {
            InitializeComponent();
            layngay();
            this.pnhienthi = pnhienthi;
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

        private void layngay()
        {
            lbngayhientai.Text = DateTime.Now.ToString("dd/MM/yyyy");
        }

        private void tongthu()
        {
            lbtongthu1.Text = "Tổng Thu:";
            if (gdgvTC.DataSource is DataTable dt && dt.Rows.Count > 0)
            {
                decimal tongThu = dt.AsEnumerable().Sum(row => row.Field<decimal>("TongTien"));
                lbtongthu.Text = tongThu.ToString();
            }
            else
            {
                lbtongthu.Text = "0";
            }

            if (gdgvTC.Columns.Contains("NgayXuat"))
            {
                gdgvTC.Columns["NgayXuat"].DefaultCellStyle.Format = "dd/MM/yyyy"; // Set date format
            }
        }

        private void rbngayhomnay_CheckedChanged(object sender, EventArgs e)
        {
            if (rbngayhomnay.Checked)
            {
                // Bỏ chọn các ComboBox
                cbthang.SelectedIndex = -1;
                cbquy.SelectedIndex = -1;
                cbnam.SelectedIndex = -1;

                // Lấy ngày hiện tại theo định dạng MM/dd/yyyy
                string todayString = DateTime.Now.ToString("MM/dd/yyyy");

                // Truy vấn dữ liệu
                DataTable dt = dtBase.ReadData($@"
            SELECT MaHoaDon, NgayXuat, MaKhachHang, MaNV, MaBan, MaVoucher, TongTien 
            FROM HoaDon 
            WHERE CONVERT(VARCHAR, NgayXuat, 101) = '{todayString}'");

                if (dt != null && dt.Rows.Count > 0)
                {
                    // Gán dữ liệu vào DataGridView
                    gdgvTC.DataSource = dt;
                    tongthu();
                }
                else
                {
                    // Thông báo nếu không có dữ liệu
                    MessageBox.Show("Không có dữ liệu cho ngày hôm nay.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    gdgvTC.DataSource = null;
                }
            }
        }


        private void rbbaocao_CheckedChanged(object sender, EventArgs e)
        {
            Addmenu();
        }

        private void addmenu(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            pnhienthi.Controls.Clear();
            pnhienthi.Controls.Add(userControl);
            userControl.BringToFront();
        }

        private void btntrolai_Click(object sender, EventArgs e)
        {
            BCMenu mn = new BCMenu(pnhienthi);
            addmenu(mn);
        }

        private void BCDoanhThu_Load(object sender, EventArgs e)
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
                    DataTable thang = dtBase.ReadData($@"
                SELECT MaHoaDon, NgayXuat, MaKhachHang, MaNV, MaBan, TongTien 
                FROM HoaDon 
                WHERE MONTH(NgayXuat) = {selectedMonth}");

                    if (thang != null && thang.Rows.Count > 0)
                    {
                        gdgvTC.DataSource = thang;
                        tongthu();
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu cho tháng này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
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
                    int year = DateTime.Today.Year;
                    string monthsInQuarter;

                    switch (selectedQuy)
                    {
                        case 1:
                            monthsInQuarter = "1, 2, 3"; 
                            break;
                        case 2:
                            monthsInQuarter = "4, 5, 6"; 
                            break;
                        case 3:
                            monthsInQuarter = "7, 8, 9"; 
                            break;
                        case 4:
                            monthsInQuarter = "10, 11, 12"; 
                            break;
                        default:
                            MessageBox.Show("Quý không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                    }

                    DataTable Quy = dtBase.ReadData($@"
                SELECT 
                    MaHoaDon, NgayXuat, MaKhachHang, MaNV, MaBan, TongTien
                FROM HoaDon
                WHERE MONTH(NgayXuat) IN ({monthsInQuarter}) 
                AND YEAR(NgayXuat) = {year}");

                    if (Quy != null && Quy.Rows.Count > 0)
                    {
                        gdgvTC.DataSource = Quy;
                        tongthu();
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu cho quý này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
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
                    DataTable nam = dtBase.ReadData($@"
                SELECT MaHoaDon, NgayXuat, MaKhachHang, MaNV, MaBan, TongTien 
                FROM HoaDon 
                WHERE YEAR(NgayXuat) = {selectedYear}");

                    if (nam != null && nam.Rows.Count > 0)
                    {
                        gdgvTC.DataSource = nam;
                        tongthu();
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu cho năm này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

    }
}
