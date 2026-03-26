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
using System.Text.RegularExpressions;
using QLNhaHang.Classes;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace QLNhaHang.QuanLyKho.FormThongTinVaNhapLieu
{
    public partial class Form_ThemNL : Form
    {
        Classes.Database dtBase = new Classes.Database();
        public Form_ThemNL()
        {
            InitializeComponent();
        }
        private bool checkIsValid(string ten)
        {
            bool isValid = true;
            string query = $"SELECT COUNT(*) FROM NguyenLieu WHERE TenNL = N'{ten}'";
            System.Data.DataTable dt = dtBase.ReadData(query);
            if (dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0][0]) > 0)
            {
                isValid = false; 
            }
            return isValid;
        }

    
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTenNl.Text) || string.IsNullOrWhiteSpace(tbDV.Text) || string.IsNullOrWhiteSpace(tbHSD.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }

            if (!Regex.IsMatch(tbHSD.Text.Trim(), @"^\d+$"))
            {
                MessageBox.Show("Hạn sử dụng phải là một số.");
                tbHSD.Text = "";
                tbHSD.Focus();
                return;
            }

            string tenNguyenLieu = tbTenNl.Text.ToString().Trim();

            string donViTinh = tbDV.Text.ToString().Trim();

            if (!int.TryParse(tbHSD.Text.Trim(), out int hanSuDung))
            {
                MessageBox.Show("Hạn sử dụng phải là một số.");
                tbHSD.Focus();
                return;
            }

            if (!checkIsValid(tenNguyenLieu))
            {
                var result = MessageBox.Show("Nguyên liệu này đã tồn tại. Bạn có chắc chắn muốn thêm không?", "Xác Nhận", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    return;
                }
            }

            string query = $"INSERT INTO NguyenLieu ([TenNL], [DonViTinh], [SoLuongTonKho], [HanSuDung]) VALUES (N'{tenNguyenLieu}',N'{donViTinh}', 0 , {hanSuDung})";
            dtBase.ChangeData(query);
            MessageBox.Show("Nguyên liệu đã được thêm vào.");
            this.Close();
        }


    }
}
