using QLNhaHang.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLNhaHang.QLNhanVien
{
    public partial class LichLamViecControl : UserControl
    {
        Classes.Database dbb = new Classes.Database();
        public LichLamViecControl()
        {
            InitializeComponent();
            DvgLichLV.ReadOnly = true;
            DvgLichLV.AllowUserToAddRows = false;
        }

        private void ShowLich()
        {
            DataTable LLV = dbb.ReadData(
                "SELECT MaLichLamViec, NhanVien.MaNV, HoVaTen, CaLam.TenCa, " +
                "FORMAT(NgayLam, 'dd-MM-yyyy') AS NgayLamFormatted, LapLaiHangTuan " +
                "FROM LichLamViecNhanVien " +
                "JOIN NhanVien ON NhanVien.MaNV = LichLamViecNhanVien.MaNV " +
                "JOIN CaLam ON CaLam.MaCa = LichLamViecNhanVien.MaCa");

            // Thêm cột "NgayLamViec" vào DataTable để lưu thông tin tên thứ và ngày
            LLV.Columns.Add("NgayLamViec", typeof(string));

            // Lặp qua từng hàng trong DataTable và cập nhật cột "NgayLamViec"
            foreach (DataRow row in LLV.Rows)
            {
                string ngayLamFormatted = row["NgayLamFormatted"].ToString();
                DateTime ngayLam = DateTime.ParseExact(ngayLamFormatted, "dd-MM-yyyy", CultureInfo.InvariantCulture);

                string ngayLamViec = GetVietnameseDayOfWeek(ngayLam);
                row["NgayLamViec"] = ngayLamViec;
            }

            // Gán DataTable vào DataGridView
            DvgLichLV.DataSource = LLV;

            // Kiểm tra nếu có dữ liệu để thay đổi tiêu đề cột
            if (LLV.Rows.Count > 0)
            {
                DvgLichLV.Columns[0].HeaderText = "Mã Lịch Làm Việc";   // Đổi tiêu đề cột đầu tiên
                DvgLichLV.Columns[1].HeaderText = "Mã Nhân Viên";        // Đổi tiêu đề cột thứ hai
                DvgLichLV.Columns[2].HeaderText = "Họ và Tên";           // Đổi tiêu đề cột thứ ba
                DvgLichLV.Columns[3].HeaderText = "Tên Ca Làm";          // Đổi tiêu đề cột thứ tư
                DvgLichLV.Columns[4].HeaderText = "Ngày Làm";            // Đổi tiêu đề cột thứ năm
                DvgLichLV.Columns[5].HeaderText = "Lặp Lại Hàng Tuần";   // Đổi tiêu đề cột thứ sáu
                DvgLichLV.Columns[6].HeaderText = "Thứ";                 // Đổi tiêu đề cột mới thêm
            }
        }

        private void LichLamViecControl_Load(object sender, EventArgs e)
        {
            DataTable dataTable = dbb.ReadData($"select MaNV from NhanVien where TrangThai =1");
            if (dataTable.Rows.Count > 0)
            {
                foreach (DataRow row in dataTable.Rows)
                {
                    cbbMaNV.Items.Add(row["MaNV"].ToString());
                }
            }
            DataTable caLam = dbb.ReadData("Select TenCa from CaLam");
            if (caLam.Rows.Count > 0)
            {
                foreach (DataRow row in caLam.Rows)
                {
                    cbbCaLam.Items.Add(row["TenCa"].ToString());
                }
            }

            ShowLich();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            string queryLich = "select Max(MaLichLamViec) as MaLich " +
                               "from LichLamViecNhanVien";
            DataTable tbLich = dbb.ReadData(queryLich);
            if (tbLich.Rows.Count > 0)
            {
                string MaLichOld = tbLich.Rows[0]["MaLich"].ToString();
                if (!string.IsNullOrEmpty(MaLichOld))
                {
                    // Tách phần số từ "LLVxxx" và chuyển thành số nguyên, rồi tăng lên 1
                    int nextMa = int.Parse(MaLichOld.Substring(3)) + 1;
                    string NewMaLich = "LLV" + nextMa.ToString("D3");
                    txtMaLich.Text = NewMaLich;
                }
            }
        }

        private void cbbMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            string MaNV = cbbMaNV.Text;
            string queryTenNV = $"Select HoVaTen from NhanVien where MaNV = N'{MaNV}'";
            DataTable dtNV = dbb.ReadData(queryTenNV);
            if (dtNV.Rows.Count > 0)
            {
                string TenNV = dtNV.Rows[0]["HoVaTen"].ToString();
                txtTenNV.Text = TenNV;
            }
        }

        private string getMaCa()
        {
            string TenCa = cbbCaLam.Text;
            string queryMa = "select MaCa " +
                               $"from Calam where TenCa = N'{TenCa}'";
            DataTable tbLich = dbb.ReadData(queryMa);
            string MaCa = "";
            if (tbLich.Rows.Count > 0)
            {
                MaCa = tbLich.Rows[0]["MaCa"].ToString();
            }
            return MaCa;
        }

        private void AddLichLVNV()
        {
            string MaNV = cbbMaNV.SelectedItem?.ToString();
            string TenNV = txtTenNV.Text.Trim();
            string TenCa = cbbCaLam.SelectedItem?.ToString();
            DateTime NgayLam = DateNgayLam.Value;

            // CHUẨN HÓA NGÀY ĐỂ ĐƯA VÀO SQL
            string ngayLamSql = NgayLam.ToString("yyyy-MM-dd");

            string MaLich = txtMaLich.Text;
            bool LapLai = rdtLapLaiLich.Checked;

            if (NgayLam < DateTime.Now.Date)
            {
                MessageBox.Show("Không thể thêm lịch làm việc cho ngày trong quá khứ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(MaNV) ||
                string.IsNullOrEmpty(TenCa) ||
                string.IsNullOrEmpty(MaLich))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string queryADD =
                    "insert into LichLamViecNhanVien(MaLichLamViec,MaNV,NgayLam,MaCa,LapLaiHangTuan) " +
                    $"values ('{MaLich}',{MaNV},'{ngayLamSql}','{getMaCa()}',{(LapLai ? 1 : 0)})";

                dbb.ChangeData(queryADD);
                MessageBox.Show("Thêm lịch Nhân Viên Thành Công !", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowLich();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            AddLichLVNV();
            btnLuu.Enabled = false;
            btnThem.Enabled = true;
        }

        private string GetVietnameseDayOfWeek(DateTime date)
        {
            switch (date.DayOfWeek)
            {
                case DayOfWeek.Monday: return "Thứ Hai";
                case DayOfWeek.Tuesday: return "Thứ Ba";
                case DayOfWeek.Wednesday: return "Thứ Tư";
                case DayOfWeek.Thursday: return "Thứ Năm";
                case DayOfWeek.Friday: return "Thứ Sáu";
                case DayOfWeek.Saturday: return "Thứ Bảy";
                case DayOfWeek.Sunday: return "Chủ Nhật";
                default: return "";
            }
        }

        private void DateNgayLam_ValueChanged(object sender, EventArgs e)
        {
            DateTime selectedDate = DateNgayLam.Value;
            string vietnameseDayOfWeek = GetVietnameseDayOfWeek(selectedDate);
            // Nếu muốn hiển thị thêm ra label nào đó thì set tại đây
        }

        private void txtTimKiemNgayLV_Click(object sender, EventArgs e)
        {
            DateTime date = DateSearchLamViec.Value;
            string da = date.ToString("yyyy-MM-dd"); // Chuyển đổi ngày thành định dạng yyyy-MM-dd

            // Sử dụng chuỗi với định dạng đã chuyển đổi vào câu truy vấn
            string queryNgay =
                "SELECT MaLichLamViec, NhanVien.MaNV, HoVaTen, CaLam.TenCa, " +
                "FORMAT(NgayLam, 'dd-MM-yyyy') AS NgayLamFormatted, LapLaiHangTuan " +
                "FROM LichLamViecNhanVien " +
                "JOIN NhanVien ON NhanVien.MaNV = LichLamViecNhanVien.MaNV " +
                "JOIN CaLam ON CaLam.MaCa = LichLamViecNhanVien.MaCa " +
                $"WHERE NgayLam = '{da}'";

            // Thực hiện câu truy vấn
            DataTable dataTable = dbb.ReadData(queryNgay);
            DvgLichLV.DataSource = dataTable;

            // Cập nhật tiêu đề cột DataGridView
            DvgLichLV.Columns[0].HeaderText = "Mã Lịch Làm Việc";
            DvgLichLV.Columns[1].HeaderText = "Mã Nhân Viên";
            DvgLichLV.Columns[2].HeaderText = "Họ và Tên";
            DvgLichLV.Columns[3].HeaderText = "Tên Ca Làm";
            DvgLichLV.Columns[4].HeaderText = "Ngày Làm";
            DvgLichLV.Columns[5].HeaderText = "Lặp Lại Hàng Tuần";

            if (dataTable.Rows.Count == 0)
            {
                MessageBox.Show("Không có Lịch làm việc cho nhân viên !", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTimKiemMNV_Click(object sender, EventArgs e)
        {
            int Manv = int.Parse(cbbMaNV.Text);

            string queryNgay =
                "SELECT MaLichLamViec, NhanVien.MaNV, HoVaTen, CaLam.TenCa, " +
                "FORMAT(NgayLam, 'dd-MM-yyyy') AS NgayLamFormatted, LapLaiHangTuan " +
                "FROM LichLamViecNhanVien " +
                "JOIN NhanVien ON NhanVien.MaNV = LichLamViecNhanVien.MaNV " +
                "JOIN CaLam ON CaLam.MaCa = LichLamViecNhanVien.MaCa " +
                $"WHERE NhanVien.MaNV = {Manv}";

            DataTable dataTable = dbb.ReadData(queryNgay);
            DvgLichLV.DataSource = dataTable;

            DvgLichLV.Columns[0].HeaderText = "Mã Lịch Làm Việc";
            DvgLichLV.Columns[1].HeaderText = "Mã Nhân Viên";
            DvgLichLV.Columns[2].HeaderText = "Họ và Tên";
            DvgLichLV.Columns[3].HeaderText = "Tên Ca Làm";
            DvgLichLV.Columns[4].HeaderText = "Ngày Làm";
            DvgLichLV.Columns[5].HeaderText = "Lặp Lại Hàng Tuần";

            if (dataTable.Rows.Count == 0)
            {
                MessageBox.Show("Không có Lịch làm việc cho nhân viên !", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string formattedDate = DateNgayLam.Value.ToString("yyyy-MM-dd");
            bool LapLai = rdtLapLaiLich.Checked;

            string Query =
                $"update LichLamViecNhanVien set NgayLam = N'{formattedDate}', MaCa = N'{getMaCa()}', " +
                $"LapLaiHangTuan = {(LapLai ? 1 : 0)} where MaLichLamViec = N'{txtMaLich.Text}' ";

            dbb.ChangeData(Query);
            MessageBox.Show("Cập nhật lịch Nhân Viên Thành Công !", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ShowLich();
            btnSua.Enabled = false;
        }

        private void DvgLichLV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            btnSua.Enabled = true;
        }

        private void DvgLichLV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string MaLich = DvgLichLV.CurrentRow.Cells[0].Value.ToString();
            string MaNV = DvgLichLV.CurrentRow.Cells[1].Value.ToString();
            string TenNV = DvgLichLV.CurrentRow.Cells[2].Value.ToString();
            string CaLam = DvgLichLV.CurrentRow.Cells[3].Value.ToString();
            string NgayLam = DvgLichLV.CurrentRow.Cells[4].Value.ToString();
            bool LapLai = Convert.ToBoolean(DvgLichLV.CurrentRow.Cells[5].Value);
            rdtLapLaiLich.Checked = LapLai;

            cbbMaNV.Text = MaNV;
            txtMaLich.Text = MaLich;
            txtTenNV.Text = TenNV;
            cbbCaLam.Text = CaLam;
            cbbMaNV.Enabled = false;
            txtTenNV.Enabled = false;
            txtMaLich.Enabled = false;

            DateTime parsedDate;
            if (DateTime.TryParseExact(NgayLam, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                       DateTimeStyles.None, out parsedDate))
            {
                DateNgayLam.Value = parsedDate;
            }
            else
            {
                MessageBox.Show("Định dạng ngày không hợp lệ. Định dạng đúng: dd-MM-yyyy",
                                "Invalid Date Format",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                DateNgayLam.Value = DateTime.Today;
            }
        }

        private void DvgLichLV_DoubleClick(object sender, EventArgs e)
        {
            // Lấy mã lịch từ dòng hiện tại trong DataGridView
            string MaLich = DvgLichLV.CurrentRow.Cells[0].Value.ToString();
            string NgayLam = DvgLichLV.CurrentRow.Cells[4].Value.ToString();
            DateTime parsedDate;

            // Phân tích chuỗi ngày theo định dạng dd-MM-yyyy
            if (DateTime.TryParseExact(NgayLam, "dd-MM-yyyy", null,
                                       DateTimeStyles.None, out parsedDate))
            {
                // Chuyển đổi sang định dạng yyyy-MM-dd
                string formattedDate = parsedDate.ToString("yyyy-MM-dd");

                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa lịch nhân viên này không?",
                                                      "Xác nhận",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string query =
                        $"DELETE FROM LichLamViecNhanVien WHERE MaLichLamViec = N'{MaLich}' AND NgayLam = '{formattedDate}'";
                    dbb.ChangeData(query);

                    MessageBox.Show("Xóa lịch Nhân Viên Thành Công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ShowLich();
                }
            }
            else
            {
                MessageBox.Show("Ngày không hợp lệ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
