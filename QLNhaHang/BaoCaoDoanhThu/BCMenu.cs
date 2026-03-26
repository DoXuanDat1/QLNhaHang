using System;
using System.Windows.Forms;

namespace QLNhaHang.BaoCaoDoanhThu
{
    public partial class BCMenu : UserControl
    {
        private Panel _pnhienthi;

        public BCMenu(Panel pnhienthi)
        {
            InitializeComponent();
            _pnhienthi = pnhienthi;
            var baoCaoDoanhThu = new BCDoanhThu(_pnhienthi);
        }

        private void Addmenu(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            _pnhienthi.Controls.Clear();
            _pnhienthi.Controls.Add(userControl);
            userControl.BringToFront();
            _pnhienthi.Refresh();
        }

        private void btnthu_Click(object sender, EventArgs e)
        {
            BCDoanhThu dt = new BCDoanhThu(_pnhienthi);
            Addmenu(dt);
        }

        private void btnchi_Click(object sender, EventArgs e)
        {
            BCChi chi = new BCChi(_pnhienthi);
            Addmenu(chi);
        }
    }
}
