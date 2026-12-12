
using System;
using System.Net;
using System.Windows.Forms;
using QUIZLIVE.shared.Auth;
using QUIZLIVE.client.Services;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmSelectRole : Form
    {
        public FrmSelectRole()
        {
            InitializeComponent();
        }


        private async void btnPlayer_Click(object? sender, EventArgs e)
        {
            string ip = txtServerIP.Text.Trim();

            if (!IPAddress.TryParse(ip, out _))
            {
                MessageBox.Show("Địa chỉ IP không hợp lệ!");
                return;
            }

            btnPlayer.Enabled = false;

            try
            {
                await using var networkService =
                    new ClientNetworkService();
                await networkService.ConnectAsync(ip, 5000);

                MessageBox.Show("Player đã kết nối Server thành công!");
                using FrmPlayerJoin frm = new FrmPlayerJoin(networkService);

                Hide();

                try
                {
                    frm.ShowDialog(this);
                }
                finally
                {
                    Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối Server!\n" + ex.Message,
                    "Lỗi kết nối"
                );
            }
            finally
            {
                btnPlayer.Enabled = true;
            }
        }
        private async void btnHost_Click(object? sender, EventArgs e)
        {
            string ip = txtServerIP.Text.Trim();

            if (!IPAddress.TryParse(ip, out _))
            {
                MessageBox.Show("Dia chi IP khong hop le!");
                return;
            }

            btnHost.Enabled = false;

            try
            {
                await using var networkService =
                    new ClientNetworkService();

                await networkService.ConnectAsync(ip, 5000);

                MessageBox.Show(
                    "Da ket noi Server thanh cong!",
                    "QuizLive"
                );

                using FrmLogin frmLogin =
                    new FrmLogin(networkService);

                Hide();

                try
                {
                    if (frmLogin.ShowDialog(this) == DialogResult.OK)
                    {
                        AuthResponse? thongTinHost = frmLogin.ThongTinHost;

                        if (thongTinHost == null || thongTinHost.HostId == null)
                        {
                            MessageBox.Show("Không nhận được thông tin tài khoản Host!");
                            return;
                        }

                        using Host formHost = new Host(
                            networkService,
                            thongTinHost
                        );

                        formHost.ShowDialog(this);
                    }
                }
                finally
                {
                    Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Khong the ket noi Server!\n" + ex.Message,
                    "Loi ket noi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnHost.Enabled = true;
            }
        }

        private void FrmSelectRole_Load(object sender, EventArgs e)
        {

        }
    }
}
