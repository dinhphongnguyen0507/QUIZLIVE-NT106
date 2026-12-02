using System;
using System.Windows.Forms;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmSelectRole : Form
    {
        public FrmSelectRole()
        {
            InitializeComponent();
        }

        private void btnPlayer_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Chức năng Player sẽ được làm ở chặng sau!", "Thông báo");
        }

        private void btnHost_Click(object? sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
            this.Hide();              // Ẩn tạm màn hình chọn vai trò
            frmLogin.ShowDialog();    // Mở màn hình Đăng nhập Host
            this.Show();              // Nếu tắt màn hình Đăng nhập thì hiện lại màn hình chọn vai trò
        }
    }
}