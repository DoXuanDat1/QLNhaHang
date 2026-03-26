using QLNhaHang.QuanLyKho;
using QLNhaHang.QuanLyKho.Model;
using Guna.UI2.WinForms;
using QLNhaHang.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLNhaHang.QuanLyKho
{
    public partial class HoaDonNhap : UserControl
    {
        Classes.Database dtBase = new Classes.Database();
        private BindingSource bindingSource = new BindingSource();
        List<ChiTietHangNhap> danhSachHangNhap = new List<ChiTietHangNhap>();
        Guna2Panel mainPanel;

        public HoaDonNhap(Guna2Panel panel)
        {
            InitializeComponent();
            this.mainPanel = panel;
        }

        private async void QLXuatKho_UI_Load(object sender, EventArgs e)
        {
            setupComboBox();
            cbTenNL.SelectedIndexChanged += cbTenNL_SelectedIndexChanged;
            setUpDataGridView(dataHoaDon);

            // Setup DataGridView columns

        }

        private void setupComboBox()
        {
            string query1 = "SELECT TenNL, MaNguyenLieu, DonViTinh,HanSuDung FROM NguyenLieu";
            string query2 = "SELECT TenNhaCungCap, MaNhaCungCap FROM NhaCungCap";
            DataTable dt1 = dtBase.ReadData(query1);
            DataTable dt2 = dtBase.ReadData(query2);

            cbTenNL.DataSource = dt1;
            cbTenNL.DisplayMember = "TenNL";
            cbTenNL.ValueMember = "MaNguyenLieu";
            cbTenNL.SelectedIndex = -1;

            cbNCC.DataSource = dt2;
            cbNCC.DisplayMember = "TenNhaCungCap";
            cbNCC.ValueMember = "MaNhaCungCap";
            cbNCC.SelectedIndex = -1;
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
        public void setUpDataGridView(DataGridView dataGridView)
        {
            // Khởi tạo lại cột để đảm bảo không có cột tự động sinh ra
            dataGridView.Columns.Clear();

            dataGridView.ReadOnly = false;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.ScrollBars = ScrollBars.Vertical;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.AutoGenerateColumns = false;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridView.ColumnHeadersHeight = 40;

            // Thêm cột vào DataGridView
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaNL",
                HeaderText = "Mã Nguyên Liệu",
                DataPropertyName = "MaNL",
                Width = 60
            });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenNL",
                HeaderText = "Tên Nguyên Liệu",
                DataPropertyName = "TenNL",
                Width = 150
            });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoLuong",
                HeaderText = "Số Lượng",
                DataPropertyName = "SoLuong",
                Width = 60
            });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DonGiaNhap",
                HeaderText = "Đơn Giá Nhập",
                DataPropertyName = "DonGiaNhap",
                Width = 100
            });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DonViTinh",
                HeaderText = "Đơn Vị Tính",
                DataPropertyName = "DonViTinh",
                Width = 60
            });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HanSuDung",
                HeaderText = "Hạn Sử Dụng",
                DataPropertyName = "HanSuDung",
                DefaultCellStyle = { Format = "dd/MM/yyyy" },
                Width = 120
            });

            // Thêm cột "Xóa" cho phép xóa hàng
            dataGridView.Columns.Add(setUpButtonColumn("Xoa", "Xóa"));
            dataGridView.Columns["Xoa"].Width = 60;

            // Bắt đầu binding dữ liệu từ danhSachHangNhap
            bindingSource.DataSource = danhSachHangNhap;
            dataGridView.DataSource = bindingSource;
        }
        private void cbTenNL_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTenNL.SelectedItem != null)
            {
                // Lấy dữ liệu đã chọn từ combobox
                var selectedRow = ((DataRowView)cbTenNL.SelectedItem).Row;

                string maNguyenLieu = selectedRow["MaNguyenLieu"].ToString();
                string tenNguyenLieu = selectedRow["TenNL"].ToString();
                string donViTinh = selectedRow["DonViTinh"].ToString();
                string hanSuDung = selectedRow["HanSuDung"].ToString();

                // Kiểm tra xem nguyên liệu đã có trong danh sách chưa
                var existingItem = danhSachHangNhap.Find(x => x.MaNL == maNguyenLieu);

                if (existingItem != null)
                {
                    var result = MessageBox.Show("Nguyên liệu này đã có trong bảng. Bạn có muốn cập nhật không?", "Cập Nhật", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {

                        existingItem.TenNL = tenNguyenLieu;
                        existingItem.MaNL = maNguyenLieu;
                        existingItem.DonViTinh = donViTinh;
                        existingItem.HanSuDung = hanSuDung;
                        existingItem.SoLuong = "Vui lòng nhập";
                        existingItem.DonGiaNhap = "Vui lòng nhập"; // Set default value
                                                                   // Set default value

                        // Refresh lại DataGridView
                        bindingSource.ResetBindings(false);
                    }
                    else
                    {
                        // Nếu nguyên liệu chưa có, thêm vào danh sách
                        var chiTietHangNhap = new ChiTietHangNhap()
                        {
                            MaNL = maNguyenLieu,
                            TenNL = tenNguyenLieu,
                            DonViTinh = donViTinh,
                            HanSuDung = hanSuDung,
                            SoLuong = "Vui lòng nhập", // Mặc định là 0
                            DonGiaNhap = "Vui lòng nhập", // Mặc định là 0
                        };

                        // Thêm nguyên liệu mới vào danh sách
                        danhSachHangNhap.Add(chiTietHangNhap);

                        // Refresh lại DataGridView
                        bindingSource.ResetBindings(false);
                    }
                }
            }


        }
    }
}
