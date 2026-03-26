using QLNhaHang.Classes;
using System;
using System.Data;
using System.Windows.Forms;

namespace QLNhaHang.DGVNhanVien
{
    public partial class ChiTiet : UserControl
    {
        Classes.Database dtBase = new Classes.Database();
        private string maNV;
        private bool lichlamviec;
        private bool chamcong;

        public ChiTiet(string maNV, bool lichlamviec, bool chamcong)
        {
            this.maNV = maNV;
            this.lichlamviec = lichlamviec;
            this.chamcong = chamcong;
            InitializeComponent();
            if (lichlamviec)
            {
                LoadLichLamViec();
            }
            else if (chamcong)
            {
                LoadChamCong();
            }
        }

        private void btnlichlamviec_Click(object sender, EventArgs e)
        {
            lichlamviec = true;
            chamcong = false;
            LoadLichLamViec();
        }

        private void btnchamcong_Click(object sender, EventArgs e)
        {
            chamcong = true;
            lichlamviec = false;
            LoadChamCong();
        }

        private void LoadLichLamViec()
        {
            DataTable dt = dtBase.ReadData($@"
        SELECT * 
        FROM LichLamViecNhanVien 
        WHERE MaNV = '{maNV}'");

            if (dt != null && dt.Rows.Count > 0)
            {
                dgvchitiet.DataSource = dt;
                dgvchitiet.Refresh();

                dgvchitiet.Columns["NgayLam"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            else
            {
                MessageBox.Show("Không có dữ liệu lịch làm việc cho nhân viên này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadChamCong()
        {
            DataTable dt = dtBase.ReadData($@"
        SELECT * 
        FROM ChamCong 
        WHERE MaNV = '{maNV}'");

            if (dt != null && dt.Rows.Count > 0)
            {
                dgvchitiet.DataSource = dt;
                dgvchitiet.Refresh();

                dgvchitiet.Columns["NgayLam"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            else
            {
                MessageBox.Show("Không có dữ liệu chấm công cho nhân viên này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        
    }
}
