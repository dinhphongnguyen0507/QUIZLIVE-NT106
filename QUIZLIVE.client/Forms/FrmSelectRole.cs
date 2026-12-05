
using System;
using System.Net;
using System.Windows.Forms;
using QUIZLIVE.client.Services;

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
            using FrmPlayerJoin frm = new FrmPlayerJoin();
            Hide();
            try
            {
                frm.ShowDialog();
            }
            finally
            {
                Show();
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
                    frmLogin.ShowDialog(this);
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
    }
}
