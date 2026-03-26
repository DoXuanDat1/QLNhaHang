using QLNhaHang.QuanLyKho.Model;
using Guna.UI2.WinForms;
using QLNhaHang.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace QLNhaHang.QuanLyKho.FormThongTinVaNhapLieu
{
    public partial class ChiTietHoaDonNhap : UserControl
    {
        private string maHoaDon;
        private int maNV;
        private string tenNV;
        private Guna2Panel panel;
        Classes.Database dtBase = new Classes.Database();

        public ChiTietHoaDonNhap(string MaHD,Guna2Panel panel, int manv, string tennv)
        {
            InitializeComponent();
            this.maHoaDon = MaHD;
            this.panel = panel;
            this.maNV = manv;
            this.tenNV = tennv;
            LoadDataAsync();
            

        }
        private async Task LoadDataAsync()
        {
            try
            {
            
                System.Data.DataTable ThongTinHoaDon = await Task.Run(() =>
                    dtBase.ReadData($"select MaChiTietHDNhap, ChiTietHDNhap.MaNguyenLieu, NguyenLieu.TenNL, SoLuong, DonGia, NguyenLieu.DonViTinh, NguyenLieu.HanSuDung from ChiTietHDNhap join NguyenLieu on NguyenLieu.MaNguyenLieu = ChiTietHDNhap.MaNguyenLieu where MaHoaDon = {maHoaDon}")
                );
                System.Data.DataTable TongTinHang = await Task.Run(() =>
                dtBase.ReadData($@"
    SELECT HoaDonNhap.MaHoaDon, 
           HoaDonNhap.NgayNhap, 
           HoaDonNhap.MaNhaCungCap, 
           NhaCungCap.TenNhaCungCap, 
           NhaCungCap.SoDienThoai, 
           NhanVien.MaNV, 
           NhanVien.HoVaTen, 
           SUM(ChiTietHDNhap.DonGia * ChiTietHDNhap.SoLuong) AS TongTien 
    FROM HoaDonNhap 
    JOIN ChiTietHDNhap ON HoaDonNhap.MaHoaDon = ChiTietHDNhap.MaHoaDon 
    JOIN NhanVien ON HoaDonNhap.MaNV = NhanVien.MaNV 
    JOIN NhaCungCap ON HoaDonNhap.MaNhaCungCap = NhaCungCap.MaNhaCungCap 
    WHERE HoaDonNhap.MaHoaDon = {maHoaDon} 
    GROUP BY HoaDonNhap.MaHoaDon, 
             HoaDonNhap.NgayNhap, 
             HoaDonNhap.MaNhaCungCap, 
             NhaCungCap.TenNhaCungCap, 
             NhaCungCap.SoDienThoai, 
             NhanVien.MaNV, 
             NhanVien.HoVaTen"));

                if (TongTinHang.Rows.Count > 0)
                {
                    var row = TongTinHang.Rows[0];
                    lbMaHD.Text = row["MaHoaDon"].ToString();
                    lbNgayNhap.Text = DateTime.TryParse(row["NgayNhap"].ToString(), out DateTime NgayNhap)
                                ? NgayNhap.ToString("dd/MM/yyyy")
                                : string.Empty;
                    lbMaNcc.Text = row["MaNhaCungCap"].ToString();
                    lbTenNcc.Text = row["TenNhaCungCap"].ToString().Trim();
                    lbSDT.Text = row["SoDienThoai"].ToString();
                    lbMaNv.Text = row["MaNV"].ToString();
                    lbTenNv.Text = row["HoVaTen"].ToString().Trim();
                    lbTongTien.Text = row["TongTien"].ToString();
                }

                if (ThongTinHoaDon.Rows.Count > 0)
                {
                    dataHang.DataSource = ThongTinHoaDon;

                    dataHang.Columns["MaChiTietHDNhap"].HeaderText = "Mã Chi Tiết Hóa Đơn";
                    dataHang.Columns["MaNguyenLieu"].HeaderText = "Mã Nguyên Liệu";
                    dataHang.Columns["TenNL"].HeaderText = "Tên Nguyên Liệu";
                    dataHang.Columns["SoLuong"].HeaderText = "Số Lượng";
                    dataHang.Columns["DonGia"].HeaderText = "Đơn Giá";
                    dataHang.Columns["DonViTinh"].HeaderText = "Đơn Vị Tính";
                    dataHang.Columns["HanSuDung"].HeaderText = "Hạn Sử Dụng";

                    dataHang.ColumnHeadersHeight = 30; 

                    dataHang.RowTemplate.Height = 25; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching data: " + ex.Message);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            QLNhapKho_UI qLNhapKho_UI = new QLNhapKho_UI(maNV,tenNV,panel);
            qLNhapKho_UI.Dock = DockStyle.Fill;
            panel.Controls.Clear();
            panel.Controls.Add(qLNhapKho_UI);
        }
    }
}
