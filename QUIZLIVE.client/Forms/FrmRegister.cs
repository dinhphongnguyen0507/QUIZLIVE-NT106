
using System;
using System.Windows.Forms;

using QUIZLIVE.client.Services;
using QUIZLIVE.shared.Auth;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.client.Forms
{
    public partial class FrmRegister : Form
    {
        private readonly ClientNetworkService _networkService;

        public FrmRegister(ClientNetworkService networkService)
        {
            InitializeComponent();
            _networkService = networkService;
        }

        private async void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPass = txtConfirmPass.Text;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(confirmPass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (username.Any(char.IsWhiteSpace))
            {
                MessageBox.Show("Username không được chứa khoảng trắng!");
                return;
            }

            if (password != confirmPass)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!");
                return;
            }

            btnRegister.Enabled = false;

            try
            {
                RegisterRequest data = new RegisterRequest
                {
                    FullName = fullName,
                    Username = username,
                    Password = password
                };

                NetworkMessage request = new NetworkMessage
                {
                    Type = MessageTypes.RegisterRequest,
                    Data = ProtocolJson.ToElement(data)
                };

                NetworkMessage response =
                    await _networkService.SendRequestAsync(
                        request,
                        MessageTypes.RegisterResponse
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
                    MessageBox.Show(
                        "Đăng ký thành công! Bạn có thể đăng nhập.",
                        "QuizLive",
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
                        "Đăng ký thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể đăng ký!\n" + ex.Message,
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                if (!IsDisposed)
                    btnRegister.Enabled = true;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
