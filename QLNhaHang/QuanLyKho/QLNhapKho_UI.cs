using QLNhaHang.QuanLyKho;
using QLNhaHang.QuanLyKho.FormThongTinVaNhapLieu;
using QLNhaHang.QuanLyKho.Model;
using Guna.UI2.WinForms;
using QLNhaHang.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLNhaHang.QuanLyKho
{
    
    public partial class QLNhapKho_UI : UserControl
    {
        int maNv;
        string tenNv;
        Guna2Panel panel;
        Classes.Database dtBase = new Classes.Database();
        private List<HoaDon> danhSachHoaDon;
        private BindingSource bindingSource = new BindingSource();
        

        public QLNhapKho_UI(int maNv, string tenNv,Guna2Panel panel)
        {
            InitializeComponent();
            cbLoc.SelectedIndexChanged += cbLoc_SelectedIndexChanged;
            this.maNv = maNv;
            this.tenNv = tenNv;
            this.panel = panel;
            
        }
        private async void QLNhapKho_UI_Load(object sender, EventArgs e)
        {
            setUpCbLoc();
            await LayDuLieuAsync();
            setupDataGridView(dataHoaDonNhap);
        }
        

        private void setUpCbLoc()
        {
            cbLoc.DataSource = new List<string> { "Gần đây nhất", "Trong ngày", "Trong tuần", "Trong tháng","Tổng tiền" };
        }

        DataGridViewButtonColumn setUpButtonColumn(string name, string textShow)
        {
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
            btn.Name = name;
            btn.HeaderText = textShow;
            btn.Text = textShow;
            btn.UseColumnTextForButtonValue = true;
            return btn;
        }

        public async Task LayDuLieuAsync()
        {
            lbWait.Visible = true;
            lbWait.Text = "Đang lấy dữ liệu";

            DataTable danhsach = dtBase.ReadData(
                "SELECT HoaDonNhap.MaHoaDon, HoaDonNhap.NgayNhap, HoaDonNhap.MaNhaCungCap, NhaCungCap.TenNhaCungCap, " +
                "NhaCungCap.SoDienThoai, SUM(ChiTietHDNhap.DonGia * ChiTietHDNhap.SoLuong) AS TongTien " +
                "FROM HoaDonNhap " +
                "JOIN NhaCungCap ON HoaDonNhap.MaNhaCungCap = NhaCungCap.MaNhaCungCap " +
                "JOIN ChiTietHDNhap ON HoaDonNhap.MaHoaDon = ChiTietHDNhap.MaHoaDon " +
                "WHERE NgayNhap >= DATEADD(MONTH, -12, GETDATE()) " +
                "GROUP BY HoaDonNhap.MaHoaDon, HoaDonNhap.NgayNhap, HoaDonNhap.MaNhaCungCap, NhaCungCap.TenNhaCungCap, NhaCungCap.SoDienThoai " +
                "ORDER BY NgayNhap DESC"
            );
            await Task.Delay(1000);

            lbWait.Text = "";
            lbWait.Visible = false;

            danhSachHoaDon = new List<HoaDon>();

            foreach (DataRow row in danhsach.Rows)
            {
                HoaDon hd = new HoaDon
                {
                    MaHoaDon = row["MaHoaDon"].ToString(),
                    MaNhaCungCap = row["MaNhaCungCap"].ToString(),
                    TenNhaCungCap = row["TenNhaCungCap"].ToString(),
                    SDT = row["SoDienThoai"].ToString(),
                    TongTien = row["TongTien"].ToString(),
                    NgayNhap = DateTime.TryParse(row["NgayNhap"].ToString(), out DateTime ngayNhapDate)
                                ? ngayNhapDate.ToString("dd/MM/yyyy")
                                : string.Empty
                };

                danhSachHoaDon.Add(hd);
            }

            bindingSource.DataSource = danhSachHoaDon;
            bindingSource.ResetBindings(false);
        }
        public void setupDataGridView(DataGridView dataGridView)
        {
            lbSoLuong.Text = danhSachHoaDon.Count.ToString();
            dataGridView.ReadOnly = true;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.ScrollBars = ScrollBars.Vertical;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.Columns.Clear();
            dataGridView.DataSource = bindingSource;

            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridView.ColumnHeadersHeight = 40;

            dataGridView.Columns["MaHoaDon"].HeaderText = "Mã Hóa Đơn";
            dataGridView.Columns["MaHoaDon"].Width = 50;

            dataGridView.Columns["NgayNhap"].HeaderText = "Ngày Nhập";
            dataGridView.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView.Columns["NgayNhap"].Width = 100;

            dataGridView.Columns["MaNhaCungCap"].HeaderText = "Mã Nha Cung Cấp";
            dataGridView.Columns["MaNhaCungCap"].Width = 50;

            dataGridView.Columns["TenNhaCungCap"].HeaderText = "Tên Nhà Cung Cấp";
            dataGridView.Columns["TenNhaCungCap"].Width = 130;

            dataGridView.Columns["SDT"].HeaderText = "Số Điện Thoại";
            dataGridView.Columns["SDT"].Width = 100;

            dataGridView.Columns["TongTien"].HeaderText = "Tổng Tiền";
            dataGridView.Columns["TongTien"].Width = 100;
            dataGridView.Columns["TongTien"].DefaultCellStyle.Format = "N0";

            dataGridView.Columns.Add(setUpButtonColumn("Xoa", "Xóa"));
            dataGridView.Columns["Xoa"].Width = 60;

            dataGridView.CellClick += DataGridView_CellClick;
        }


        // function chuc nang---------------------------------------------------------------------------------------------
        private void Loc(string loaiLoc)
        {
            List<HoaDon> danhSachLoc;

            switch (loaiLoc)
            {
                case "Gần đây nhất":
                    danhSachLoc = danhSachHoaDon;
                    break;
                case "Trong ngày":
                    danhSachLoc = danhSachHoaDon
                        .Where(nl => DateTime.TryParse(nl.NgayNhap, out DateTime ngayNhap) && ngayNhap.Date == DateTime.Now.Date)
                        .ToList();
                    break;

                case "Trong tuần":
                    DateTime startOfWeek = DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek);
                    DateTime endOfWeek = startOfWeek.AddDays(7);
                    danhSachLoc = danhSachHoaDon
                        .Where(nl => DateTime.TryParse(nl.NgayNhap, out DateTime ngayNhap) && ngayNhap >= startOfWeek && ngayNhap < endOfWeek)
                        .ToList();
                    break;

                case "Trong tháng":
                    DateTime startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    DateTime endOfMonth = startOfMonth.AddMonths(1);
                    danhSachLoc = danhSachHoaDon
                        .Where(nl => DateTime.TryParse(nl.NgayNhap, out DateTime ngayNhap) && ngayNhap >= startOfMonth && ngayNhap < endOfMonth)
                        .ToList();
                    break;

                case "Tổng tiền":
                    danhSachLoc = danhSachHoaDon
                        .OrderByDescending(hd => decimal.TryParse(hd.TongTien, out decimal tongTien) ? tongTien : 0)
                        .ToList();
                    break;

                default:
                    danhSachLoc = danhSachHoaDon;
                    break;
            }

            bindingSource.DataSource = danhSachLoc;
            lbSoLuong.Text = danhSachLoc?.Count.ToString() ?? "0"; 
            bindingSource.ResetBindings(false);
        }
        private void tbTimKiem_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem(tbTimKiem.Text.ToLower());
        }
        private void tbTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == (char)Keys.Enter)
            {
                e.Handled = true;
                TimKiem(tbTimKiem.Text.ToLower());
            }
        }


        private void TimKiem(string searchTerm)
        {

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                bindingSource.DataSource = danhSachHoaDon;
            }
            else
            {
                var filteredList = danhSachHoaDon.Where(nl =>
                    nl.MaHoaDon.ToLower().Contains(searchTerm) ||
                    nl.MaNhaCungCap.ToLower().Contains(searchTerm) ||
                    (DateTime.TryParse(nl.NgayNhap, out DateTime ngayLay) && ngayLay.ToString("yyyy-MM-dd").Contains(searchTerm)) ||
                    nl.TenNhaCungCap.ToLower().Contains(searchTerm) ||
                    nl.TongTien.Contains(searchTerm) ||
                    nl.SDT.Contains(searchTerm)
                ).ToList();

                bindingSource.DataSource = filteredList;
            }

            bindingSource.ResetBindings(false);
        }


        private void XoaLichSu(int ID)
        {
            string query1 = $"DELETE FROM ChiTietHDNhap WHERE MaHoaDon = '{ID}';";
            string query2 = $"DELETE FROM HoaDonNhap WHERE MaHoaDon = '{ID}';";
            dtBase.ChangeData(query1);
            dtBase.ChangeData(query2);
        }
        private void DataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string MaHoaDon = ((HoaDon)bindingSource[e.RowIndex]).MaHoaDon;

                if (dataHoaDonNhap.Columns[e.ColumnIndex].Name == "Xoa")
                {
                    var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa trường này không?", "Xác nhận xóa", MessageBoxButtons.YesNo);
                    if (confirmResult == DialogResult.Yes)
                    {
                        HoaDon hd = danhSachHoaDon.FirstOrDefault(nl => nl.MaHoaDon == MaHoaDon);
                        if (hd != null)
                        {
                            danhSachHoaDon.Remove(hd);
                            XoaLichSu(int.Parse(MaHoaDon));
                            bindingSource.ResetBindings(false);
                            bindingSource.DataSource = danhSachHoaDon;
                        }
                        lbSoLuong.Text = danhSachHoaDon.Count.ToString();
                    }
                }

            }
        }


        private void cbLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            Loc(cbLoc.SelectedItem.ToString());
        }

       

        private void dataLichSu_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                MessageBox.Show("chi tiet nhap hang");
        }

        private void btnThemHang_Click(object sender, EventArgs e)
        {
           
            Form_HoaDon form_HoaDon = new Form_HoaDon(maNv,tenNv);
            form_HoaDon.ShowDialog();
        }

        private void dataHoaDonNhap_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string MaHoaDon = ((HoaDon)bindingSource[e.RowIndex]).MaHoaDon;
                ChiTietHoaDonNhap chiTietHoaDonNhap = new ChiTietHoaDonNhap(MaHoaDon, panel, maNv,tenNv);
                chiTietHoaDonNhap.Dock = DockStyle.Fill;
                panel.Controls.Clear();
                panel.Controls.Add(chiTietHoaDonNhap);

            }
            


        }
    }
}
