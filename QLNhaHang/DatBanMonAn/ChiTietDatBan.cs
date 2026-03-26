using QLNhaHang.QuanLyKho.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Globalization;

namespace QLNhaHang.DatBanMonAn
{
    public partial class ChiTietDatBan : Form
    {
        string tenban;
        string MaHoaDon;
        string sdthoai;
        private Classes.Database dtBase = new Classes.Database();
        private System.Windows.Forms.Panel guna2Panel;
        public ChiTietDatBan(string tenbandat,string mahd, System.Windows.Forms.Panel mainPanel)
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            tenBanAn.Text = tenbandat;
            ThanhToan.Enabled = false;
            maHoaDon.Text = mahd;
            LoadMonAnInDataView();
            cbbTenMon.Enabled = false;
            cbbThucDon.Enabled = false;
            soLuongMon.Enabled = false;
            luuMonAn.Enabled = false;
            LoadThucDon();
            GiamGia();
            TongTien();
            maNhanVien.Text = Program.MaNV;
            TienThanhToan();
            this.guna2Panel = mainPanel;
        }

        public void LoadMonAnInDataView()
        {
            try
            {
                string query = $@"
            SELECT 
                ma.TenMonAn AS TenMonAn,
                ma.GiaTien AS DonGia,
                cthd.SoLuong AS SoLuong,
                (cthd.SoLuong * ma.GiaTien) AS ThanhTien
            FROM ChiTietHoaDon cthd
            JOIN MonAn ma ON cthd.MaMonAn = ma.MaMonAn
            WHERE cthd.MaHoaDon = N'{maHoaDon.Text}'";

                DataTable db = dtBase.ReadData(query);
                dataChiTietMonAn.DataSource = db;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách món ăn: " + ex.Message);
            }
        }

        


        private void LoadThucDon()
        {
            try
            {

                string query = $"SELECT TenDanhMuc FROM DanhMuc where DanhMuc.MaDanhMuc != {1} and DanhMuc.MaDanhMuc != {2}";
                DataTable thucDonList = dtBase.ReadData(query);
                cbbThucDon.Items.Clear();
                foreach (DataRow row in thucDonList.Rows)
                {
                    cbbThucDon.Items.Add(row["TenDanhMuc"].ToString());
                }


                if (cbbThucDon.Items.Count > 0)
                {
                    cbbThucDon.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
        }
        private void LoadMonAn(string tenDanhMuc)
        {
            try
            {
                string query = $"SELECT TenMonAn FROM MonAn join DanhMuc on MonAn.MaDanhMuc = DanhMuc.MaDanhMuc WHERE DanhMuc.TenDanhMuc =  N'{tenDanhMuc}' ";
                DataTable monAnList = dtBase.ReadData(query);

                cbbTenMon.Items.Clear();


                foreach (DataRow row in monAnList.Rows)
                {
                    cbbTenMon.Items.Add(row["TenMonAn"].ToString());
                }


                if (cbbTenMon.Items.Count > 0)
                {
                    cbbTenMon.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi tải món ăn: " + ex.Message);
            }
        }
        

        private void suaMonAn_Click(object sender, EventArgs e)
        {
            cbbTenMon.Enabled = true;
            cbbThucDon.Enabled = true;
            soLuongMon.Enabled = true;
            luuMonAn.Enabled = true;
        }

        private void cbbThucDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDanhMuc = cbbThucDon.SelectedItem.ToString();
            LoadMonAn(selectedDanhMuc);
        }

        public string MaVoucher = null;
        public void GiamGia()
        {
            DataTable db = dtBase.ReadData($"SELECT sum(SoLuong*ma.GiaTien) as ThanhTien  FROM ChiTietHoaDon cthd" +
              $" join MonAn ma on cthd.MaMonAn = ma.MaMonAn" +
              $" WHERE MaHoaDon = N'{maHoaDon.Text}'");

            decimal tien = Convert.ToDecimal(db.Rows[0]["ThanhTien"].ToString());

            string query = $"SELECT SoLuong, GiamGia, MaVoucher " +
               $"FROM Voucher " +
               $"WHERE {tien.ToString(CultureInfo.InvariantCulture)} >= MucApDung " +
               $"AND GETDATE() BETWEEN NgayApDung AND NgayKeThuc " +
               $"AND SoLuong > 0";
            DataTable bangVoucher = dtBase.ReadData(query);
            if (bangVoucher.Rows.Count > 0)
            {
                int maxGiamGia = 0;
                string bestVoucher = null;

                foreach (DataRow row in bangVoucher.Rows)
                {
                    int giamGia = Convert.ToInt32(row["GiamGia"]);
                    int soLuong = Convert.ToInt32(row["SoLuong"]);
                    if (giamGia > maxGiamGia && soLuong > 0)
                    {
                        maxGiamGia = giamGia;
                        bestVoucher = row["MaVoucher"].ToString();
                    }
                }

                if (!string.IsNullOrEmpty(bestVoucher))
                {
                    giamGia.Text = maxGiamGia.ToString();
                    MaVoucher = bestVoucher.Trim();
                }
                else
                {
                    giamGia.Text = "0";
                    MaVoucher = null;
                }


            }
            else
            {
                giamGia.Text = "0";
                MaVoucher = null;
            }
        }
        
        private void TongTien()
        {
            DataTable db = dtBase.ReadData($"SELECT sum(SoLuong*ma.GiaTien) as ThanhTien  FROM ChiTietHoaDon cthd" +
               $" join MonAn ma on cthd.MaMonAn = ma.MaMonAn" +
               $" WHERE MaHoaDon = N'{maHoaDon.Text}'");
            tienMonAn.Text = db.Rows[0]["ThanhTien"].ToString();

        }

        //bwefwefwee
        //private void soDienThoai_TextChanged(object sender, EventArgs e)
        //{
        //    if (soDienThoai.Text.Length == 10)
        //    {
        //        string so = soDienThoai.Text.Trim();


        //        string query = $"SELECT TenKH, GioiTinh FROM KHachHang WHERE SoDienThoai = {so}";
        //        DataTable dt = dtBase.ReadData(query);

        //        if (dt.Rows.Count > 0)
        //        {

        //            txtTenKhachHang.Text = dt.Rows[0]["TenKH"].ToString();
        //            string gender = dt.Rows[0]["GioiTinh"].ToString().Trim();
        //            if (gender == "Nam")
        //            {
        //                nam.Checked = true;
        //                nu.Checked = false;
        //            }
        //            else if (gender == "Nữ")
        //            {
        //                nu.Checked = true;
        //                nam.Checked = false;
        //            }
        //            else
        //            {
        //                nam.Checked = false;
        //                nu.Checked = false;
        //            }

        //            txtTenKhachHang.Enabled = false;
        //            nam.Enabled = false;
        //            nu.Enabled = false;
        //        }
        //        else
        //        {
        //            MessageBox.Show("Không có thông tin khách hàng, vui lòng điền đầy đủ.");
        //            LoadKhach();
        //        }
        //    }
        //    else
        //    {

        //        LoadKhach();
        //    }
        //}
        //private void LoadKhach()
        //{
        //    txtTenKhachHang.Text = "";
        //    nam.Checked = false;
        //    nu.Checked = false;
        //    txtTenKhachHang.Enabled = true;
        //    nam.Enabled = true;
        //    nu.Enabled = true;
        //}


        private void TienThanhToan()
        {
            try
            {
                // 🔹 Lấy tổng tiền món ăn
                DataTable db = dtBase.ReadData($@"
            SELECT SUM(SoLuong * ma.GiaTien) AS ThanhTien 
            FROM ChiTietHoaDon cthd 
            JOIN MonAn ma ON cthd.MaMonAn = ma.MaMonAn 
            WHERE MaHoaDon = N'{maHoaDon.Text}'");

                if (db.Rows.Count == 0 || db.Rows[0]["ThanhTien"] == DBNull.Value)
                {
                    tongTien.Text = "0";
                    return;
                }

                decimal tienAn = Convert.ToDecimal(db.Rows[0]["ThanhTien"], CultureInfo.InvariantCulture);

                // 🔹 Áp dụng giảm giá (nếu có)
                DataTable giamgia = dtBase.ReadData($@"
            SELECT TOP 1 GiamGia, MaVoucher 
            FROM Voucher 
            WHERE {tienAn.ToString(CultureInfo.InvariantCulture)} >= MucApDung 
              AND GETDATE() BETWEEN NgayApDung AND NgayKeThuc 
              AND SoLuong > 0
            ORDER BY GiamGia DESC");

                decimal thanhToan = tienAn;
                if (giamgia.Rows.Count > 0 && giamgia.Rows[0]["GiamGia"] != DBNull.Value)
                {
                    int giamGiaTien = Convert.ToInt32(giamgia.Rows[0]["GiamGia"]);
                    thanhToan = tienAn * (1 - (giamGiaTien / 100m));

                    giamGia.Text = giamGiaTien.ToString();
                    MaVoucher = giamgia.Rows[0]["MaVoucher"].ToString();
                }
                else
                {
                    giamGia.Text = "0";
                    MaVoucher = null;
                }

                tongTien.Text = thanhToan.ToString(CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tính tiền thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void luuMonAn_Click(object sender, EventArgs e)
        {
            try
            {
                string tenMonAn = cbbTenMon.SelectedItem?.ToString() ?? "";
                int soLuongMoi = (int)soLuongMon.Value;
                string maHoa = maHoaDon.Text;

                if (string.IsNullOrEmpty(tenMonAn) || soLuongMoi <= 0)
                {
                    MessageBox.Show("Vui lòng chọn món ăn và nhập số lượng hợp lệ!", "Thông báo");
                    return;
                }

                // 🔹 Lấy mã món ăn và đơn giá
                string queryMaMonAn = $"SELECT MaMonAn, GiaTien FROM MonAn WHERE TenMonAn = N'{tenMonAn.Replace("'", "''")}'";
                DataTable bangMon = dtBase.ReadData(queryMaMonAn);

                if (bangMon.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy món ăn trong cơ sở dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int maMonAn = Convert.ToInt32(bangMon.Rows[0]["MaMonAn"]);
                decimal giaTien = Convert.ToDecimal(bangMon.Rows[0]["GiaTien"], CultureInfo.InvariantCulture);

                // 🔹 Kiểm tra xem món đã tồn tại trong hóa đơn chưa
                string queryCheckChiTiet = $"SELECT * FROM ChiTietHoaDon WHERE MaHoaDon = N'{maHoa}' AND MaMonAn = {maMonAn}";
                DataTable bangChiTiet = dtBase.ReadData(queryCheckChiTiet);

                if (bangChiTiet.Rows.Count > 0)
                {
                    // 🔸 Nếu có rồi thì cập nhật số lượng
                    int soLuongHienTai = Convert.ToInt32(bangChiTiet.Rows[0]["SoLuong"]);
                    int tongSoLuong = soLuongHienTai + soLuongMoi;

                    string queryUpdate = $@"
                UPDATE ChiTietHoaDon 
                SET SoLuong = {tongSoLuong}, GiaTien = {giaTien.ToString(CultureInfo.InvariantCulture)}, ThoiGian = GETDATE()
                WHERE MaHoaDon = N'{maHoa}' AND MaMonAn = {maMonAn}";
                    dtBase.ChangeData(queryUpdate);
                }
                else
                {
                    // 🔸 Nếu chưa có thì thêm mới
                    string queryInsert = $@"
                INSERT INTO ChiTietHoaDon (MaHoaDon, MaMonAn, ThoiGian, GiaTien, SoLuong)
                VALUES (N'{maHoa}', {maMonAn}, GETDATE(), {giaTien.ToString(CultureInfo.InvariantCulture)}, {soLuongMoi})";
                    dtBase.ChangeData(queryInsert);
                }

                // 🔹 Cập nhật lại giao diện và tổng
                LoadMonAnInDataView();
                TongTien();
                GiamGia();
                TienThanhToan();

                MessageBox.Show("Đã lưu món ăn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu món ăn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dataChiTietMonAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                
                if (e.RowIndex >= 0)
                {
                    
                    string tenMon = dataChiTietMonAn.Rows[e.RowIndex].Cells["TenMonAn"].Value.ToString();
                    DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa món ăn '{tenMon}' không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        
                        string query = $"DELETE FROM ChiTietHoaDon WHERE MaHoaDon = '{maHoaDon.Text}' AND MaMonAn = " +
                                       $"(SELECT MaMonAn FROM MonAn WHERE TenMonAn = N'{tenMon}')";
                        dtBase.ChangeData(query);
                        LoadMonAnInDataView();
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một hàng hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
               
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void luuHoaDon_Click(object sender, EventArgs e)
        {
            try
            {
                string maHD = maHoaDon.Text.Trim();
                string tenban = tenBanAn.Text.Trim();

                // 🔹 Lấy mã bàn
                string getMaBanQuery = $"SELECT MaBan FROM DanhSachBan WHERE TenBan = N'{tenban.Replace("'", "''")}'";
                DataTable banx = dtBase.ReadData(getMaBanQuery);
                int maban = (banx.Rows.Count > 0) ? Convert.ToInt32(banx.Rows[0]["MaBan"]) : 0;

                // 🔹 Kiểm tra tổng tiền
                if (!decimal.TryParse(tongTien.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal tongtienThanhToan))
                {
                    MessageBox.Show("Tổng tiền không hợp lệ.", "Thông báo");
                    return;
                }

                string maNV = Program.MaNV;

                // 🔹 Cập nhật hóa đơn
                string updateHoaDonQuery = $@"
            UPDATE HoaDon 
            SET NgayXuat = GETDATE(),
                MaNV = {maNV},
                MaBan = {maban},
                MaVoucher = {(MaVoucher != null ? $"N'{MaVoucher}'" : "NULL")},
                TongTien = {tongtienThanhToan.ToString(CultureInfo.InvariantCulture)}
            WHERE MaHoaDon = N'{maHD}'";

                dtBase.ChangeData(updateHoaDonQuery);

                // 🔹 Giảm số lượng voucher sau khi áp dụng
                if (!string.IsNullOrEmpty(MaVoucher))
                {
                    string updateGiamGiaQuery = $"UPDATE Voucher SET SoLuong = SoLuong - 1 WHERE MaVoucher = N'{MaVoucher}'";
                    dtBase.ChangeData(updateGiamGiaQuery);
                }

                ThanhToan.Enabled = true;
                MessageBox.Show("Lưu hóa đơn thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void ThanhToan_Click(object sender, EventArgs e)
        {
            ThanhToan tt = new ThanhToan(maHoaDon.Text, tenBanAn.Text, guna2Panel);
            tt.Show();
            this.Close();
        }
    }
}
