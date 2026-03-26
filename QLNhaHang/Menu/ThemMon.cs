using DocumentFormat.OpenXml.Drawing.Charts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QLNhaHang.Menu
{
    public partial class ThemMon : Form
    {
        Classes.Database dtbase = new Classes.Database();
        string imageName = "";
        string maDanhMuc;
        string loaiMon;
        Dictionary<string, string> danhMucDict = new Dictionary<string, string>(); 
        public event EventHandler MonAdded,MonDeleted;
        private bool isEditing = false;

        public ThemMon(string tieuDe)
        {
            InitializeComponent();
            cbbLoaiMon.SelectedIndexChanged += cbbLoaiMon_SelectedIndexChanged;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void ThemMon_Load(object sender, EventArgs e)
        {
            LoadDanhMuc();
            this.KeyPreview = true; 
            this.KeyDown += ThemMon_KeyDown;

        }
        private void LoadDanhMuc()
        {
            cbbLoaiMon.Items.Clear();
            danhMucDict.Clear();

            System.Data.DataTable danhMuc = dtbase.ReadData("SELECT MaDanhMuc, TenDanhMuc FROM DanhMuc");
            if (danhMuc.Rows.Count > 0)
            {
                foreach (DataRow dataRow in danhMuc.Rows)
                {
                    string maDanhMuc = dataRow["MaDanhMuc"].ToString();
                    string tenDanhMuc = dataRow["TenDanhMuc"].ToString();
                    danhMucDict[tenDanhMuc] = maDanhMuc;
                    cbbLoaiMon.Items.Add(tenDanhMuc);
                }
            }
            cbbLoaiMon.SelectedItem = null; // Reset chọn mục
        }

        private void btnAnh_Click(object sender, EventArgs e)
        {
            string[] file;
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Bitmap Images|*.bmp|JPEG Images|*.jpg|All Files|*.*";
            openFile.FilterIndex = 2;
            openFile.InitialDirectory = Application.StartupPath + "\\ImageMenu";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                ptbAnh.Image = Image.FromFile(openFile.FileName);
                file = openFile.FileName.Split('\\');
                imageName = Path.GetFileName(openFile.FileName);

            }
        }

        private void cbbLoaiMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbLoaiMon.SelectedItem != null)
            {
                string selectedItem = cbbLoaiMon.SelectedItem.ToString().Trim();

                if (selectedItem == "Thêm Khác")
                {
                    txtLoaiMon.Clear();
                    txtLoaiMon.Enabled = true; 
                }
                else
                {
                    txtLoaiMon.Text = selectedItem;
                    txtLoaiMon.Enabled = isEditing;
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            lbTieuDe.Text = "Sửa Tên Danh Mục";
            cbbLoaiMon.Enabled = true;
            txtLoaiMon.Enabled  = true;
            txtTenMon.Enabled = false;
            txtDonGia.Enabled = false;
            btnXoa.Enabled = true;

            // Đặt chế độ sửa
            isEditing = true;

            ptbAnh.ImageLocation = null;
            txtDonGia.Text = "";
            txtTenMon.Text = "";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            decimal donGia = 0;

            if (!isEditing)
            {
                if (string.IsNullOrWhiteSpace(txtTenMon.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên món ăn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenMon.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDonGia.Text) || !decimal.TryParse(txtDonGia.Text, out donGia))
                {
                    MessageBox.Show("Vui lòng nhập đúng đơn giá.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDonGia.Focus();
                    return;
                }
            }

            // Xử lý phần lưu danh mục và món ăn tương tự như trước đây
            if (cbbLoaiMon.SelectedItem.ToString().Trim() == "Thêm Khác")
            {
                loaiMon = txtLoaiMon.Text;
                if (string.IsNullOrWhiteSpace(loaiMon))
                {
                    MessageBox.Show("Vui lòng nhập loại món mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtLoaiMon.Focus();
                    return;
                }

                string insertDanhMucQuery = $"INSERT INTO DanhMuc (TenDanhMuc) VALUES (N'{loaiMon}')";
                try
                {
                    dtbase.ChangeData(insertDanhMucQuery);
                    LoadDanhMuc();
                    System.Data.DataTable dt = dtbase.ReadData($"SELECT MaDanhMuc FROM DanhMuc WHERE TenDanhMuc = N'{loaiMon}'");
                    if (dt.Rows.Count > 0)
                    {
                        maDanhMuc = dt.Rows[0]["MaDanhMuc"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy mã danh mục vừa thêm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thêm loại món mới: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                loaiMon = cbbLoaiMon.SelectedItem.ToString();
                maDanhMuc = danhMucDict[loaiMon];
            }

            if (!isEditing)
            {
                string tenMon = txtTenMon.Text;
                string query = $"INSERT INTO MonAn (MaDanhMuc, TenMonAn, GiaTien, Anh) VALUES ('{maDanhMuc}', N'{tenMon}', {donGia}, '{imageName}')";
                try
                {
                    dtbase.ChangeData(query);
                    loadData();
                    MessageBox.Show("Món ăn đã được lưu thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MonAdded?.Invoke(this, EventArgs.Empty);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                string updateQuery = $"UPDATE DanhMuc SET TenDanhMuc = N'{txtLoaiMon.Text}' WHERE MaDanhMuc = {maDanhMuc}";
                try
                {
                    dtbase.ChangeData(updateQuery);
                    LoadDanhMuc();
                    MessageBox.Show("Danh mục đã được cập nhật thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MonAdded?.Invoke(this, EventArgs.Empty);
                    isEditing = false;  // Reset chế độ sửa sau khi lưu
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            lbTieuDe.Text = "Thêm Món Ăn";
            btnXoa.Enabled = false;
            txtTenMon.Enabled = true;
            txtDonGia.Enabled = true;
            isEditing = false;
            loadData();
        }

        private void loadData()
        {
            ptbAnh.ImageLocation = null;
            txtDonGia.Text = "";
            txtLoaiMon.Text = "";
            txtTenMon.Text = "";
            cbbLoaiMon.SelectedItem = null;
        }
        private void txtDonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void ThemMon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLuu_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (cbbLoaiMon.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string loaiMon = cbbLoaiMon.SelectedItem.ToString();

            // Kiểm tra nếu danh mục hợp lệ và có trong dict
            if (danhMucDict.ContainsKey(loaiMon))
            {
                string maDanhMuc = danhMucDict[loaiMon];

                // Lấy danh sách mã món ăn trong danh mục
                string queryGetMaMon = $"SELECT MaMonAn FROM MonAn WHERE MaDanhMuc = {maDanhMuc}";
                System.Data.DataTable dtMaMon = dtbase.ReadData(queryGetMaMon);

                if (dtMaMon.Rows.Count > 0)
                {
                    // Tạo danh sách mã món ăn để so sánh
                    string maMonAnList = string.Join(",", dtMaMon.AsEnumerable().Select(row => row["MaMonAn"].ToString()));

                    // Kiểm tra xem mã món ăn trong danh mục có tồn tại trong ChiTietHoaDon
                    string checkQuery = $@"
         SELECT COUNT(*) AS Count 
         FROM ChiTietHoaDon 
         WHERE MaMonAn IN ({maMonAnList})";

                    System.Data.DataTable result1 = dtbase.ReadData(checkQuery);

                    // Kiểm tra giá trị COUNT từ DataTable
                    int count = 0;
                    if (result1.Rows.Count > 0)
                    {
                        count = Convert.ToInt32(result1.Rows[0]["Count"]);
                    }

                    if (count > 0)
                    {
                        MessageBox.Show("Không thể xóa danh mục vì có món ăn thuộc danh mục này đã tồn tại trong chi tiết hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Kiểm tra xem có món ăn nào thuộc danh mục này trong bảng MonAn
                System.Data.DataTable dtMonAn = dtbase.ReadData($"SELECT * FROM MonAn WHERE MaDanhMuc = {maDanhMuc}");
                if (dtMonAn.Rows.Count > 0)
                {
                    var result = MessageBox.Show("Danh mục này có món ăn. Bạn có muốn xóa tất cả món ăn thuộc danh mục này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        string deleteMonAnQuery = $"DELETE FROM MonAn WHERE MaDanhMuc = {maDanhMuc}";
                        try
                        {
                            dtbase.ChangeData(deleteMonAnQuery);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi xóa món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Danh mục không được xóa vì vẫn còn món ăn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                // Xóa danh mục
                string deleteDanhMucQuery = $"DELETE FROM DanhMuc WHERE MaDanhMuc = {maDanhMuc}";

                try
                {
                    dtbase.ChangeData(deleteDanhMucQuery);
                    MessageBox.Show("Danh mục đã được xóa thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MonDeleted?.Invoke(this, EventArgs.Empty);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Danh mục không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
