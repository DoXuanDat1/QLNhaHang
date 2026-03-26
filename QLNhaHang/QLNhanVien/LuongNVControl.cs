using QLNhaHang.Classes;
using System;
using System.Data;
using System.Windows.Forms;

namespace QLNhaHang.QLNhanVien
{
    public partial class LuongNVControl : UserControl
    {
        Classes.Database db = new Classes.Database();

        public LuongNVControl()
        {
            InitializeComponent();

            // ĐẢM BẢO EVENT LUÔN ĐƯỢC GẮN
            this.Load += LuongNVControl_Load;
            cbbMaNV.SelectedIndexChanged += cbbMaNV_SelectedIndexChanged;
        }

        // ----------------- TÌM KIẾM LƯƠNG THEO THÁNG/NĂM -----------------
        private void btnTImKiemLuongThang_Click(object sender, EventArgs e)
        {
            string dateThangNam = dateThangluongSearch.Text; // VD: "11/2024"
            DateTime date;

            if (DateTime.TryParseExact(
                    dateThangNam,
                    "MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out date))
            {
                int thang = date.Month;
                int nam = date.Year;

                string query =
                    "SELECT MaLuong, NhanVien.MaNV, HoVaTen, Thang, Nam, LuongThang " +
                    "FROM NhanVien " +
                    "JOIN BangLuong ON BangLuong.MaNV = NhanVien.MaNV " +
                    $"WHERE Thang = {thang} AND Nam = {nam}";

                DataTable dt = db.ReadData(query);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DvgLuong.DataSource = dt;

                    DvgLuong.Columns[0].HeaderText = "Mã Lương";
                    DvgLuong.Columns[1].HeaderText = "Mã NV";
                    DvgLuong.Columns[2].HeaderText = "Tên NV";
                    DvgLuong.Columns[3].HeaderText = "Tháng";
                    DvgLuong.Columns[4].HeaderText = "Năm";
                    DvgLuong.Columns[5].HeaderText = "Lương Tháng";
                }
                else
                {
                    MessageBox.Show("Không tìm thấy dữ liệu cho tháng và năm đã nhập.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập tháng và năm theo định dạng MM/yyyy.", "Lỗi định dạng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ----------------- LOAD TÊN CHỨC VỤ -----------------
        private void getTenChucVu()
        {
            DataTable tenCV = db.ReadData("Select TenChucVu from ChucVu ");

            if (tenCV.Rows.Count > 0)
            {
                foreach (DataRow row in tenCV.Rows)
                {
                    cbbChucVu.Items.Add(row["TenChucVu"].ToString());
                }
            }
        }

        // ----------------- LOAD CONTROL -----------------
        private void LuongNVControl_Load(object sender, EventArgs e)
        {
           
            // Lấy tất cả nhân viên đang tồn tại (bỏ điều kiện để test)
            DataTable dataTable = db.ReadData("SELECT MaNV FROM NhanVien");

            cbbMaNV.Items.Clear();

            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    cbbMaNV.Items.Add(row["MaNV"].ToString());
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhân viên nào trong cơ sở dữ liệu!", "Thông báo");
            }

            // Load danh sách chức vụ
            getTenChucVu();

            // Tháng hiện tại
            DtThangHtai.Value = DateTime.Today;

            // Load bảng lương
            LoadBangLuong();
        }


        // ----------------- LOAD BẢNG LƯƠNG -----------------
        private void LoadBangLuong()
        {
            string ShowLuong =
                "select MaLuong, NhanVien.MaNV, HoVaTen, Thang, Nam, LuongThang " +
                "from NhanVien join BangLuong on BangLuong.MaNV = NhanVien.MaNV";

            DataTable dtluong = db.ReadData(ShowLuong);
            DvgLuong.DataSource = dtluong;

            if (dtluong.Rows.Count > 0)
            {
                DvgLuong.Columns[0].HeaderText = "Mã Lương";
                DvgLuong.Columns[1].HeaderText = "Mã NV";
                DvgLuong.Columns[2].HeaderText = "Tên NV";
                DvgLuong.Columns[3].HeaderText = "Tháng";
                DvgLuong.Columns[4].HeaderText = "Năm";
                DvgLuong.Columns[5].HeaderText = "Lương Tháng";
            }
        }

        // ----------------- CHỌN MÃ NV -> ĐỔ THÔNG TIN -----------------
        
        private void cbbMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbbMaNV.SelectedItem == null) return;

            string MaNV = cbbMaNV.SelectedItem.ToString();

            string queryTenNV =
                "select HoVaTen, TenChucVu, LuongGio, sum(SoGioLam) as sogiolam " +
                "from NhanVien " +
                "join ChucVu on NhanVien.MaChucVu = ChucVu.MaChucVu " +
                "join ChamCong on NhanVien.MaNV = ChamCong.MaNV " +
                $"where NhanVien.MaNV = '{MaNV}' " +
                "group by NhanVien.MaNV, HoVaTen, TenChucVu, LuongGio";

            DataTable dtNV = db.ReadData(queryTenNV);

            if (dtNV.Rows.Count > 0)
            {
                txtTenNV.Text = dtNV.Rows[0]["HoVaTen"].ToString();
                cbbChucVu.Text = dtNV.Rows[0]["TenChucVu"].ToString();
                LuonghNV.Text = dtNV.Rows[0]["LuongGio"].ToString();
                txtSogiolam.Text = dtNV.Rows[0]["sogiolam"].ToString();
            }
            else
            {
                txtTenNV.Clear();
                LuonghNV.Clear();
                txtSogiolam.Clear();
                cbbChucVu.Text = "";

                MessageBox.Show("Không tìm thấy dữ liệu chấm công cho nhân viên này (có thể đã được tính lương).",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ----------------- TÍNH LƯƠNG -----------------
        private void btnTinhLuong_Click(object sender, EventArgs e)
        {
            // Lấy mã lương mới
            string MaLuongQuery = "select Max(MaLuong) as MaxMaLuong from BangLuong";
            DataTable dt = db.ReadData(MaLuongQuery);
            string NewMaLuong;

            if (dt.Rows.Count > 0 && dt.Rows[0]["MaxMaLuong"] != DBNull.Value)
            {
                string MaLuongOld = dt.Rows[0]["MaxMaLuong"].ToString();
                if (MaLuongOld.Length > 2)
                {
                    int nextMa = int.Parse(MaLuongOld.Substring(2)) + 1;
                    NewMaLuong = "ML" + nextMa.ToString("D3");
                }
                else
                {
                    NewMaLuong = "ML001";
                }
            }
            else
            {
                NewMaLuong = "ML001";
            }

            string MaNV = cbbMaNV.Text;
            string luongGioStr = LuonghNV.Text;
            string soGioLamStr = txtSogiolam.Text;

            if (!float.TryParse(luongGioStr, out float luongGio) ||
                !decimal.TryParse(soGioLamStr, out decimal soGioLam))
            {
                MessageBox.Show("Lương giờ hoặc số giờ làm không hợp lệ. Vui lòng chỉ nhập số.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal LuongThang = (decimal)luongGio * soGioLam;
            string thang = DtThangHtai.Value.Month.ToString();
            string nam = DtThangHtai.Value.Year.ToString();

            try
            {
                string queryLuong =
                    "insert into BangLuong(MaLuong, MaNV, Thang, Nam, LuongThang) " +
                    $"values ('{NewMaLuong}', '{MaNV}', {thang}, {nam}, {LuongThang})";

                string CheckLuong = $"select MaNV from ChamCong where MaNV = '{MaNV}'";
                DataTable dtt = db.ReadData(CheckLuong);

                if (dtt.Rows.Count > 0)
                {
                    string DeleteSoH = $"DELETE FROM ChamCong WHERE MaNV = '{MaNV}'";

                    db.ChangeData(DeleteSoH);
                    db.ChangeData(queryLuong);

                    MessageBox.Show("Tính lương thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadBangLuong();
                }
                else
                {
                    MessageBox.Show("Nhân viên đã được tính lương !", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void DvgLuong_DoubleClick(object sender, DataGridViewCellEventArgs e) { }
        private void DvgLuong_CellClick(object sender, DataGridViewCellEventArgs e) { }
        private void DvgLuong_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void DtThangHtai_ValueChanged(object sender, EventArgs e) { }
        private void guna2TextBox2_TextChanged(object sender, EventArgs e) { }
        private void dateThangluong_ValueChanged(object sender, EventArgs e) { }
    }
}
