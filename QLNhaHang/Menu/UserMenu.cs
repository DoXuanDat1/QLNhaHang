using DocumentFormat.OpenXml.Drawing.Charts;
using QLNhaHang.Classes;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLNhaHang.Menu
{
    public partial class UserMenu : UserControl
    {
        Classes.Database dtbase = new Classes.Database();
        public string tongmon;
        public UserMenu()
        {
            InitializeComponent();
            ThemMenu();
            CapNhatTongSoMonAn();
        }


        public void ThemMenu()
        {
            System.Data.DataTable menu = dtbase.ReadData($"Select MaDanhMuc, TenDanhMuc from DanhMuc Where MaDanhMuc != {1} ORDER BY MaDanhMuc");

            foreach (DataRow row in menu.Rows)
            {
                TabPage newTabPage = new TabPage();
                newTabPage.Text = row["TenDanhMuc"].ToString(); 

                // Tạo FlowLayoutPanel để chứa các UserItem
                FlowLayoutPanel flowPanel = new FlowLayoutPanel();
                flowPanel.Dock = DockStyle.Fill;
                flowPanel.Padding = new Padding(5);
                flowPanel.BackColor = Color.LightGray;
                flowPanel.AutoScroll = true;
                string maDanhMuc = row["MaDanhMuc"].ToString();
                newTabPage.Tag = maDanhMuc;

                System.Data.DataTable items;
                if (maDanhMuc == "2") 
                {
                    items = dtbase.ReadData("SELECT * FROM MonAn");
                }
                else
                {
                    items = dtbase.ReadData($"SELECT * FROM MonAn WHERE MaDanhMuc = '{maDanhMuc}'");
                }
                //Tạo món
                foreach (DataRow itemRow in items.Rows)
                {
                    UserMenuItem userItem = new UserMenuItem();
                    userItem.TenMon = itemRow["TenMonAn"].ToString();
                    userItem.GiaTien = itemRow["GiaTien"].ToString();
                    string anhDuongDan = $"ImageMenu/{itemRow["Anh"].ToString()}"; 
                    userItem.Anh = anhDuongDan;
                    userItem.Padding = new Padding(8,3,3,3);
                    

                    // Đăng ký sự kiện khi thêm UserMenuItem vào Tab
                    userItem.MonUpdated += (s, args) => { TabMenu.TabPages.Clear(); ThemMenu(); };
                    userItem.MonDeleted += (s, args) =>
                    {
                        CapNhatTongSoMonAn(); 
                    };


                    flowPanel.Controls.Add(userItem);
                }

                // Thêm FlowLayoutPanel vào TabPage
                newTabPage.Controls.Add(flowPanel);

                // Thêm TabPage vào TabControl
                TabMenu.TabPages.Add(newTabPage);
            }
        }

        private void CapNhatTongSoMonAn()
        {
            System.Data.DataTable dt = dtbase.ReadData("SELECT COUNT(*) AS TongSoMon FROM MonAn");

            if (dt.Rows.Count > 0)
            {
               
                lbTongMon.Text = "Tổng Số Món: " + dt.Rows[0]["TongSoMon"].ToString();
                
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtMonAn.Text.Trim();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                TabPage selectedTab = TabMenu.SelectedTab;

                if (selectedTab != null && selectedTab.Controls.Count > 0)
                {
                    // Giả sử tab có chứa FlowLayoutPanel là control đầu tiên
                    FlowLayoutPanel flowPanel = selectedTab.Controls[0] as FlowLayoutPanel;

                    if (flowPanel != null)
                    {
                        // Lấy mã danh mục từ tab hiện tại
                        string maDanhMuc = selectedTab.Tag?.ToString();

                        System.Data.DataTable searchResults = dtbase.ReadData(
                            $"SELECT * FROM MonAn WHERE " +
                            $"TenMonAn COLLATE SQL_Latin1_General_Cp1253_CI_AI LIKE N'%{keyword}%' " +
                            (maDanhMuc != "2" ? $"AND MaDanhMuc = '{maDanhMuc}'" : ""));

                        if (searchResults.Rows.Count > 0)
                        {
                            // Xóa tất cả các control hiện có trong FlowLayoutPanel trước khi thêm kết quả mới
                            flowPanel.Controls.Clear();

                            foreach (DataRow itemRow in searchResults.Rows)
                            {
                                UserMenuItem userItem = new UserMenuItem
                                {
                                    TenMon = itemRow["TenMonAn"].ToString(),
                                    GiaTien = itemRow["GiaTien"].ToString() ,
                                    Anh = $"ImageMenu/{itemRow["Anh"].ToString()}",
                                    Padding = new Padding(3)
                                };
                                flowPanel.Controls.Add(userItem);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy món ăn nào phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Không có danh mục nào được chọn hoặc danh mục không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void txtMonAn_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMonAn.Text))
            {
                TabPage selectedTab = TabMenu.SelectedTab;

                if (selectedTab != null && selectedTab.Controls.Count > 0)
                {
                    FlowLayoutPanel flowPanel = selectedTab.Controls[0] as FlowLayoutPanel;

                    if (flowPanel != null)
                    {
                        flowPanel.Controls.Clear();

                        string maDanhMuc = selectedTab.Tag?.ToString(); 
                        System.Data.DataTable items;

                        if (maDanhMuc == "2")
                        {
                            items = dtbase.ReadData("SELECT * FROM MonAn");
                        }
                        else
                        {
                            items = dtbase.ReadData($"SELECT * FROM MonAn WHERE MaDanhMuc = '{maDanhMuc}'");
                        }

                        foreach (DataRow itemRow in items.Rows)
                        {
                            UserMenuItem userItem = new UserMenuItem
                            {
                                TenMon = itemRow["TenMonAn"].ToString(),
                                GiaTien = itemRow["GiaTien"].ToString() ,
                                Anh = $"ImageMenu/{itemRow["Anh"].ToString()}",
                                Padding = new Padding(3)
                            };

                            flowPanel.Controls.Add(userItem);
                        }
                    }
                }
            }
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            ThemMon themMon = new ThemMon("Them Mon");
            themMon.MonAdded += ThemMon_MonAdded;
            themMon.MonDeleted += ThemMon_MonDeleted;
            themMon.Show();
        }
        private void ThemMon_MonAdded(object sender, EventArgs e)
        {
            TabMenu.TabPages.Clear();
            ThemMenu();
            CapNhatTongSoMonAn();
        }
        private void ThemMon_MonDeleted(object sender, EventArgs e)
        {
            TabMenu.TabPages.Clear();
            ThemMenu();
            CapNhatTongSoMonAn();
        }

    }
}
