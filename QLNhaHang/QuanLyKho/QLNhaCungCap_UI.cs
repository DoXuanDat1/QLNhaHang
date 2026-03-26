using QLNhaHang.QuanLyKho.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLNhaHang.QuanLyKho
{
    public partial class QLNhaCungCap_UI : UserControl
    {
        Classes.Database dtBase = new Classes.Database();
        private List<NhaCungCap> danhSachNhaCungCap;
        private BindingSource bindingSource = new BindingSource();

        public QLNhaCungCap_UI()
        {
            InitializeComponent();
        
        }
        private async void QLNguyenLieu_UI_Load(object sender, EventArgs e)
        {
            await LayDuLieuAsync();
            setupDataGridView(dataNhaCC);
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
            DataTable DanhSachNhaCungCap = dtBase.ReadData("select MaNhaCungCap, TenNhaCungCap, SoDienThoai,DiaChi from NhaCungCap");
            await Task.Delay(1000);
            lbWait.Text = "";
            lbWait.Visible = false;
            danhSachNhaCungCap = new List<NhaCungCap>();
            foreach (DataRow row in DanhSachNhaCungCap.Rows)
            {
                NhaCungCap ncc = new NhaCungCap
                {
                    MaNhaCungCap = row["MaNhaCungCap"].ToString(),
                    TenNhaCungCap = row["TenNhaCungCap"].ToString(),
                    SoDienThoai = row["SoDienThoai"].ToString(),
                    DiaChi = row["DiaChi"].ToString(),
                };
                danhSachNhaCungCap.Add(ncc);
            }
            bindingSource.DataSource = danhSachNhaCungCap;
            bindingSource.ResetBindings(false);
        }
        public void setupDataGridView(DataGridView dataGridView)
        {
            lbSoLuong.Text = danhSachNhaCungCap.Count.ToString();
            dataGridView.ReadOnly = true;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.ScrollBars = ScrollBars.Vertical;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.Columns.Clear();

            dataGridView.DataSource = bindingSource;

            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridView.ColumnHeadersHeight = 40;

            dataGridView.Columns["MaNhaCungCap"].HeaderText = "Mã";
            dataGridView.Columns["MaNhaCungCap"].Width = 50;

            dataGridView.Columns["TenNhaCungCap"].HeaderText = "Tên nhà cung cấp";
            dataGridView.Columns["TenNhaCungCap"].Width = 100;
            dataGridView.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
            dataGridView.Columns["SoDienThoai"].Width =80;
            dataGridView.Columns["DiaChi"].HeaderText = "Địa chỉ";


            dataGridView.Columns.Add(setUpButtonColumn("Xoa", "Xóa"));
            dataGridView.Columns["Xoa"].Width = 60;
        }
        public bool IsPhoneNumberValid(string phoneNumber)
        {
            return Regex.IsMatch(phoneNumber, @"^\d{10}$");
        }
        private void btnThemNCC_Click(object sender, EventArgs e)
        {
            if (tbTenNcc.Text.ToString().Trim() == "" || tbDiaChi.Text.ToString().Trim() == "" || tbSdt.Text.ToString().Trim() == "") MessageBox.Show("Vui lòng nhập đầy đủ các trường");
            else
            {
                if (!IsPhoneNumberValid(tbSdt.Text.ToString().Trim()))
                MessageBox.Show("Số điện thoại phải là số và có đúng 10 chữ số.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else ThemNhaCungCap(tbTenNcc.Text.ToString().Trim(), tbDiaChi.Text.ToString().Trim(), tbSdt.Text.ToString().Trim());
                
            }

            
        }

        private async void ThemNhaCungCap(string ten, string diachi, string sdt)
        {
            
            if (IsPhoneNumberExists(sdt))
            {
                MessageBox.Show("Số điện thoại đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbSdt.Text = "";
                tbSdt.Focus();
                return;
            }
           
            string query = $"INSERT INTO NhaCungCap (TenNhaCungCap, DiaChi, SoDienThoai) VALUES ( N'{ten}', N'{diachi}', '{sdt}')";
            dtBase.ChangeData(query);
            tbSdt.Clear();
            tbDiaChi.Clear();
            tbTenNcc.Clear();
            MessageBox.Show("Thêm nhà cung cấp thành công");
            dataNhaCC.DataSource = null;
            await LayDuLieuAsync();
            setupDataGridView(dataNhaCC);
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
        private bool IsPhoneNumberExists(string sdt)
        {
            DataTable dt = dtBase.ReadData($"SELECT COUNT(*) FROM NhaCungCap WHERE SoDienThoai = '{sdt}'");
            return dt.Rows[0][0].ToString() != "0";
        }

        private void TimKiem()
        {
            string searchTerm = tbTimKiem.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                // If search term is empty, display all records
                bindingSource.DataSource = danhSachNhaCungCap;
            }
            else
            {
                var filteredList = danhSachNhaCungCap.Where(nc =>
                    nc.MaNhaCungCap.ToLower().Contains(searchTerm) ||  
                    nc.TenNhaCungCap.ToLower().Contains(searchTerm) ||  
                    nc.DiaChi.ToLower().Contains(searchTerm) || 
                    nc.SoDienThoai.Contains(searchTerm) 
                ).ToList();  

                bindingSource.DataSource = filteredList;
            }

            bindingSource.ResetBindings(false);
        }


        async private void XoaNhaCungCap(int ID)
        {
            string query1 = $"DELETE FROM ChiTietHDNhap WHERE MaHoaDon IN(   SELECT MaHoaDon FROM HoaDonNhap WHERE MaNhaCungCap = {ID});";
            string query2 = $"DELETE FROM HoaDonNhap WHERE MaNhaCungCap = {ID};";
            string query3 = $" DELETE FROM NhaCungCap WHERE MaNhaCungCap = {ID};";

            await Task.Run(() => dtBase.ChangeData(query1));

            await Task.Run(() => dtBase.ChangeData(query2));

            await Task.Run(() => dtBase.ChangeData(query3));

        }

        private void tbTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiem();
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            TimKiem();
        }
        private void tbTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == (char)Keys.Enter)
            {
                e.Handled = true;
                TimKiem();
            }
        }
        private void DataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string MaNhaCungCap = ((NhaCungCap)bindingSource[e.RowIndex]).MaNhaCungCap;

                if (dataNhaCC.Columns[e.ColumnIndex].Name == "Xoa")
                {
                    var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa trường này không?", "Xác nhận xóa", MessageBoxButtons.YesNo);
                    if (confirmResult == DialogResult.Yes)
                    {
                        NhaCungCap nc = danhSachNhaCungCap.FirstOrDefault(nl => nl.MaNhaCungCap == MaNhaCungCap);
                        if (nc != null)
                        {
                            danhSachNhaCungCap.Remove(nc);
                            XoaNhaCungCap(int.Parse(MaNhaCungCap));
                            bindingSource.ResetBindings(false);
                            bindingSource.DataSource = danhSachNhaCungCap;
                        }
                        lbSoLuong.Text = danhSachNhaCungCap.Count.ToString();
                    }
                }

            }
        }

      
        

        private void dataLichSu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       
    }
}
