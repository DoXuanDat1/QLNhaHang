using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Math;

namespace QLNhaHang.ThongKeHoaDon
{
    public partial class ChiTietHoaDon : Form
    {
        Classes.Database dtbase = new Classes.Database();
        string tenBan;
        string maHoaDon;
        string tongTien;
        public ChiTietHoaDon(string maHoaDon, string tenBan, string tongTien,DateTime ngayXuat)
        {
            InitializeComponent();
            this.maHoaDon = maHoaDon;
            this.tenBan = tenBan;
            lbThoiGian.Text = ngayXuat.ToString("dd/MM/yyyy");
            this.tongTien = tongTien;
            DataTable dt = dtbase.ReadData($"select hd.MaNV,TenKH,MaVoucher,nv.HovaTen from HoaDon hd " +
                $"join KhachHang kh " +
                $"on hd.MaKhachHang = kh.MaKH " +
                $"join NhanVien nv on nv.MaNV = hd.MaNV " +
                $"where MaHoaDon = '{maHoaDon}'");
            string maNhanVien = dt.Rows[0]["MaNV"].ToString();
            string tenKh = dt.Rows[0]["TenKh"].ToString();
            string voucher = dt.Rows[0]["MaVoucher"].ToString();
            string tennv = dt.Rows[0]["HovaTen"].ToString();
            txtMaNhaVien.Text = maNhanVien;
            txtTenKhachHang.Text = tenKh;
            txtvoucher.Text = voucher;
            txttennv.Text = tennv;
            dgvChiTietHoaDon.ReadOnly = true;
            dgvChiTietHoaDon.AllowUserToAddRows = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }
        private void ChiTietHoaDon_Load(object sender, EventArgs e)
        {
            txtMaHoaDon.Text = maHoaDon.ToString();
            lbSoBan.Text = tenBan;
            lbTongTien.Text = tongTien.ToString();
            HienThiHoaDon();
        }

        private void HienThiHoaDon()
        {
            DataTable ban = dtbase.ReadData($@"
        SELECT ma.TenMonAn, cthd.SoLuong, ma.GiaTien, cthd.GiaTien AS ThanhTien
        FROM ChiTietHoaDon cthd
        JOIN HoaDon hd ON cthd.MaHoaDon = hd.MaHoaDon
        JOIN DanhSachBan dsb ON hd.MaBan = dsb.MaBan
        JOIN MonAn ma ON cthd.MaMonAn = ma.MaMonAn
        WHERE cthd.MaHoaDon = N'{maHoaDon}'");

            dgvChiTietHoaDon.DataSource = ban;
            dgvChiTietHoaDon.Columns["TenMonAn"].HeaderText = "Tên Món Ăn";
            dgvChiTietHoaDon.Columns["SoLuong"].HeaderText = "Số Lượng";
            dgvChiTietHoaDon.Columns["GiaTien"].HeaderText = "Giá Tiền";
            dgvChiTietHoaDon.Columns["ThanhTien"].HeaderText = "Thành Tiền";
        }


        private void btnIn_Click(object sender, EventArgs e)
        {
            // Tạo một workbook mới
            using (var workbook = new XLWorkbook())
            {
                // Tạo một worksheet mới
                var worksheet = workbook.Worksheets.Add("HoaDon");

                // Cài đặt tiêu đề hóa đơn
                worksheet.Cell("A1").Value = "HÓA ĐƠN BÁN HÀNG";
                worksheet.Range("A1:G1").Merge().Style
                    .Font.SetBold().Font.FontSize = 16;

                // Thông tin hóa đơn
                worksheet.Cell("A3").Value = "Mã Hóa Đơn:";
                worksheet.Cell("B3").Value = txtMaHoaDon.Text;

                worksheet.Cell("A4").Value = "Ngày Bán:";
                worksheet.Cell("B4").Value = lbThoiGian.Text;

                worksheet.Cell("A5").Value = "Mã Voucher:";
                worksheet.Cell("B5").Value = txtvoucher.Text;

                worksheet.Cell("A6").Value = "Mã Nhân Viên:";
                worksheet.Cell("B6").Value = txtMaNhaVien.Text;

                worksheet.Cell("A7").Value = "Tên Nhân Viên:";
                worksheet.Cell("B7").Value = txttennv.Text;

                worksheet.Cell("A8").Value = "Tên Khách Hàng:";
                worksheet.Cell("B8").Value = txtTenKhachHang.Text;

                worksheet.Cell("A9").Value = "Số Bàn:";
                worksheet.Cell("B9").Value = lbSoBan.Text;

                worksheet.Cell("A10").Value = "Tổng Tiền:";
                worksheet.Cell("B10").Value = lbTongTien.Text;

                // Định dạng các cột thông tin
                worksheet.Range("A3:A10").Style.Font.SetBold();
                worksheet.Range("A3:B10").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

                // Tiêu đề bảng chi tiết hóa đơn
                worksheet.Cell("A12").Value = "STT";
                worksheet.Cell("B12").Value = "Mã Món Ăn";
                worksheet.Cell("C12").Value = "Tên Món Ăn";
                worksheet.Cell("D12").Value = "Số Lượng";
                worksheet.Cell("E12").Value = "Giá Tiền";
                worksheet.Cell("F12").Value = "Thành Tiền";

                worksheet.Range("A12:F12").Style.Font.SetBold();
                worksheet.Range("A12:F12").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                worksheet.Range("A12:F12").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                // Lấy dữ liệu từ bảng ChiTietHoaDon
                string maHoaDon = txtMaHoaDon.Text;
                DataTable ban = dtbase.ReadData($"SELECT dsb.TenBan, cthd.GiaTien, SoLuong, cthd.MaMonAn, TenMonAn " +
                    $"FROM ChiTietHoaDon cthd " +
                    $"JOIN MonAn ma ON ma.MaMonAn = cthd.MaMonAn " +
                    $"JOIN HoaDon hd ON cthd.MaHoaDon = hd.MaHoaDon " +
                    $"JOIN DanhSachBan dsb ON hd.MaBan = dsb.MaBan " +
                    $"WHERE hd.MaHoaDon = '{maHoaDon}'");

                int row = 13;
                int stt = 1;
                foreach (DataRow dataRow in ban.Rows)
                {
                    worksheet.Cell(row, 1).Value = stt;
                    worksheet.Cell(row, 2).Value = dataRow["MaMonAn"].ToString();
                    worksheet.Cell(row, 3).Value = dataRow["TenMonAn"].ToString();
                    worksheet.Cell(row, 4).Value = Convert.ToInt32(dataRow["SoLuong"]);
                    worksheet.Cell(row, 5).Value = Convert.ToDecimal(dataRow["GiaTien"]);
                    worksheet.Cell(row, 6).Value = Convert.ToInt32(dataRow["SoLuong"]) * Convert.ToDecimal(dataRow["GiaTien"]);

                    row++;
                    stt++;
                }

                // Định dạng cột và bảng
                worksheet.Columns("A:F").AdjustToContents();
                worksheet.Range($"A12:F{row - 1}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range($"A12:F{row - 1}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                // Tổng cộng
                worksheet.Cell($"E{row}").Value = "Tổng Cộng:";
                worksheet.Cell($"E{row}").Style.Font.SetBold();
                worksheet.Cell($"F{row}").Value = lbTongTien.Text;
                worksheet.Cell($"F{row}").Style.NumberFormat.Format = "#,##0.00";

                // Định dạng cột giá tiền và thành tiền
                worksheet.Column(5).Style.NumberFormat.Format = "#,##0.00";
                worksheet.Column(6).Style.NumberFormat.Format = "#,##0.00";

                // Lưu file Excel
                string filePath = Path.Combine(@"C:\Study\Excel", $"HoaDon_{txtMaHoaDon.Text}.xlsx");
                workbook.SaveAs(filePath);

                MessageBox.Show("Hóa đơn đã được xuất ra file Excel thành công!");
            }
        }

        private void lbSoBan_Click(object sender, EventArgs e)
        {

        }
    }
}
