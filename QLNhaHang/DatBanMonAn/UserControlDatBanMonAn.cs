using QLNhaHang.KhachHang;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Globalization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using QLNhaHang.QuanLyKho.Model;

namespace QLNhaHang.DatBanMonAn
{
    public partial class UserControlDatBanMonAn : UserControl
    {
        public event Action BillSaved;
        private Classes.Database dtBase = new Classes.Database();
        private DataTable tableList;
        private System.Windows.Forms.Button selectedButton = null;
        private int currentPage = 0;
        private int tablesPerPage = 0;
        private int buttonWidth;
        private int buttonHeight;
        private Dictionary<string, System.Windows.Forms.Button> buttonDictionary = new Dictionary<string, System.Windows.Forms.Button>();
        string maHD;
        private string mahd = string.Empty; 
        private System.Windows.Forms.Panel guna2Panel;
        public UserControlDatBanMonAn(System.Windows.Forms.Panel mainPanel)
        {
            InitializeComponent();
            ReloadBan();
            LoadTableList();
            updateBtnTable();         
            prevButton.Enabled = false;
            flowLayoutPanel1.Resize += FlowLayoutPanel1_Resize;
            LoadThucDon();
            LoadBan();
            dataMonAn.ColumnHeadersHeight = 40;
            dataMonAn.RowTemplate.Height = 40;
            TongTien();
            DanhSachBan();
            this.guna2Panel = mainPanel;
        }
        public void ReloadBan()
        {
            string updateBan = "UPDATE DanhSachBan SET ngaydatban = null, TrangThai = 'Trong' WHERE NgayDatBan < CAST(GETDATE() AS DATE) AND TrangThai = N'Đang sử dụng';";

            try
            {
                if (dtBase != null)
                {
                    dtBase.ChangeData(updateBan);
                   
                }
                else
                {
                    MessageBox.Show("Lỗi: Đối tượng dtBase chưa được khởi tạo.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
        }
        public void ReloadData()
        {
            LoadTableList();
            updateBtnTable();
            DanhSachBan();
            prevButton.Enabled = false;
            flowLayoutPanel1.Resize += FlowLayoutPanel1_Resize;
            LoadThucDon();
            LoadBan();
            dataMonAn.ColumnHeadersHeight = 40;
            dataMonAn.RowTemplate.Height = 40;
            TongTien();
            dataMonAn.Rows.Clear();
            ban.Text = string.Empty;
            tongTien.Text = string.Empty;
        }
        private void LoadTableList()
        {
            try
            {
                string query = "SELECT tenban, trangthai FROM danhsachban";
                tableList = dtBase.ReadData(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
        }

        private void updateBtnTable()
        {
            if (flowLayoutPanel1.Width <= 0 || flowLayoutPanel1.Height <= 0 || tableList == null || tableList.Rows.Count == 0) return;

           
            int columns = flowLayoutPanel1.Width / 100;  
            int rows = flowLayoutPanel1.Height / 100;    
            tablesPerPage = columns * rows;
            buttonWidth = flowLayoutPanel1.Width / columns - 10; 
            buttonHeight = flowLayoutPanel1.Height / rows - 10;
        }

     

       

        private void FlowLayoutPanel1_Resize(object sender, EventArgs e)
        {
            updateBtnTable();
            DanhSachBan();
        }

        private void prevButton_Click(object sender, EventArgs e)
        {
            if (currentPage > 0)
            {
                currentPage--;
                DanhSachBan();
            }
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            if ((currentPage + 1) * tablesPerPage < tableList.Rows.Count)
            {
                prevButton.Enabled = true;
                currentPage++;
                DanhSachBan();
            }
        }
        private void updateBtn()
        {
           
            prevButton.Enabled = currentPage > 0;

           
            nextButton.Enabled = (currentPage + 1) * tablesPerPage < tableList.Rows.Count;
        }



        private void LoadThucDon()
        {
            try
            {
               
                string query = "SELECT TenDanhMuc FROM DanhMuc Where MaDanhMuc !=1 and MaDanhMuc !=2";
                DataTable thucDonList = dtBase.ReadData(query);
                thucDon.Items.Clear();

              
                foreach (DataRow row in thucDonList.Rows)
                {
                    thucDon.Items.Add(row["TenDanhMuc"].ToString());
                }

               
                if (thucDon.Items.Count > 0)
                {
                    thucDon.SelectedIndex = 0;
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
               
                string query = $"SELECT TenMonAn FROM MonAn join DanhMuc on MonAn.MaDanhMuc = DanhMuc.MaDanhMuc WHERE DanhMuc.TenDanhMuc =  N'{tenDanhMuc}'";
                DataTable monAnList = dtBase.ReadData(query);

                
                monAn.Items.Clear();

              
                foreach (DataRow row in monAnList.Rows)
                {
                    monAn.Items.Add(row["TenMonAn"].ToString());
                }

              
                if (monAn.Items.Count > 0)
                {
                    monAn.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra khi tải món ăn: " + ex.Message);
            }
        }

        private void thucDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDanhMuc = thucDon.SelectedItem.ToString();
            LoadMonAn(selectedDanhMuc);
        }

        private void monAn_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedMonAn = monAn.SelectedItem.ToString();
            LoadAnhMonAn(selectedMonAn);
        }

        private void LoadAnhMonAn(string tenMonAn)
        {
                string query = $"SELECT Anh FROM MonAn WHERE TenMonAn =  N'{tenMonAn}'";
                DataTable Anh = dtBase.ReadData(query);
            if (Anh.Rows.Count > 0)
            {
                string monAn = Anh.Rows[0]["Anh"].ToString();
                anhMonAn.Image = System.Drawing.Image.FromFile(Application.StartupPath + "\\ImageMenu\\" + monAn);

            }
        }

        //private void ban_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    string selectedBan = ban.SelectedItem.ToString();

        //    if (!string.IsNullOrEmpty(selectedBan) && buttonDictionary.ContainsKey(selectedBan))
        //    {
               
        //        if (selectedButton != null)
        //        {
        //            selectedButton.BackColor = selectedButton.Tag.ToString() == "Trong" ? Color.Green : Color.Red;
        //        }

             
        //        selectedButton = buttonDictionary[selectedBan];
        //        selectedButton.BackColor = Color.Blue;
        //    }
        //}
        
        private void LoadBan()
        {
            ban.Items.Clear();
            string query = $"select TenBan from DanhSachBan where TrangThai = N'Trong'";
            DataTable DSBan = dtBase.ReadData(query);
            if (DSBan.Rows.Count > 0)
            {

                foreach (DataRow row in DSBan.Rows)
                {
                    string tenBan = row["TenBan"].ToString();
                    ban.Items.Add(tenBan);
                }
            }
        }

        private void chuyenBan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ban.Text))
            {
                MessageBox.Show("Vui lòng chọn bàn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;  
            }
            string selectedBan = ban.SelectedItem.ToString();

            if (!string.IsNullOrEmpty(selectedBan) && buttonDictionary.ContainsKey(selectedBan))
            {

                if (selectedButton != null)
                {
                    selectedButton.BackColor = selectedButton.Tag.ToString() == "Trong" ? Color.Green : Color.Red;
                }
                selectedButton = buttonDictionary[selectedBan];
                selectedButton.BackColor = Color.Blue;
            }
        }

        private void themMonAn_Click(object sender, EventArgs e)
        {
            string TenMonAn = monAn.SelectedItem.ToString();
            int soluongMon = (int)soLuong.Value;
            string query = $"SELECT GiaTien FROM MonAn WHERE TenMonAn =  N'{TenMonAn}'";

            DataTable bangMon = dtBase.ReadData(query);
                

            if (bangMon.Rows.Count > 0)
            {
                decimal donGia = Convert.ToDecimal(bangMon.Rows[0]["GiaTien"]);
                bool daTonTai = false;

               
                foreach (DataGridViewRow row in dataMonAn.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == TenMonAn)
                    {
                       
                        int soLuongHienTai = Convert.ToInt32(row.Cells[1].Value);
                        int soLuongMoi = soLuongHienTai + soluongMon;
                        row.Cells[1].Value = soLuongMoi;  
                        row.Cells[3].Value = donGia * soLuongMoi;
                        daTonTai = true;
                        break;
                    }
                }

                
                if (!daTonTai)
                {
                    decimal thanhTien = donGia * soluongMon;
                    dataMonAn.Rows.Add(TenMonAn, soluongMon, donGia, thanhTien);
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy giá tiền của món ăn này.");
            }
            TongTien();

        }
        private void TongTien()
        {
            decimal tongtien = 0;

            foreach (DataGridViewRow row in dataMonAn.Rows)
            {
                
                if (row.Cells["thanhTien"].Value != null && row.Cells["thanhTien"].Value != DBNull.Value)
                {
                    decimal giaTri;
                    if (decimal.TryParse(row.Cells["thanhTien"].Value.ToString(), out giaTri))
                    {
                        tongtien += giaTri;
                    }
                }
            }

          
            tongTien.Text =tongtien.ToString(); 
        }

        private void dataMonAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataMonAn.Rows.Count && !dataMonAn.Rows[e.RowIndex].IsNewRow)
            {              
                string tenMonAn = dataMonAn.Rows[e.RowIndex].Cells["TenMonAn"].Value?.ToString();

                if (!string.IsNullOrEmpty(tenMonAn))
                {
                    DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa {tenMonAn}?", "Xác nhận xóa", MessageBoxButtons.YesNo);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            dataMonAn.Rows.RemoveAt(e.RowIndex);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Không thể xác định tên món ăn.");
                }
            }
            TongTien();
        }

        private void thanhToan_Click(object sender, EventArgs e)
        {
            string hoadon = SinhMa("HDB");
            string nhanvien = "123";
            string tenBan = ban.Text.Trim();
            string tien = tongTien.Text.Trim();
            if (string.IsNullOrEmpty(tenBan))
            {
                MessageBox.Show("Bàn hiện tại đang trống, vui lòng chọn bàn trước khi thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (tien == "0" || string.IsNullOrEmpty(tien))
            {
                MessageBox.Show("Tổng tiền bằng 0, không thể thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<DataGridViewRow> data = new List<DataGridViewRow>();
            foreach (DataGridViewRow row in dataMonAn.Rows)
            {
                if (!row.IsNewRow)
                {
                    data.Add(row);
                }
            }

        }


        private string SinhMa(string tmp)
        {
            Random rand = new Random();
            string id;
            bool exists;
            do
            {
                string date = DateTime.Now.ToString("ddMMyyyy");
                id = $"{tmp}_{date}{rand.Next(1, 1000):D3}";
                DataTable dtExists = dtBase.ReadData($"SELECT COUNT(*) FROM HoaDon WHERE MaHoaDon = '{id}'");
                exists = dtExists.Rows[0][0].ToString() != "0";
            } while (exists);

            return id;
        }



        private void btnLuuBan_Click(object sender, EventArgs e)
        {
            maHD = SinhMa("HDB");
            mahd = maHD;

            string tenban = ban.Text.Trim();
            string maKH = txtMaKH.Text.Trim();
            string maVoucher = txtVoucher.Text.Trim();
            string maNV = Program.MaNV;

            // 🔹 Kiểm tra dữ liệu
            if (string.IsNullOrEmpty(maKH))
            {
                MessageBox.Show("Vui lòng nhập Mã Khách Hàng trước khi lưu hóa đơn.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaKH.Focus();
                return;
            }

            // 🔹 Kiểm tra khách hàng tồn tại
            DataTable checkKH = dtBase.ReadData($"SELECT COUNT(*) FROM KhachHang WHERE MaKH = {maKH}");
            if (checkKH.Rows[0][0].ToString() == "0")
            {
                MessageBox.Show($"Mã khách hàng {maKH} không tồn tại trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dataMonAn.Rows.Count == 0 || (dataMonAn.Rows.Count == 1 && dataMonAn.Rows[0].IsNewRow))
            {
                MessageBox.Show("Chưa có món ăn nào trong hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(tenban))
            {
                MessageBox.Show("Vui lòng chọn bàn trước khi lưu hóa đơn.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 🔹 Lấy mã bàn
                int maban = 0;
                DataTable banx = dtBase.ReadData($"SELECT MaBan FROM DanhSachBan WHERE TenBan = N'{tenban}'");
                if (banx.Rows.Count > 0)
                    maban = Convert.ToInt32(banx.Rows[0]["MaBan"]);

                // 🔹 Xử lý giá trị Voucher
                string maVoucherValue = string.IsNullOrEmpty(maVoucher) ? "NULL" : $"N'{maVoucher.Replace("'", "''")}'";

                // 🔹 Tạo hóa đơn mới (TongTien = 0 tạm thời)
                string insertHoaDonQuery = $@"
            INSERT INTO HoaDon (MaHoaDon, NgayXuat, MaKhachHang, MaNV, MaBan, MaVoucher, TongTien)
            VALUES (N'{mahd}', GETDATE(), {maKH}, {maNV}, {maban}, {maVoucherValue}, 0)";
                dtBase.ChangeData(insertHoaDonQuery);

                // 🔹 Thêm chi tiết hóa đơn + tính tổng tiền
                decimal tongTienHD = 0;
                foreach (DataGridViewRow row in dataMonAn.Rows)
                {
                    if (row.IsNewRow) continue;

                    string TenMon = row.Cells["tenMonAn"].Value.ToString().Trim();
                    int soLuong = Convert.ToInt32(row.Cells["soLuongMon"].Value);
                    decimal donGia = Convert.ToDecimal(row.Cells["donGia"].Value);
                    decimal thanhTien = donGia * soLuong;
                    tongTienHD += thanhTien;

                    // 🔹 Lấy mã món ăn
                    DataTable monan = dtBase.ReadData($"SELECT MaMonAn FROM MonAn WHERE TenMonAn = N'{TenMon.Replace("'", "''")}'");
                    if (monan.Rows.Count == 0)
                    {
                        MessageBox.Show($"Không tìm thấy món ăn '{TenMon}' trong CSDL!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    int maMonAn = Convert.ToInt32(monan.Rows[0]["MaMonAn"]);

                    // 🔹 Chèn chi tiết hóa đơn
                    string insertChiTietQuery = $@"
                INSERT INTO ChiTietHoaDon (MaHoaDon, MaMonAn, ThoiGian, GiaTien, SoLuong)
                VALUES (N'{mahd}', {maMonAn}, GETDATE(), {donGia.ToString(System.Globalization.CultureInfo.InvariantCulture)}, {soLuong})";
                    dtBase.ChangeData(insertChiTietQuery);
                }

                // 🔹 Cập nhật tổng tiền thực tế
                string updateTongTienQuery = $"UPDATE HoaDon SET TongTien = {tongTienHD.ToString(System.Globalization.CultureInfo.InvariantCulture)} WHERE MaHoaDon = N'{mahd}'";
                dtBase.ChangeData(updateTongTienQuery);

                // 🔹 Cập nhật trạng thái bàn
                string updateTrangThaiBan = $@"
            UPDATE DanhSachBan 
            SET TrangThai = N'Đang sử dụng', NgayDatBan = GETDATE() 
            WHERE TenBan = N'{tenban}'";
                dtBase.ChangeData(updateTrangThaiBan);

                MessageBox.Show($"✅ Đã lưu hóa đơn {mahd}\nTổng tiền: {tongTienHD:N0} VNĐ", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 🔹 Refresh lại giao diện
                UserControlDatBanMonAn qlban = new UserControlDatBanMonAn(guna2Panel);
                qlban.Dock = DockStyle.Fill;
                guna2Panel.Controls.Clear();
                guna2Panel.Controls.Add(qlban);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void DanhSachBan()
        {
            flowLayoutPanel1.Controls.Clear();

            if (tableList == null || tableList.Rows.Count == 0)
                return;

            int start = currentPage * tablesPerPage;
            int end = Math.Min(start + tablesPerPage, tableList.Rows.Count);

            for (int i = start; i < end; i++)
            {
                string tenBan = tableList.Rows[i]["tenban"].ToString();
                string trangThai = tableList.Rows[i]["trangthai"].ToString();

                System.Windows.Forms.Button tableButton = new System.Windows.Forms.Button
                {
                    Text = tenBan + "\n\n" + (trangThai == "Trong" ? "Trống" : "Đã đặt"),
                    Size = new Size(buttonWidth, buttonHeight),
                    Font = new Font("Arial", 12, FontStyle.Bold),
                    BackColor = trangThai == "Trong" ? Color.Green : Color.Red,
                    ForeColor = Color.White,
                    Margin = new Padding(5),
                    Tag = trangThai ?? "Unknown"
                };

                buttonDictionary[tenBan] = tableButton;
                tableButton.Click += (sender, e) =>
                {
                    if (tableButton.Tag.ToString() == "Trong")
                    {

                        if (selectedButton != null && selectedButton != tableButton)
                        {
                            selectedButton.BackColor = selectedButton.Tag.ToString() == "Trong" ? Color.Green : Color.Red;
                        }


                        tableButton.BackColor = Color.Blue;
                        selectedButton = tableButton;
                        ban.Text = tenBan;
                        
                    }
                    else
                    {

                        tenb = tenBan;
                        DataTable dt = dtBase.ReadData( $"Select top 1 MaHoaDon from HoaDon hd " +
                            $"join DanhSachBan dsb on hd.MaBan = dsb.MaBan " +
                            $"where TenBan = '{tenb}' " +
                            $" order by NgayXuat  desc");
                        string ma = dt.Rows[0]["MaHoaDon"].ToString();
                        ChiTietDatBan chiTietDatBan = new ChiTietDatBan(tenBan, ma,guna2Panel);
                        chiTietDatBan.Show();
                    }
                };
                flowLayoutPanel1.Controls.Add(tableButton);
            }
            updateBtn();
        }
        string tenb;
        string x;

    }
}
