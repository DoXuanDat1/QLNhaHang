using QLNhaHang.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace QLNhaHang.QLNhanVien
{
    public partial class ChamCongNV : Form
    {
        Classes.Database dbb = new Classes.Database();
        public ChamCongNV()
        {
            InitializeComponent();
        }

        private string getMaCa()
        {
            string TenCa = cbbCaLam.SelectedItem.ToString();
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

        private void btnChamCong_Click(object sender, EventArgs e)
        {
            string MaNV = cbbMaNV.Text;
            string MaCC = TxtMaChamCong.Text;

            // Dùng DateTime chuẩn, format rõ ràng cho SQL
            DateTime today = DateTime.Today;
            string ngayLamSql = today.ToString("yyyy-MM-dd");
            DateNgayLam.Text = today.ToString("dd/MM/yyyy"); // chỉ để hiển thị

            string Tenca = cbbCaLam.Text;

            if (
                 string.IsNullOrWhiteSpace(MaNV) ||
                 string.IsNullOrWhiteSpace(Tenca) ||
                 string.IsNullOrWhiteSpace(txtTenNV.Text)
             )
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(MaNV))
            {
                MessageBox.Show("Vui lòng chọn mã nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // kiểm tra có lịch làm hay không
            string queryCa =
                "select MaCa " +
                "from LichLamViecNhanVien " +
                $"where MaNV = N'{MaNV}' and MaCa = N'{getMaCa()}' and NgayLam = '{ngayLamSql}'";
            DataTable dt = dbb.ReadData(queryCa);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Nhân viên không có ca làm này trong ngày !", "Thông báo !", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbCaLam.SelectedItem = null;
                return;
            }

            // Kiểm tra ca này đã chấm chưa
            string ktr =
                "select MaChamCong " +
                $"from ChamCong where MaCa = N'{getMaCa()}' and NgayLam = '{ngayLamSql}'";
            DataTable ktrr = dbb.ReadData(ktr);
            if (ktrr.Rows.Count > 0)
            {
                MessageBox.Show("Ca này của Nhân viên đã chấm !", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DateTime thoigianVao = dateTGvao.Value;
                DateTime thoigianra = dateTGra.Value;

                if (thoigianra < thoigianVao)
                {
                    MessageBox.Show("Thời gian ra không thể trước thời gian vào. Vui lòng kiểm tra dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    // Tính toán số giờ làm
                    TimeSpan sogiolamSpan = thoigianra - thoigianVao;
                    decimal sogiolam = Math.Round((decimal)sogiolamSpan.TotalHours, 2);

                    string queryCC =
                        "insert into ChamCong(MaChamCong,MaNV,NgayLam,MaCa,ThoiGianBatDau,ThoiGianKetThuc,SoGioLam) " +
                        $"values ('{MaCC}','{MaNV}','{ngayLamSql}','{getMaCa()}'," +
                        $"'{thoigianVao:yyyy-MM-dd HH:mm:ss}','{thoigianra:yyyy-MM-dd HH:mm:ss}','{sogiolam}')";

                    dbb.ChangeData(queryCC);
                    MessageBox.Show("Chấm công thành công !", "Thông báo !", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Định dạng thời gian không hợp lệ. Vui lòng nhập lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void AddViecTuDong()
        {
            // Lấy danh sách nhân viên có lịch làm việc lặp lại hàng tuần
            string queryLichLam = "SELECT MaNV,MaCa, NgayLam FROM LichLamViecNhanVien WHERE lapLaiHangTuan = 1";
            DataTable dtLichLam = dbb.ReadData(queryLichLam);

            foreach (DataRow row in dtLichLam.Rows)
            {
                DateTime ngayLam = DateTime.Parse(row["NgayLam"].ToString()); // Ngày làm việc hiện tại của nhân viên
                DateTime ngayLamTiepTheo = ngayLam.AddDays(7); // Cộng 7 ngày để tính ngày làm việc tuần sau

                string maNV = row["MaNV"].ToString(); // Mã nhân viên
                string maCa = row["MaCa"].ToString(); // Mã ca

                // Tìm mã lịch mới
                string queryLich = "select Max(MaLichLamViec) as MaLich " +
                               "from LichLamViecNhanVien";
                DataTable tbLich = dbb.ReadData(queryLich);
                string NewMaLich = "";
                if (tbLich.Rows.Count > 0)
                {
                    string MaLichOld = tbLich.Rows[0]["MaLich"].ToString();
                    if (!string.IsNullOrEmpty(MaLichOld))
                    {
                        int nextMa = int.Parse(MaLichOld.Substring(3)) + 1;
                        NewMaLich = "LLV" + nextMa.ToString("D3");
                    }
                }

                string queryKtr =
                    $"SELECT NgayLam FROM LichLamViecNhanVien WHERE MaNV = N'{maNV}' AND NgayLam = '{ngayLamTiepTheo:yyyy-MM-dd}'";
                DataTable result = dbb.ReadData(queryKtr);

                if (result.Rows.Count == 0) // Nếu chưa có ngày làm việc đó
                {
                    string queryADD =
                        "insert into LichLamViecNhanVien(MaLichLamViec,MaNV,NgayLam,MaCa,LapLaiHangTuan) " +
                        $"values ('{NewMaLich}','{maNV}','{ngayLamTiepTheo:yyyy-MM-dd}','{maCa}',1)";
                    dbb.ChangeData(queryADD);
                }
            }
        }

        private void cbbMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DateTime today = DateTime.Today;
                string ngayLamSql = today.ToString("yyyy-MM-dd");

                string queryKtr =
                    "SELECT NgayLam FROM LichLamViecNhanVien " +
                    $"WHERE MaNV = N'{cbbMaNV.Text}' AND NgayLam = '{ngayLamSql}'";
                DataTable dt = dbb.ReadData(queryKtr);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Nhân viên không có lịch làm việc trong ngày !!", "Thông báo !", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string queryCaLam =
                    "SELECT TenCa FROM CaLam " +
                    "JOIN LichLamViecNhanVien ON LichLamViecNhanVien.MaCa = CaLam.MaCa " +
                    $"WHERE LichLamViecNhanVien.MaNV = N'{cbbMaNV.Text}' AND NgayLam = '{ngayLamSql}'";
                DataTable caLam = dbb.ReadData(queryCaLam);

                if (caLam.Rows.Count > 0)
                {
                    cbbCaLam.Items.Clear();
                    foreach (DataRow row in caLam.Rows)
                    {
                        cbbCaLam.Items.Add(row["TenCa"].ToString());
                    }
                }
                else
                {
                    MessageBox.Show("Không có ca làm cho nhân viên trong ngày này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                string queryCC = "SELECT Max(MaChamCong) AS MaxMaChamCong FROM ChamCong";
                DataTable tbLich = dbb.ReadData(queryCC);

                if (tbLich.Rows.Count > 0)
                {
                    var maCCold = tbLich.Rows[0]["MaxMaChamCong"];

                    if (maCCold == DBNull.Value || string.IsNullOrEmpty(maCCold.ToString()))
                    {
                        TxtMaChamCong.Text = "CC001";
                    }
                    else
                    {
                        string MaCColdStr = maCCold.ToString();
                        int nextMa = int.Parse(MaCColdStr.Substring(2)) + 1;
                        TxtMaChamCong.Text = "CC" + nextMa.ToString("D3");
                    }
                }
                else
                {
                    TxtMaChamCong.Text = "CC001";
                }

                string queryTenNV =
                    $"SELECT HoVaTen FROM NhanVien WHERE MaNV = N'{cbbMaNV.Text}'";
                DataTable dtNV = dbb.ReadData(queryTenNV);
                if (dtNV.Rows.Count > 0)
                {
                    string TenNV = dtNV.Rows[0]["HoVaTen"].ToString();
                    txtTenNV.Text = TenNV;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChamCongNV_Load(object sender, EventArgs e)
        {
            //AddViecTuDong();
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

            // hiển thị ngày hiện tại
            DateNgayLam.Text = DateTime.Today.ToString("dd/MM/yyyy");
        }

        private void cbbCaLam_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
