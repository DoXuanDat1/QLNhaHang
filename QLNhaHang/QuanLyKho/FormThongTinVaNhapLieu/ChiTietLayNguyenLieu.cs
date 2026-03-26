using QLNhaHang.QuanLyKho.Model;
using Guna.UI2.WinForms;
using QLNhaHang.Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLNhaHang.QuanLyKho
{
    public partial class ChiTietLayNguyenLieu : UserControl
    {
        private string maNguyenLieu;
        private string maNhanVien;
        private string id;
        Guna2Panel mainPanel;
        DataTable dataTable;
        Classes.Database dtBase = new Classes.Database();

        public ChiTietLayNguyenLieu(string MaNguyenLieu,string MaNhanVien,string id,Guna2Panel mainPanel)
        {
            InitializeComponent();
            this.maNguyenLieu = MaNguyenLieu;
            this.maNhanVien = MaNhanVien;
            this.mainPanel = mainPanel;
            this.id = id;
        }
        private async void ChiTietLayNguyenLieu_Load(object sender, EventArgs e)
        {
            await LayDuLieuAsync();

        }

        private async Task LayDuLieuAsync()
        {
            dataTable = dtBase.ReadData($@"
            SELECT NhanVien.MaNV, NhanVien.HoVaTen, ChucVu.TenChucVu, NhanVien.SoDienThoai, 
                   NhanVien.DiaChiThuongTru, NguyenLieuLichSu.MaNguyenLieu, 
                   NguyenLieuLichSu.TenNL, NguyenLieuLichSu.SoLuongTru, NguyenLieuLichSu.DonViTinh, 
                   NguyenLieuLichSu.NgayLay, HoaDonNhap.NgayNhap, ChiTietHDNhap.DonGia, 
                   NhaCungCap.TenNhaCungCap, NhaCungCap.SoDienThoai 
            FROM NguyenLieuLichSu 
            JOIN NhanVien ON NguyenLieuLichSu.MaNV = NhanVien.MaNV 
            JOIN NguyenLieu ON NguyenLieuLichSu.MaNguyenLieu = NguyenLieu.MaNguyenLieu 
            JOIN ChiTietHDNhap ON NguyenLieuLichSu.MaNguyenLieu = ChiTietHDNhap.MaNguyenLieu 
            JOIN HoaDonNhap ON ChiTietHDNhap.MaHoaDon = HoaDonNhap.MaHoaDon 
            JOIN NhaCungCap ON HoaDonNhap.MaNhaCungCap = NhaCungCap.MaNhaCungCap 
             join ChucVu on NhanVien.MaChucVu = ChucVu.MaChucVu
            WHERE NhanVien.MaNV = {maNhanVien} AND NguyenLieuLichSu.MaNguyenLieu = {maNguyenLieu} and NguyenLieuLichSu.ID = {id}
           ");
            HienThiDuLieu();
        }

        private void HienThiDuLieu()
        {
           
            if (dataTable.Rows.Count > 0)
            {
                DataRow row = dataTable.Rows[0];

                lbMaNV.Text = row["MaNV"].ToString().Trim();
                lbHoTen.Text = row["HoVaTen"].ToString().Trim();
                lbChucVu.Text = row["TenChucVu"].ToString().Trim();
                lbSDTNV.Text = row["SoDienThoai"].ToString().Trim();
                lbDiaChi.Text = row["DiaChiThuongTru"].ToString().Trim();
                lbMaNL.Text = row["MaNguyenLieu"].ToString().Trim();
                lbTenNl.Text = row["TenNL"].ToString().Trim();
                lbSLLay.Text = row["SoLuongTru"].ToString().Trim();
                lbDonViTinh.Text = row["DonViTinh"].ToString().Trim();
                lbNgayLay.Text = DateTime.TryParse(row["NgayLay"].ToString().Trim(), out DateTime ngayLay)
                    ? ngayLay.ToString("dd/MM/yyyy")
                    : string.Empty;
                lbNgayNhap.Text = DateTime.TryParse(row["NgayNhap"].ToString().Trim(), out DateTime ngayNhap)
                    ? ngayNhap.ToString("dd/MM/yyyy")
                    : string.Empty;
                lbDonGiaNhap.Text = row["DonGia"].ToString().Trim();
                lbNhaCC.Text = row["TenNhaCungCap"].ToString().Trim();
                lbSDTNCC.Text = row["SoDienThoai"].ToString().Trim();
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            QLXuatKho_UI qLXuatKho_UI = new QLXuatKho_UI(mainPanel);
            qLXuatKho_UI.Dock = DockStyle.Fill;
            mainPanel.Controls.Clear();
            mainPanel.Controls.Add(qLXuatKho_UI);
        }
    }

}
