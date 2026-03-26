using QLNhaHang.QuanLyKho.FormThongTinVaNhapLieu;
using QLNhaHang.QuanLyKho.Model;
using QLNhaHang.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLNhaHang.QuanLyKho
{
    public partial class QLNguyenLieu_UI : UserControl
    {

        public int maNV;
        public string TenNV;
        private bool isDeleting = false;
        Classes.Database dtBase = new Classes.Database();
        private List<NguyenLieu> danhSachNguyenLieu;
        private BindingSource bindingSource = new BindingSource();

        public QLNguyenLieu_UI(int maNv,string tenNv)
        {
            InitializeComponent();
            this.maNV = maNv;
            this.TenNV = tenNv;
            cbLoc.SelectedIndexChanged += cbLoc_SelectedIndexChanged;
        }
//load form
        private async void QLNguyenLieu_UI_Load(object sender, EventArgs e)
        {
            setUpCbLoc();
            await LayDuLieuNguyenLieuAsync();
            setUpDataGridView(dataNguyenLieu);
            setUpCbMaNL();
        }
//setup combobox ma nguyen lieu
        private void setUpCbMaNL()
        {
            if (danhSachNguyenLieu != null && danhSachNguyenLieu.Count > 0)
            {
                cbMaNL.DataSource = danhSachNguyenLieu;
                cbMaNL.DisplayMember = "TenNguyenLieu";
                cbMaNL.ValueMember = "MaNguyenLieu";
            }
            else
            {

                cbMaNL.DataSource = null;
            }
        }
//setup combobox loc
        private void setUpCbLoc()
        {
            cbLoc.DataSource = new List<string> { "Tất cả", "Quá hạn", "Số lượng tồn kho", "Sắp hết hạn", "Hết hàng" };
        }
//tra ve button de them vao datagridview
        DataGridViewButtonColumn setUpButtonColumn(string name, string textShow)
        {
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
            btn.Name = name;
            btn.HeaderText = textShow;
            btn.Text = textShow;
            btn.UseColumnTextForButtonValue = true;
            return btn;
        }
        //lay nguyen lieu
        public async Task LayDuLieuNguyenLieuAsync()
        {
            lbWait.Visible = true;
            lbWait.Text = "Đang lấy dữ liệu";
            DataTable dtChiTietHDB = null;

            try
            {
                dtChiTietHDB = dtBase.ReadData("SELECT MaNguyenLieu, TenNL, SoLuongTonKho, DonViTinh, DATEADD(DAY, HanSuDung, NgayNhap) AS HanSuDung FROM NguyenLieu;");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi kết nối vui lòng kết nối lại.", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            await Task.Delay(1000); 

            lbWait.Text = "";
            lbWait.Visible = false;

            danhSachNguyenLieu = new List<NguyenLieu>();

            if (dtChiTietHDB != null)
            {
                foreach (DataRow row in dtChiTietHDB.Rows)
                {
                    NguyenLieu nguyenLieu = new NguyenLieu
                    {
                        MaNguyenLieu = row["MaNguyenLieu"].ToString(),
                        TenNguyenLieu = row["TenNL"].ToString(),
                        SoLuongConLai = row["SoLuongTonKho"].ToString(),
                        DonViTinh = row["DonViTinh"].ToString(),
                        HanSuDung = DateTime.TryParse(row["HanSuDung"].ToString(), out DateTime hanSuDungDate)
                                    ? hanSuDungDate.ToString("dd/MM/yyyy")
                                    : string.Empty
                    };
                    danhSachNguyenLieu.Add(nguyenLieu);
                }
            }
            else
            {
                danhSachNguyenLieu.Add(new NguyenLieu
                {
                    MaNguyenLieu = "N/A",
                    TenNguyenLieu = "Không có dữ liệu",
                    SoLuongConLai = "N/A",
                    DonViTinh = "N/A",
                    HanSuDung = "N/A"
                });
            }

            bindingSource.DataSource = danhSachNguyenLieu;
            bindingSource.ResetBindings(false);
        }

        //setup datagridview
        public void setUpDataGridView(DataGridView dataGridView)
        {
            lbSoLuong.Text = danhSachNguyenLieu.Count.ToString();
            dataGridView.ReadOnly = true;
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.ScrollBars = ScrollBars.Vertical;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.Columns.Clear();
            

            dataGridView.DataSource = bindingSource;

            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridView.ColumnHeadersHeight = 40;

            dataGridView.Columns["MaNguyenLieu"].HeaderText = "Mã";
            dataGridView.Columns["MaNguyenLieu"].Width = 80;
            dataGridView.Columns["TenNguyenLieu"].HeaderText = "Tên Nguyên Liệu";
            dataGridView.Columns["SoLuongConLai"].HeaderText = "Số Lượng Còn Lại";
            dataGridView.Columns["DonViTinh"].HeaderText = "Đơn vị tính";
            dataGridView.Columns["DonViTinh"].Width = 120;
           
            dataGridView.Columns["HanSuDung"].HeaderText = "Hạn Sử Dụng";
            dataGridView.Columns["HanSuDung"].DefaultCellStyle.Format = "dd/MM/yyyy";

            dataGridView.Columns.Add(setUpButtonColumn("Lay", "Lấy"));
            dataGridView.Columns.Add(setUpButtonColumn("Xoa", "Xóa"));
            dataGridView.Columns["Lay"].Width = 60;
            dataGridView.Columns["Xoa"].Width = 60;

            dataGridView.CellClick += DataGridView_CellClick;
        }



//function chuc nang---------------------------------------------------------------------------------------------
//loc nguyen lieu
        private void LocNguyenLieu(string loaiLoc)
        {
            List<NguyenLieu> danhSachLoc;

            switch (loaiLoc)
            {
                case "Quá hạn":
                    danhSachLoc = danhSachNguyenLieu.FindAll(nl => DateTime.TryParse(nl.HanSuDung, out DateTime hanSuDung) && hanSuDung < DateTime.Now);
                    break;

                case "Số lượng tồn kho":
                    danhSachLoc = danhSachNguyenLieu.OrderByDescending(nl => int.TryParse(nl.SoLuongConLai, out int soLuong) ? soLuong : 0).ToList();
                    break;

                case "Sắp hết hạn":
                    danhSachLoc = danhSachNguyenLieu.FindAll(nl => DateTime.TryParse(nl.HanSuDung, out DateTime hanSuDung) && hanSuDung >= DateTime.Now && hanSuDung <= DateTime.Now.AddDays(4));
                    break;

                case "Hết hàng":
                    danhSachLoc = danhSachNguyenLieu.FindAll(nl => int.TryParse(nl.SoLuongConLai, out int soLuong) && soLuong == 0);
                    break;

                default:
                    danhSachLoc = danhSachNguyenLieu;
                    break;
            }
            bindingSource.DataSource = danhSachLoc;
            if (danhSachLoc != null) lbSoLuong.Text = danhSachLoc.Count.ToString();
            bindingSource.ResetBindings(false);
            
        }

//tim kiem nguyen lieu      
        private void TimKiem(string searchTerm)
        {
            
            if (string.IsNullOrWhiteSpace(searchTerm)) bindingSource.DataSource = danhSachNguyenLieu;
            else{
                var filteredList = danhSachNguyenLieu.Where(nl =>
                    nl.MaNguyenLieu.ToLower().Contains(searchTerm) ||
                    nl.TenNguyenLieu.ToLower().Contains(searchTerm)).ToList();

                bindingSource.DataSource = filteredList;
            }
            bindingSource.ResetBindings(false);
        }
 //xoa nguyen lieu
        private void XoaNguyenLieu(int maNguyenLieu)
        {
            try
            {
                dtBase.ChangeData($"DELETE FROM ChiTietMonAn WHERE MaNguyenLieu = '{maNguyenLieu}'");
                dtBase.ChangeData($"DELETE FROM ChiTietHDNhap WHERE MaNguyenLieu = '{maNguyenLieu}'");
                dtBase.ChangeData($"DELETE FROM NguyenLieu WHERE MaNguyenLieu = '{maNguyenLieu}'");
            }
            catch (SqlException ex) {
                MessageBox.Show("Có lỗi khi xóa dữ liệu vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }


        }
        //Lay hang
        private async Task LayHangAsync(string maNguyenLieu, int soLuong)
        {
            try
            {
                string query = $"SELECT SoLuongTonKho, TenNL, DonViTinh FROM NguyenLieu WHERE MaNguyenLieu = '{maNguyenLieu}';";
                DataTable data = dtBase.ReadData(query);

                if (data.Rows.Count > 0 && int.TryParse(data.Rows[0]["SoLuongTonKho"].ToString(), out int currentStock))
                {
                    string tenNguyenLieu = data.Rows[0]["TenNL"].ToString();
                    string donViTinh = data.Rows[0]["DonViTinh"].ToString();

                    if (currentStock >= soLuong)
                    {
                        string updateQuery = $"UPDATE NguyenLieu SET SoLuongTonKho = SoLuongTonKho - {soLuong} WHERE MaNguyenLieu = '{maNguyenLieu}';";
                        await Task.Run(() => dtBase.ChangeData(updateQuery));
                        dataNguyenLieu.DataSource = null;
                        await LayDuLieuNguyenLieuAsync();
                        setUpDataGridView(dataNguyenLieu);

                        MessageBox.Show("Đã lấy thành công mặt hàng từ kho");

                        tbSoLuong.Text = "";
                        await CapNhatLichSuLayAsync(int.Parse(maNguyenLieu), tenNguyenLieu, soLuong, donViTinh, maNV, TenNV);
                    }
                    else
                    {
                        MessageBox.Show("Không đủ số lượng trong kho để thực hiện lấy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Lỗi khi lấy thông tin số lượng tồn kho.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //cap nhat lich su lay 

        private async Task CapNhatLichSuLayAsync(int maNguyenLieu, string tenNguyenLieu, int soLuongTru, string donViTinh, int maNhanVien, string tenNhanVien)
        {
            string query = $"INSERT INTO NguyenLieuLichSu (MaNguyenLieu, TenNL, SoLuongTru, NgayLay, DonViTinh, MaNV, TenNhanVien) VALUES ('{maNguyenLieu}', N'{tenNguyenLieu}', '{soLuongTru}', GETDATE(), '{donViTinh}', '{maNhanVien}', N'{tenNhanVien}');";
            try
            {
                await Task.Run(() => dtBase.ChangeData(query));
            }
            catch (SqlException ex) {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }


        //kiem tra so luong lay
        private bool validateSoLuong()
        {
            bool isValid = false;
            if (int.TryParse(tbSoLuong.Text.Trim(), out int soLuong) && soLuong > 0) isValid = true;
            else isValid = false;
            return isValid;
        }
 //add event --------------------------------------------------------------------------------------------------
        private void tbSoLuong_Click(object sender, EventArgs e)
        {
            tbSoLuong.Text = "";
        }

        private async void tbSoLuong_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == (char)Keys.Enter)
            {
                e.Handled = false;
                if (validateSoLuong())
                {
                    string maNguyenLieu = cbMaNL.SelectedValue.ToString();
                    var nguyenLieuSelected = danhSachNguyenLieu.FirstOrDefault(nl => nl.MaNguyenLieu == maNguyenLieu);

                    if (nguyenLieuSelected != null)
                    {
                        string donViTinh = nguyenLieuSelected.DonViTinh.Trim();
                        string tenNguyenLieu = nguyenLieuSelected.TenNguyenLieu.Trim();

                        var confirmResult = MessageBox.Show(
                            "Bạn có chắc chắn muốn lấy " + tbSoLuong.Text.Trim() + " " + donViTinh + " " + tenNguyenLieu + " từ kho không?",
                            "Xác nhận lấy",
                            MessageBoxButtons.YesNo
                        );

                        if (confirmResult == DialogResult.Yes)
                        {
                            int soLuong = int.Parse(tbSoLuong.Text.Trim());
                            await LayHangAsync(maNguyenLieu, soLuong);

                        }
                    }
                }
                else
                {
                    tbSoLuong.Text = "";
                    tbSoLuong.Focus();
                    MessageBox.Show("Vui lòng nhập số lượng hợp lệ (phải là số nguyên lớn hơn 0, không chứa kí tự chữ).");
                }
            }

        }
        private void cbLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocNguyenLieu(cbLoc.SelectedItem.ToString());
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string searchTerm =   tbTimKiem.Text.ToLower();
            TimKiem(searchTerm);
        }

        private void tbTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == (char)Keys.Enter)
            {
                string searchTerm = tbTimKiem.Text.ToLower();
                TimKiem(searchTerm);
            }
        }


        private void DataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < bindingSource.Count && e.ColumnIndex >= 0)
            {
                // Kiểm tra xem phần tử có tồn tại và đúng kiểu dữ liệu hay không
                if (bindingSource[e.RowIndex] is NguyenLieu nguyenLieu)
                {
                    string maNguyenLieu = nguyenLieu.MaNguyenLieu;

                    if (dataNguyenLieu.Columns[e.ColumnIndex].Name == "Xoa")
                    {
                        // Tạm thời vô hiệu hóa sự kiện CellClick
                        dataNguyenLieu.CellClick -= DataGridView_CellClick;

                        try
                        {
                            var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa nguyên liệu này không?", "Xác nhận xóa", MessageBoxButtons.YesNo);
                            if (confirmResult == DialogResult.Yes)
                            {
                                NguyenLieu nguyenLieuXoa = danhSachNguyenLieu.FirstOrDefault(nl => nl.MaNguyenLieu == maNguyenLieu);
                                if (nguyenLieuXoa != null)
                                {
                                    danhSachNguyenLieu.Remove(nguyenLieuXoa);
                                    XoaNguyenLieu(int.Parse(maNguyenLieu));
                                    bindingSource.ResetBindings(false);
                                    bindingSource.DataSource = danhSachNguyenLieu;
                                    cbMaNL.DataSource = null;
                                    setUpCbMaNL();
                                }
                                LocNguyenLieu(cbLoc.SelectedItem?.ToString() ?? "");
                                lbSoLuong.Text = danhSachNguyenLieu.Count.ToString();
                            }
                        }
                        finally
                        {
                            // Kích hoạt lại sự kiện CellClick sau khi hoàn tất
                            dataNguyenLieu.CellClick += DataGridView_CellClick;
                        }

                        return;
                    }
                    else if (dataNguyenLieu.Columns[e.ColumnIndex].Name == "Lay")
                    {
                        var nguyenLieuSelected = danhSachNguyenLieu.FirstOrDefault(nl => nl.MaNguyenLieu == maNguyenLieu);
                        if (nguyenLieuSelected != null)
                        {
                            cbMaNL.SelectedValue = nguyenLieuSelected.MaNguyenLieu;
                            tbSoLuong.Text = "";
                            tbSoLuong.Focus();
                        }
                        return;
                    }
                }
            }
        }



        private async void btnLayHang_Click(object sender, EventArgs e)
        {
            if (validateSoLuong())
            {
                string maNguyenLieu = cbMaNL.SelectedValue.ToString();
                var nguyenLieuSelected = danhSachNguyenLieu.FirstOrDefault(nl => nl.MaNguyenLieu == maNguyenLieu);

                if (nguyenLieuSelected != null)
                {
                    string donViTinh = nguyenLieuSelected.DonViTinh.Trim();
                    string tenNguyenLieu = nguyenLieuSelected.TenNguyenLieu.Trim();

                    var confirmResult = MessageBox.Show(
                        "Bạn có chắc chắn muốn lấy " +tbSoLuong.Text.Trim()+" "+ donViTinh + " " + tenNguyenLieu + " từ kho không?",
                        "Xác nhận lấy",
                        MessageBoxButtons.YesNo
                    );

                    if (confirmResult == DialogResult.Yes)
                    {
                        int soLuong = int.Parse(tbSoLuong.Text.Trim());
                        await LayHangAsync(maNguyenLieu, soLuong);
   
                    }
                }
            }
            else
            {
                tbSoLuong.Text = "";
                tbSoLuong.Focus();
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ (phải là số nguyên lớn hơn 0, không chứa kí tự chữ).");
            }
        }
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form_ThemNL formThemNL = new Form_ThemNL();
            formThemNL.ShowDialog();
        }
       
    }
}
