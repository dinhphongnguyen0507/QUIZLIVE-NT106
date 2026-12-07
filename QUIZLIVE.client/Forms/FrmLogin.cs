
using System;
using System.Drawing;
using System.Windows.Forms;

using QUIZLIVE.client.Services;
using QUIZLIVE.shared.Auth;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly ClientNetworkService _networkService;
        public AuthResponse? ThongTinHost { get; private set; }
        public FrmLogin(ClientNetworkService networkService)
        {
            InitializeComponent();
            _networkService = networkService;
        }

        private void txtUsername_Enter(object? sender, EventArgs e)
        {
            pnlUserLine.BackColor = Color.FromArgb(70, 23, 143);
        }

        private void txtUsername_Leave(object? sender, EventArgs e)
        {
            pnlUserLine.BackColor = Color.FromArgb(210, 212, 220);
        }

        private void txtPassword_Enter(object? sender, EventArgs e)
        {
            pnlPassLine.BackColor = Color.FromArgb(70, 23, 143);
        }

        private void txtPassword_Leave(object? sender, EventArgs e)
        {
            pnlPassLine.BackColor = Color.FromArgb(210, 212, 220);
        }

        private void chkShowPass_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPass.Checked;
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            btnLogin.Enabled = false;

            try
            {
                LoginRequest data = new LoginRequest
                {
                    Username = username,
                    Password = password
                };

                NetworkMessage request = new NetworkMessage
                {
                    Type = MessageTypes.LoginRequest,
                    Data = ProtocolJson.ToElement(data)
                };

                NetworkMessage response =
                    await _networkService.SendRequestAsync(
                        request,
                        MessageTypes.LoginResponse
                    );

                AuthResponse? result =
                    ProtocolJson.ReadData<AuthResponse>(response.Data);

                if (result == null)
                {
                    MessageBox.Show("Phản hồi từ Server không hợp lệ!");
                    return;
                }

                if (result.Success)
                {
                    ThongTinHost = result;
                    MessageBox.Show(
                        result.Message,
                        "Đăng nhập thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(
                        result.Message,
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể đăng nhập!\n" + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                if (!IsDisposed)
                    btnLogin.Enabled = true;
            }
        }

        private void lnkRegister_LinkClicked(
            object? sender,
            LinkLabelLinkClickedEventArgs e)
        {
            using FrmRegister frmRegister =
                new FrmRegister(_networkService);

            Hide();

            try
            {
                frmRegister.ShowDialog(this);
            }
            finally
            {
                Show();
            }
        }
    }
}
