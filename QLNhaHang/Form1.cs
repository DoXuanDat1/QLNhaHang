using QLNhaHang;
using QLNhaHang.Interface;
using System;
using System.Data;
using System.Windows.Forms;

namespace QLNhaHang
{
    public partial class Form1 : Form
    {
        Classes.Database dtBase = new Classes.Database();

        public Form1()
        {
            InitializeComponent();
        }

        private void DangNhap_Load(object sender, EventArgs e)
        {
            
        }

        private void btnhuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void ResetLoginForm()
        {
            txttendangnhap.Clear();
            txtmatkhau.Clear();
            txtmatkhau.UseSystemPasswordChar = true;
        }
        private void btndangnhap_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtmatkhau.Text) || string.IsNullOrWhiteSpace(txttendangnhap.Text))
            {
                MessageBox.Show("Bạn phải nhập đầy đủ tên đăng nhập và mật khẩu");
                return;
            }

            DataTable dtnv = dtBase.ReadData($"SELECT * FROM NhanVien WHERE MaNV = '{txttendangnhap.Text}' AND MatKhau = '{txtmatkhau.Text}'");

            if (dtnv.Rows.Count > 0)
            {
                string trangthai = dtnv.Rows[0]["TrangThai"].ToString();

                if (trangthai == "True")
                {
                    string maNV = dtnv.Rows[0]["MaNV"].ToString();
                    Program.MaNV = maNV;
                    string tenNV = dtnv.Rows[0]["HovaTen"].ToString();
                    Program.TenNV = tenNV;

                    string role = dtnv.Rows[0]["MaChucVu"].ToString();
                    Program.MaChucVu = role;
                    Form newForm = null;

                    if (role.Equals("CV001") || role.Equals("CV002"))
                    {
                        newForm = new Admin();
                    }
                    else if (role.Equals("CV003"))
                    {
                        newForm = new NhanVien();
                    }
                    else
                    {
                        MessageBox.Show("Quyền truy cập không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    this.Hide(); 
                    newForm.FormClosed += (s, args) => this.Close(); 
                    newForm.Show();
                }
                else
                {
                    MessageBox.Show("Tài khoản của bạn hiện đang bị khóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtmatkhau_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtmatkhau_IconRightClick(object sender, EventArgs e)
        {          
            if (txtmatkhau.PasswordChar == '\0')
            {                
                txtmatkhau.PasswordChar = '*';
            }
            else
            {
                txtmatkhau.PasswordChar = '\0';
            }
        }
    }
}
