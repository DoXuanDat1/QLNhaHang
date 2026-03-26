using ClosedXML.Excel;
using QLNhaHang.KhachHang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Globalization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using Excel = Microsoft.Office.Interop.Excel;
namespace QLNhaHang.DatBanMonAn
{
    public partial class ThanhToan : Form
    {
        private Classes.Database dtBase = new Classes.Database();
        private UserControlDatBanMonAn ucDatBanMonAn;
        private System.Windows.Forms.Panel guna2Panel;
        
        public ThanhToan(string mahd , string tenban, System.Windows.Forms.Panel guna2Panel)
        {
            InitializeComponent();

            txtmaHoaDon.Text = mahd;
            tenBan.Text = tenban;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            LoadMonAnInDataView();
            dataChiTietMonAn.RowTemplate.Height = 40;
            dataChiTietMonAn.ColumnHeadersHeight = 40;
            xuatHoaDon.Enabled = false;
            txtmaNhanVien.Text = Program.MaNV;
            dtpk.Value = DateTime.Now;
            TienThanhToan();
            TongTien();
            GiamGia();
            this.guna2Panel = guna2Panel;
            LoadttKhachHang();


        }

        public string MaVoucher = null;
        public void GiamGia()
        {
            DataTable db = dtBase.ReadData($"SELECT sum(SoLuong*ma.GiaTien) as ThanhTien  FROM ChiTietHoaDon cthd" +
              $" join MonAn ma on cthd.MaMonAn = ma.MaMonAn" +
              $" WHERE MaHoaDon = N'{txtmaHoaDon.Text}'");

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
               $" WHERE MaHoaDon = N'{txtmaHoaDon.Text}'");
            tienMonAn.Text = db.Rows[0]["ThanhTien"].ToString();

        }
        public void LoadMonAnInDataView()
        {
            DataTable db = dtBase.ReadData($"SELECT TenMonAn,ma.GiaTien, SoLuong, SoLuong*ma.GiaTien as ThanhTien  FROM ChiTietHoaDon cthd" +
                $" join MonAn ma on cthd.MaMonAn = ma.MaMonAn" +
                $" WHERE MaHoaDon = N'{txtmaHoaDon.Text}'");
            dataChiTietMonAn.DataSource = db;
        }
        /*private void soDienThoai_TextChanged(object sender, EventArgs e)
        {
            if (txtsoDienThoai.Text.Length == 10)
            {
                string so = txtsoDienThoai.Text.Trim();


                string query = $"SELECT TenKH, GioiTinh FROM KHachHang WHERE SoDienThoai = {so}";
                DataTable dt = dtBase.ReadData(query);

                if (dt.Rows.Count > 0)
                {

                    TenKhachHang.Text = dt.Rows[0]["TenKH"].ToString();
                    string gender = dt.Rows[0]["GioiTinh"].ToString().Trim();
                    if (gender == "Nam")
                    {
                        bnam.Checked = true;
                        bnu.Checked = false;
                    }
                    else if (gender == "Nữ")
                    {
                        bnu.Checked = true;
                        bnam.Checked = false;
                    }
                    else
                    {
                        bnam.Checked = false;
                        bnu.Checked = false;
                    }

                    TenKhachHang.Enabled = false;
                    bnam.Enabled = false;
                    bnu.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Không có thông tin khách hàng, vui lòng điền đầy đủ.");
                    LoadKhach();
                }
            }
            else
            {

                LoadKhach();
            }
        }*/
        private void LoadKhach()
        {
            TenKhachHang.Text = "";
            bnam.Checked = false;
            bnu.Checked = false;
            TenKhachHang.Enabled = true;
            bnam.Enabled = true;
            bnu.Enabled = true;
        }
        private void LoadttKhachHang()
        {
            try
            {
                // Truy vấn KH từ chính HoaDon (nếu đã có)
                string query = $@"
            SELECT 
                ISNULL(KH.HoKH, '') + ' ' + ISNULL(KH.TenKH, '') AS HoTenDayDu,
                KH.SoDienThoai,
                KH.GioiTinh
            FROM HoaDon HD
            LEFT JOIN KhachHang KH ON HD.MaKhachHang = KH.MaKH
            WHERE HD.MaHoaDon = N'{txtmaHoaDon.Text}'";

                DataTable dtKH = dtBase.ReadData(query);

                // Nếu HoaDon chưa có MaKhachHang => Thử tìm trong KH theo SoDienThoai đã nhập khi đặt bàn
                if (dtKH.Rows.Count == 0 || string.IsNullOrWhiteSpace(dtKH.Rows[0]["HoTenDayDu"].ToString()))
                {
                    string backupQuery = $@"
                SELECT TOP 1 
                    ISNULL(HoKH, '') + ' ' + ISNULL(TenKH, '') AS HoTenDayDu,
                    SoDienThoai,
                    GioiTinh
                FROM KhachHang
                WHERE SoDienThoai IN (
                    SELECT TOP 1 KH.SoDienThoai 
                    FROM KhachHang KH
                    JOIN HoaDon HD2 ON HD2.MaHoaDon = N'{txtmaHoaDon.Text}'
                )";

                    dtKH = dtBase.ReadData(backupQuery);
                }

                if (dtKH.Rows.Count > 0)
                {
                    TenKhachHang.Text = dtKH.Rows[0]["HoTenDayDu"].ToString().Trim();
                    txtsoDienThoai.Text = dtKH.Rows[0]["SoDienThoai"].ToString().Trim();

                    string gioiTinh = dtKH.Rows[0]["GioiTinh"].ToString().Trim();
                    if (gioiTinh.Equals("Nam", StringComparison.OrdinalIgnoreCase))
                    {
                        bnam.Checked = true;
                        bnu.Checked = false;
                    }
                    else if (gioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
                    {
                        bnu.Checked = true;
                        bnam.Checked = false;
                    }

                    TenKhachHang.Enabled = true;
                    txtsoDienThoai.Enabled = true;
                    bnam.Enabled = true;
                    bnu.Enabled = true;
                }
                else
                {
                    // Nếu không tìm thấy khách hàng
                    TenKhachHang.Text = "";
                    txtsoDienThoai.Text = "";
                    bnam.Checked = false;
                    bnu.Checked = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin khách hàng: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        public event EventHandler DuLieuDaThayDoi;
        //private void luuHoaDon_Click(object sender, EventArgs e)
        //{
        //    //string maHD = maHoaDon.Text.Trim();
        //    //string so = soDienThoai.Text.Trim();
        //    //string tenkh = txtTenKhachHang.Text.Trim();
        //    //string tenban = tenBan.Text.Trim();

        //    //if (string.IsNullOrEmpty(so))
        //    //{
        //    //    MessageBox.Show("Vui lòng điền thông tin khách hàng.");
        //    //    return;
        //    //}

        //    //if (string.IsNullOrEmpty(tenkh))
        //    //{
        //    //    MessageBox.Show("Vui lòng nhập tên khách hàng.");
        //    //    return;
        //    //}

        //    //if (!nam.Checked && !nu.Checked)
        //    //{
        //    //    MessageBox.Show("Vui lòng chọn giới tính.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //    //    return;
        //    //}

        //    //try
        //    //{
        //    //    string checkKhachHangQuery = $"SELECT COUNT(*) FROM KhachHang WHERE SoDienThoai = N'{so}'";
        //    //    DataTable checkKH = dtBase.ReadData(checkKhachHangQuery);
        //    //    bool kHExists = checkKH.Rows.Count > 0 && Convert.ToInt32(checkKH.Rows[0][0]) > 0;

        //    //    if (!kHExists)
        //    //    {
        //    //        string hokh = "Nguyen";
        //    //        string gioiTinh = nam.Checked ? "Nam" : "Nữ";
        //    //        string insertKhachHangQuery = $"INSERT INTO KhachHang (HoKH, TenKH, SoDienThoai, NgaySinh, Email, NoiSinh, GioiTinh, SoCMND) " +
        //    //                                      $"VALUES (N'{hokh}', N'{tenkh}', N'{so}', NULL, NULL, NULL, N'{gioiTinh}', NULL)";
        //    //        dtBase.ChangeData(insertKhachHangQuery);
        //    //    }

        //    //    string maNV = Program.MaNV;
        //    //    Lấy mã nhân viên hợp lệ(chỉ ví dụ với MaNV = 101, bạn cần thay đổi giá trị này dựa trên mã nhân viên đang đăng nhập)
        //    //    string nhanVienQuery = $"SELECT COUNT(*) FROM NhanVien WHERE MaNV = {maNV}";
        //    //    DataTable nhanVienCheck = dtBase.ReadData(nhanVienQuery);
        //    //    bool nvExists = nhanVienCheck.Rows.Count > 0 && Convert.ToInt32(nhanVienCheck.Rows[0][0]) > 0;

        //    //    if (!nvExists)
        //    //    {
        //    //        MessageBox.Show("Mã nhân viên không hợp lệ. Vui lòng kiểm tra lại.");
        //    //        return;
        //    //    }

        //    //    string checkHoaDonQuery = $"SELECT COUNT(*) FROM HoaDon WHERE MaHoaDon = N'{maHD}'";
        //    //    DataTable dtCheck = dtBase.ReadData(checkHoaDonQuery);
        //    //    bool hoaDonExists = dtCheck.Rows.Count > 0 && Convert.ToInt32(dtCheck.Rows[0][0]) > 0;

        //    //    if (!hoaDonExists)
        //    //    {
        //    //        int makhang = 0;
        //    //        int maban = 0;
        //    //        string dataKhachHang = $"SELECT MaKH FROM KhachHang WHERE SoDienThoai = N'{so}'";
        //    //        DataTable khachhang = dtBase.ReadData(dataKhachHang);
        //    //        if (khachhang.Rows.Count > 0)
        //    //        {
        //    //            makhang = Convert.ToInt32(khachhang.Rows[0]["MaKH"]);
        //    //        }

        //    //        string dataBan = $"SELECT MaBan FROM DanhSachBan WHERE TenBan = N'{tenban}'";
        //    //        DataTable banx = dtBase.ReadData(dataBan);
        //    //        if (banx.Rows.Count > 0)
        //    //        {
        //    //            maban = Convert.ToInt32(banx.Rows[0]["MaBan"]);
        //    //        }

        //    //        string insertHoaDonQuery = $"INSERT INTO HoaDon (MaHoaDon, NgayXuat, MaKhachHang, MaNV, MaBan, MaVoucher, TongTien) " +
        //    //                                   $"VALUES (N'{maHD}', GETDATE(), {makhang}, {maNV}, {maban}, {(MaVoucher != null ? $"N'{MaVoucher}'" : "NULL")}, {0})";
        //    //        dtBase.ChangeData(insertHoaDonQuery);
        //    //    }

        //    //    foreach (DataGridViewRow row in dataChiTietMonAn.Rows)
        //    //    {
        //    //        if (row.IsNewRow) continue;

        //    //        string TenMon = row.Cells["tenMonAn"].Value.ToString().Trim();
        //    //        int soluong = 0;
        //    //        decimal tien = 0;

        //    //        if (!int.TryParse(row.Cells["soLuong"].Value.ToString(), out soluong))
        //    //        {
        //    //            MessageBox.Show("Số lượng không hợp lệ.");
        //    //            return;
        //    //        }

        //    //        if (!decimal.TryParse(row.Cells["thanhTien"].Value.ToString(), out tien))
        //    //        {
        //    //            MessageBox.Show("Thành tiền không hợp lệ.");
        //    //            return;
        //    //        }

        //    //        int mamonan = 0;
        //    //        string datamonan = $"SELECT MaMonAn FROM MonAn WHERE TenMonAn = N'{TenMon}'";
        //    //        DataTable monan = dtBase.ReadData(datamonan);
        //    //        if (monan.Rows.Count > 0)
        //    //        {
        //    //            mamonan = Convert.ToInt32(monan.Rows[0]["MaMonAn"]);
        //    //        }
        //    //        else
        //    //        {
        //    //            MessageBox.Show($"Món ăn '{TenMon}' không tồn tại.");
        //    //            return;
        //    //        }

        //string insertChiTietQuery = $"INSERT INTO ChiTietHoaDon (MaHoaDon, MaMonAn, ThoiGian, GiaTien, SoLuong) " +
        //                            $"VALUES (N'{maHD}', {mamonan}, GETDATE(), {tien}, {soluong})";
        //dtBase.ChangeData(insertChiTietQuery);
            //}

    //    //    decimal tongtienThanhToan = 0;
    //    //    if (!decimal.TryParse(tongTien.Text, out tongtienThanhToan))
    //    //    {
    //    //        MessageBox.Show("Tổng tiền không hợp lệ.");
    //    //        return;
    //    //    }

    //    //    string updateTongTienQuery = $"UPDATE HoaDon SET TongTien = {tongtienThanhToan} WHERE MaHoaDon = N'{maHD}'";
    //    //    dtBase.ChangeData(updateTongTienQuery);

    //    //    if (!string.IsNullOrEmpty(giamGia.Text) && MaVoucher != null)
    //    //    {
    //    //        string updateGiamGia = $"UPDATE Voucher SET SoLuong = SoLuong - 1 WHERE MaVoucher = N'{MaVoucher}'";
    //    //        dtBase.ChangeData(updateGiamGia);
    //    //    }

    //    //    string trangthaiBan = "Đang sử dụng";
    //    //    string updateTrangThaiBan = $"UPDATE DanhSachBan SET TrangThai = N'{trangthaiBan}' WHERE TenBan = N'{tenban}'";
    //    //    dtBase.ChangeData(updateTrangThaiBan);

    //    //    string updateTimeDatBan = $"UPDATE DanhSachBan SET NgayDatBan = GETDATE() WHERE TenBan = N'{tenban}'";
    //    //    dtBase.ChangeData(updateTimeDatBan);

    //    //    DuLieuDaThayDoi?.Invoke(this, EventArgs.Empty);
    //    //    this.Close();
    //    //}
    //    //catch (Exception ex)
    //    //{
    //    //    MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message);
    //    //}
    //}

       private void xuatHoaDon_Click(object sender, EventArgs e)
        {
           
            //luuHoaDon_Click(sender, e);
            //if (dataChiTietMonAn.Rows.Count == 0)
            //{
            //    MessageBox.Show("Không có dữ liệu để in hóa đơn.");
            //    return;
            //}
            using (var workbook = new XLWorkbook())
            {
                // Tạo một worksheet mới
                var worksheet = workbook.Worksheets.Add("HoaDon");

                // Cài đặt tiêu đề hóa đơn
                worksheet.Cell("A1").Value = "HÓA ĐƠN BÁN HÀNG";
                worksheet.Range("A1:G1").Merge().Style
                    .Font.SetBold().Font.FontSize = 16;

                
                worksheet.Cell("A3").Value = "Mã Hóa Đơn:";
                worksheet.Cell("B3").Value = txtmaHoaDon.Text;

                worksheet.Cell("A4").Value = "Ngày Bán:";
                worksheet.Cell("B4").Value = DateTime.Now.ToString("dd/MM/yyyy");

                worksheet.Cell("A5").Value = "Mã Voucher:";
                worksheet.Cell("B5").Value = giamGia.Text;

                worksheet.Cell("A6").Value = "Mã Nhân Viên:";
                worksheet.Cell("B6").Value = txtmaNhanVien.Text;

                worksheet.Cell("A7").Value = "Tên Khách Hàng:";
                worksheet.Cell("B7").Value = TenKhachHang.Text;

                worksheet.Cell("A9").Value = "Số Bàn:";
                worksheet.Cell("B9").Value = tenBan.Text;

            
                
                worksheet.Range("A3:A10").Style.Font.SetBold();
                worksheet.Range("A3:B10").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

               
                worksheet.Cell("A12").Value = "STT";
                worksheet.Cell("B12").Value = "Tên Món Ăn";
                
                worksheet.Cell("C12").Value = "Số Lượng";
                worksheet.Cell("D12").Value = "Giá Tiền";
                worksheet.Cell("E12").Value = "Thành Tiền";

                worksheet.Range("A12:E12").Style.Font.SetBold();
                worksheet.Range("A12:E12").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                worksheet.Range("A12:E12").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

               
                DataTable db = dtBase.ReadData($"SELECT TenMonAn,ma.GiaTien, SoLuong, SoLuong*ma.GiaTien as ThanhTien  FROM ChiTietHoaDon cthd" +
                 $" join MonAn ma on cthd.MaMonAn = ma.MaMonAn" +
                 $" WHERE MaHoaDon = N'{txtmaHoaDon.Text}'");

                int row = 13;
                int stt = 1;
                foreach (DataRow dataRow in db.Rows)
                {
                    worksheet.Cell(row, 1).Value = stt;
                    worksheet.Cell(row, 2).Value = dataRow["TenMonAn"].ToString();
                    
                    worksheet.Cell(row, 3).Value = Convert.ToInt32(dataRow["SoLuong"]);
                    worksheet.Cell(row, 4).Value = Convert.ToDecimal(dataRow["GiaTien"]);
                    worksheet.Cell(row, 5).Value = Convert.ToInt32(dataRow["SoLuong"]) * Convert.ToDecimal(dataRow["GiaTien"]);

                    row++;
                    stt++;
                }

                
                worksheet.Columns("A:F").AdjustToContents();
                worksheet.Range($"A12:F{row - 1}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range($"A12:F{row - 1}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;


                worksheet.Cell($"E{row}").Value = "Tiền Món Ăn:";
                worksheet.Cell($"E{row}").Style.Font.SetBold();
                worksheet.Cell($"F{row}").Value = tienMonAn.Text;
                worksheet.Cell($"F{row}").Style.NumberFormat.Format = "#,##0.00";

                
                worksheet.Cell($"E{row + 1}").Value = "Giảm Giá:";
                worksheet.Cell($"E{row + 1}").Style.Font.SetBold();
                worksheet.Cell($"F{row + 1}").Value = giamGia.Text; 
                worksheet.Cell($"F{row + 1}").Style.NumberFormat.Format = "#,##0.00";

               
                worksheet.Cell($"E{row + 2}").Value = "Tổng Cộng:";
                worksheet.Cell($"E{row + 2}").Style.Font.SetBold();
                worksheet.Cell($"F{row + 2}").Value = tongTien.Text;
                worksheet.Cell($"F{row + 2}").Style.NumberFormat.Format = "#,##0.00";


                worksheet.Column(5).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Column(6).Style.NumberFormat.Format = "#,##0.00";

                
                string filePath = Path.Combine(@"C:\Study\Excel", $"HoaDon_{txtmaHoaDon.Text}.xlsx");
                workbook.SaveAs(filePath);
                
                UserControlDatBanMonAn qlban = new UserControlDatBanMonAn(guna2Panel);
                qlban.Dock = DockStyle.Fill;
                guna2Panel.Controls.Clear();
                guna2Panel.Controls.Add( qlban );
                this.Close();


                MessageBox.Show("Hóa đơn đã được xuất ra file Excel thành công!");
            }



        }

        private void soDienThoai_TextChanged_1(object sender, EventArgs e)
        {
            if (txtsoDienThoai.Text.Length == 10)
            {
                string so = txtsoDienThoai.Text.Trim();


                string query = $"SELECT TenKH, GioiTinh FROM KHachHang WHERE SoDienThoai = {so}";
                DataTable dt = dtBase.ReadData(query);

                if (dt.Rows.Count > 0)
                {

                    TenKhachHang.Text = dt.Rows[0]["TenKH"].ToString();
                    string gender = dt.Rows[0]["GioiTinh"].ToString().Trim();
                    if (gender == "Nam")
                    {
                        bnam.Checked = true;
                        bnu.Checked = false;
                    }
                    else if (gender == "Nữ")
                    {
                        bnu.Checked = true;
                        bnam.Checked = false;
                    }
                    else
                    {
                        bnam.Checked = false;
                        bnu.Checked = false;
                    }

                    TenKhachHang.Enabled = false;
                    bnam.Enabled = false;
                    bnu.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Không có thông tin khách hàng, vui lòng điền đầy đủ.");
                    LoadKhach();
                }
            }
            else
            {
                LoadKhach();
            }
        }

        private void hoadon()
        {
            string maHD = txtmaHoaDon.Text.Trim();
            string so = txtsoDienThoai.Text.Trim();
            string tenkh = TenKhachHang.Text.Trim();
         
            if (string.IsNullOrEmpty(so))
            {
                MessageBox.Show("Vui lòng điền thông tin khách hàng.");
                return;
            }

            if (string.IsNullOrEmpty(tenkh))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.");
                return;
            }

            if (!bnam.Checked && !bnu.Checked)
            {
                MessageBox.Show("Vui lòng chọn giới tính.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {

                if (string.IsNullOrEmpty(so) || string.IsNullOrEmpty(tenkh) || (!bnam.Checked && !bnu.Checked))
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin khách hàng và chọn giới tính.", "Thông báo");
                    return;
                }

               
                string checkKhachHangQuery = $"SELECT COUNT(*) FROM KhachHang WHERE SoDienThoai = '{so}'";
                DataTable checkKH = dtBase.ReadData(checkKhachHangQuery);
                bool kHExists = checkKH.Rows.Count > 0 && Convert.ToInt32(checkKH.Rows[0][0]) > 0;

                if (!kHExists)
                {
                    string hokh = "Nguyen";
                    string gioiTinh = bnam.Checked ? "Nam" : "Nữ";
                    string insertKhachHangQuery = $"INSERT INTO KhachHang (HoKH, TenKH, SoDienThoai, NgaySinh, Email, NoiSinh, GioiTinh, SoCMND) " +
                                                  $"VALUES (N'{hokh}', N'{tenkh}', N'{so}', NULL, NULL, NULL, N'{gioiTinh}', NULL)";
                    dtBase.ChangeData(insertKhachHangQuery);
                }


               
                string getMaKHQuery = $"SELECT MaKH FROM KhachHang WHERE SoDienThoai = N'{so}'";
                DataTable khachhang = dtBase.ReadData(getMaKHQuery);
                int makhang = (khachhang.Rows.Count > 0) ? Convert.ToInt32(khachhang.Rows[0]["MaKH"]) : 0;

               
                
                string checkHoaDonQuery = $"SELECT COUNT(*) FROM HoaDon WHERE MaHoaDon = N'{maHD}'";
                DataTable dtCheck = dtBase.ReadData(checkHoaDonQuery);
                bool hoaDonExists = dtCheck.Rows.Count > 0 && Convert.ToInt32(dtCheck.Rows[0][0]) > 0;

                decimal tongtienThanhToan;
                if (!decimal.TryParse(tongTien.Text, out tongtienThanhToan))
                {
                    MessageBox.Show("Tổng tiền không hợp lệ.", "Thông báo");
                    return;
                }
                string maNV = Program.MaNV;
                string updateHoaDonQuery = $"UPDATE HoaDon " +
                            $"SET NgayXuat = GETDATE(), " +
                            $"    MaKhachHang = {(makhang > 0 ? makhang.ToString() : "NULL")}, " +
                            $"    MaNV = {maNV} " +
                            $"WHERE MaHoaDon = N'{maHD}'";

                dtBase.ChangeData(updateHoaDonQuery);

                string trangthaiBan = "Trong";
                string updateTrangThaiBan = $"UPDATE DanhSachBan SET TrangThai = N'{trangthaiBan}' WHERE TenBan = N'{tenBan.Text}'";
                dtBase.ChangeData(updateTrangThaiBan);
                xuatHoaDon.Enabled = true;
                if (!string.IsNullOrEmpty(giamGia.Text) && MaVoucher != null)
                {
                    string updateGiamGiaQuery = $"UPDATE Voucher SET SoLuong = SoLuong - 1 WHERE MaVoucher = N'{MaVoucher}'";
                    dtBase.ChangeData(updateGiamGiaQuery);
                }
                MessageBox.Show("Lưu hóa đơn thành công.", "Thông báo");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Thông báo lỗi");
            }

        }
        private void TienThanhToan()
        {
            try
            {

                DataTable db = dtBase.ReadData($"SELECT SUM(SoLuong * ma.GiaTien) AS ThanhTien " +
                                               $"FROM ChiTietHoaDon cthd " +
                                               $"JOIN MonAn ma ON cthd.MaMonAn = ma.MaMonAn " +
                                               $"WHERE MaHoaDon = N'{txtmaHoaDon.Text}'");


                if (db.Rows.Count == 0 || db.Rows[0]["ThanhTien"] == DBNull.Value)
                {
                    tongTien.Text = "0";
                    MessageBox.Show("Không có món ăn nào trong hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }


                decimal tienAn = Convert.ToDecimal(db.Rows[0]["ThanhTien"]);


                string tienAnSql = tienAn.ToString(CultureInfo.InvariantCulture);

                DataTable giamgia = dtBase.ReadData($"SELECT GiamGia, MaVoucher " +
                                                    $"FROM Voucher " +
                                                    $"WHERE {tienAnSql} >= MucApDung " +
                                                    $"AND GETDATE() BETWEEN NgayApDung AND NgayKeThuc " +
                                                    $"AND SoLuong > 0");



                decimal thanhToan = tienAn;
                if (giamgia.Rows.Count > 0 && giamgia.Rows[0]["GiamGia"] != DBNull.Value)
                {
                    int giamGiaTien = Convert.ToInt32(giamgia.Rows[0]["GiamGia"]);
                    thanhToan = tienAn * (1 - (giamGiaTien / 100m));
                }


                tongTien.Text = thanhToan.ToString("N0");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tính tiền thanh toán: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      

        private void luuHoaDon_Click(object sender, EventArgs e)
        {
            hoadon();
            
        }
    }
}
