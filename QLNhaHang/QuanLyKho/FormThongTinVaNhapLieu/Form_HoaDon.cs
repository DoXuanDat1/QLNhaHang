using QLNhaHang.QuanLyKho.Model;
using Guna.UI2.WinForms;
using QLNhaHang.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QLNhaHang.QuanLyKho.FormThongTinVaNhapLieu
{
    public partial class Form_HoaDon : Form
    {
        Classes.Database dtBase = new Classes.Database();
        private BindingSource bindingSource = new BindingSource();
        private int MaNv;
        private string TenNv;
        List<ChiTietHangNhap> danhSachHangNhap = new List<ChiTietHangNhap>();


        public Form_HoaDon(int manv, string tennv)
        {
            InitializeComponent();
            this.MaNv = manv;
            this.TenNv = tennv;

            // Gán giá trị vào Text của Label
            lbMaNv.Text = MaNv.ToString();
            lbTenNv.Text = TenNv;

            this.Width = 550;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterParent;
        }
        private async void Form_HoaDon_Load(object sender, EventArgs e)
        {
            setupComboBox();
            cbTenNL.SelectedIndexChanged -= cbTenNL_SelectedIndexChanged;
            setUpDataGridView(dataHoaDon);
            cbTenNL.SelectedIndexChanged += cbTenNL_SelectedIndexChanged;
            
        }

        private void setupComboBox()
        {
          
            string query1 = "SELECT TenNL, MaNguyenLieu, DonViTinh, HanSuDung FROM NguyenLieu";
            string query2 = "SELECT TenNhaCungCap, MaNhaCungCap FROM NhaCungCap";

            DataTable dt1 = dtBase.ReadData(query1);
            DataTable dt2 = dtBase.ReadData(query2);

            BindComboBox(cbTenNL, dt1, "TenNL", "MaNguyenLieu");
            BindComboBox(cbNCC, dt2, "TenNhaCungCap", "MaNhaCungCap");
        }

        private void BindComboBox(ComboBox comboBox, DataTable data, string displayMember, string valueMember)
        {
            
            comboBox.DataSource = data;
            comboBox.DisplayMember = displayMember;
            comboBox.ValueMember = valueMember;
            comboBox.SelectedIndex = -1;
            
        }

        private void setUpDataGridView(DataGridView dataGridView)
        {
            dataGridView.Columns.Clear();
            dataGridView.ReadOnly = false;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.ScrollBars = ScrollBars.Vertical;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.AutoGenerateColumns = false;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridView.ColumnHeadersHeight = 40;

            // Add columns to the DataGridView
            AddColumn(dataGridView, "MaNL", "Mã Nguyên Liệu", 60, true);
            AddColumn(dataGridView, "TenNL", "Tên Nguyên Liệu", 180, true);
            AddColumn(dataGridView, "SoLuong", "Số Lượng", 60);
            AddColumn(dataGridView, "DonGiaNhap", "Đơn Giá Nhập", 100);
            AddColumn(dataGridView, "DonViTinh", "Đơn Vị Tính", 60, true);
            AddColumn(dataGridView, "HanSuDung", "Hạn Sử Dụng", 120, true, "dd/MM/yyyy");

            // Add "Delete" button column
            dataGridView.Columns.Add(CreateButtonColumn("Xoa", "Xóa"));
            dataGridView.Columns["Xoa"].Width = 60;

            bindingSource.DataSource = danhSachHangNhap;
            dataGridView.DataSource = bindingSource;
        }

        private void AddColumn(DataGridView dataGridView, string name, string headerText, int width, bool readOnly = false, string format = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = headerText,
                DataPropertyName = name,
                Width = width,
                ReadOnly = readOnly
            };

            if (!string.IsNullOrEmpty(format))
            {
                column.DefaultCellStyle = new DataGridViewCellStyle { Format = format };
            }

            dataGridView.Columns.Add(column);
        }
       

        private DataGridViewButtonColumn CreateButtonColumn(string name, string headerText)
        {
            return new DataGridViewButtonColumn
            {
                Name = name,
                HeaderText = headerText,
                Text = headerText,
                UseColumnTextForButtonValue = true
            };
        }
        private void cbTenNL_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbHd.Text = "Click 3 lần vào đơn giá hoặc số lượng để tùy chỉnh";
            if (cbTenNL.SelectedItem != null)
            {
                var selectedRow = ((DataRowView)cbTenNL.SelectedItem).Row;
                string maNguyenLieu = selectedRow["MaNguyenLieu"].ToString();

                var existingItem = danhSachHangNhap.FirstOrDefault(x => x.MaNL == maNguyenLieu);

                if (existingItem != null)
                {
                    DialogResult result = MessageBox.Show(
                        "Nguyên liệu đã tồn tại. Bạn có muốn cập nhật thông tin không?",
                        "Cập Nhật Nguyên Liệu",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        UpdateItem(existingItem, selectedRow);
                    }
                }
                else
                {
                    AddNewItem(selectedRow);
                }
            }
        }


        private void UpdateItem(ChiTietHangNhap existingItem, DataRow selectedRow)
        {
            existingItem.TenNL = selectedRow["TenNL"].ToString();
            existingItem.DonViTinh = selectedRow["DonViTinh"].ToString();
            existingItem.HanSuDung = selectedRow["HanSuDung"].ToString();
            existingItem.SoLuong = "Vui lòng nhập";
            existingItem.DonGiaNhap = "Vui lòng nhập";
            bindingSource.ResetBindings(false);
        }

        private void AddNewItem(DataRow selectedRow)
        {
            var newItem = new ChiTietHangNhap
            {
                MaNL = selectedRow["MaNguyenLieu"].ToString(),
                TenNL = selectedRow["TenNL"].ToString(),
                DonViTinh = selectedRow["DonViTinh"].ToString(),
                HanSuDung = selectedRow["HanSuDung"].ToString(),
                SoLuong = "Vui lòng nhập",
                DonGiaNhap = "Vui lòng nhập"
            };

            danhSachHangNhap.Add(newItem);
            bindingSource.ResetBindings(false);
        }

        

        private void HandleNewItem(string enteredText)
        {
            DialogResult result = MessageBox.Show(
                "Nguyên liệu không tồn tại. Bạn có muốn thêm nguyên liệu mới không?",
                "Thêm Nguyên Liệu",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                Form_ThemNL formNhapNL = new Form_ThemNL();
                formNhapNL.ShowDialog();
                cbTenNL.SelectedIndexChanged -= cbTenNL_SelectedIndexChanged;
                setupComboBox();
                cbTenNL.SelectedIndexChanged += cbTenNL_SelectedIndexChanged;
                cbTenNL.SelectedItem = cbTenNL.Items[cbTenNL.Items.Count - 1];  
            }
        }
        private string sinkKey(string table, string loaiMa)
        {
            Random rand = new Random();
            string id;
            bool exists;

            do
            {
                id = rand.Next(1, 1000).ToString();
                DataTable dtExists = dtBase.ReadData($"SELECT COUNT(*) FROM {table} WHERE {loaiMa} = {id}");
                exists = dtExists.Rows[0][0].ToString() != "0";
            } while (exists);

            return id;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cbNCC.Text == "")
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp");
                return;
            }

            if (danhSachHangNhap.Count == 0)
            {
                MessageBox.Show("Danh sách hàng nhập trống");
                return;
            }

            foreach (var item in danhSachHangNhap)
            {
                if (item.SoLuong == "Vui lòng nhập" || item.DonGiaNhap == "Vui lòng nhập" || item.DonGiaNhap == null || item.SoLuong == null)
                {
                    int rowIndex = danhSachHangNhap.IndexOf(item);
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin cho tất cả các nguyên liệu", "Cảnh Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dataHoaDon.CurrentCell = dataHoaDon.Rows[rowIndex].Cells["SoLuong"];
                    return;
                }
            }

            string maHoaDon = sinkKey("HoaDonNhap", "MaHoaDon");
            string ngayNhap = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string maNhaCungCap = cbNCC.SelectedValue.ToString();

            string queryHoaDon = $"INSERT INTO HoaDonNhap (MaHoaDon, MaNhaCungCap, NgayNhap,MaNV) VALUES ({maHoaDon}, {maNhaCungCap}, '{ngayNhap}',{MaNv})";
            dtBase.ChangeData(queryHoaDon);
            foreach (var item in danhSachHangNhap)
            {
                string maChiTietHDNhap = sinkKey("ChiTietHDNhap", "MaChiTietHDNhap");
                string maNguyenLieu = item.MaNL;
                string soLuong = item.SoLuong;
                string donGiaNhap = item.DonGiaNhap;

                string queryChiTietHDNhap = $"INSERT INTO ChiTietHDNhap (MaChiTietHDNhap, MaHoaDon, MaNguyenLieu, SoLuong, DonGia) " +
                                            $"VALUES ({maChiTietHDNhap}, {maHoaDon}, {maNguyenLieu}, {soLuong}, {donGiaNhap})";
                dtBase.ChangeData(queryChiTietHDNhap);


                string queryUpdateKho = $"UPDATE NguyenLieu SET SoLuongTonKho = SoLuongTonKho + {soLuong}, NgayNhap = '{ngayNhap}' WHERE MaNguyenLieu = {maNguyenLieu}";

                dtBase.ChangeData(queryUpdateKho);
            }

            MessageBox.Show("Lưu hóa đơn nhập thành công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

          
            danhSachHangNhap.Clear();
            bindingSource.ResetBindings(false);
            cbNCC.SelectedIndex = -1;
            cbTenNL.SelectedIndex = -1;
            this.Close();
        }




        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbTenNL_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string enteredText = cbTenNL.Text.Trim();
                if (cbTenNL.DataSource != null)
                {
                    DataTable data = (DataTable)cbTenNL.DataSource;
                    DataRow[] foundRows = data.Select($"TenNL = '{enteredText}'");

                    if (foundRows.Length > 0)  
                    {
                        
                        DataRow selectedRow = foundRows[0];         
                        string maNguyenLieu = selectedRow["MaNguyenLieu"].ToString();

                        var existingItem = danhSachHangNhap.FirstOrDefault(x => x.MaNL == maNguyenLieu);

                        if (existingItem != null)
                        {
                            DialogResult result = MessageBox.Show(
                                "Nguyên liệu đã tồn tại. Bạn có muốn cập nhật thông tin không?",
                                "Cập Nhật Nguyên Liệu",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question);

                            if (result == DialogResult.Yes)
                            {
                                UpdateItem(existingItem, selectedRow);
                            }
                        }
                        else
                        {
                            AddNewItem(selectedRow);
                        }

                    }
                    else 
                    {
                        HandleNewItem(enteredText);
                    }
                }
            }
        }


        private void dataHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dataHoaDon.Columns["Xoa"].Index)
            {
                var clickedItem = (ChiTietHangNhap)bindingSource[e.RowIndex];
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa nguyên liệu này?",
                    "Xóa Nguyên Liệu",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    danhSachHangNhap.Remove(clickedItem);
                    bindingSource.ResetBindings(false);
                }
            }
        }

    }
}
