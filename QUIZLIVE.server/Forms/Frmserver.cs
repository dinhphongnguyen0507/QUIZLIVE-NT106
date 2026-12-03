
using QUIZLIVE.server.Database;
using QUIZLIVE.server.Services;
using QUIZLIVE.shared.Auth;
using QUIZLIVE.shared.Messages;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace QUIZLIVE.server
{
    public partial class Frmserver : Form
    {
        private TcpListener? server;
        private bool isClosing = false;

        private readonly AuthService authService = new AuthService();

        public Frmserver()
        {
            InitializeComponent();
        }

        private async void btnStartServer_Click(object sender, EventArgs e)
        {
            try
            {
                server = new TcpListener(IPAddress.Any, 5000);
                server.Start();

                WriteLog("Server dang lang nghe tren port 5000");

                while (!isClosing)
                {
                    TcpClient client = await server.AcceptTcpClientAsync();

                    WriteLog(
                        "Co Client ket noi: " +
                        client.Client.RemoteEndPoint
                    );

                    _ = HandleClientAsync(client);
                }
            }
            catch (SocketException) when (isClosing)
            {
            }
            catch (ObjectDisposedException) when (isClosing)
            {
            }
            catch (Exception ex)
            {
                WriteLog("Loi Server: " + ex.Message);
            }
            finally
            {
                server?.Stop();
                server = null;
                WriteLog("Server da dung.");
            }
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            string address =
                client.Client.RemoteEndPoint?.ToString() ?? "Unknown";

            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(
                    stream, Encoding.UTF8, false, 1024, true))
                using (StreamWriter writer = new StreamWriter(
                    stream, new UTF8Encoding(false), 1024, true))
                {
                    writer.AutoFlush = true;

                    while (!isClosing)
                    {
                        string? line = await reader.ReadLineAsync();

                        if (line == null)
                            break;

                        try
                        {
                            NetworkMessage? request =
                                ProtocolJson.Deserialize<NetworkMessage>(line);

                            if (request == null)
                                continue;

                            WriteLog("Nhan yeu cau: " + request.Type);

                            NetworkMessage response =
                                ProcessRequest(request);

                            string json =
                                ProtocolJson.Serialize(response);

                            await writer.WriteLineAsync(json);
                        }
                        catch (Exception ex)
                        {
                            WriteLog("Loi xu ly du lieu: " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (!isClosing)
                    WriteLog("Loi Client: " + ex.Message);
            }
            finally
            {
                WriteLog("Client ngat ket noi: " + address);
            }
        }

        private NetworkMessage ProcessRequest(NetworkMessage request)
        {
            AuthResponse result;
            string responseType;

            try
            {
                switch (request.Type)
                {
                    case "REGISTER_REQUEST":
                        {
                            RegisterRequest? data =
                                ProtocolJson.ReadData<RegisterRequest>(
                                    request.Data
                                );

                            responseType = "REGISTER_RESPONSE";

                            result = data == null
                                ? new AuthResponse
                                {
                                    Success = false,
                                    Message = "Du lieu dang ky khong hop le."
                                }
                                : authService.Register(data);

                            break;
                        }

                    case "LOGIN_REQUEST":
                        {
                            LoginRequest? data =
                                ProtocolJson.ReadData<LoginRequest>(
                                    request.Data
                                );

                            responseType = "LOGIN_RESPONSE";

                            result = data == null
                                ? new AuthResponse
                                {
                                    Success = false,
                                    Message = "Du lieu dang nhap khong hop le."
                                }
                                : authService.Login(data);

                            break;
                        }

                    default:
                        {
                            responseType = "ERROR";

                            result = new AuthResponse
                            {
                                Success = false,
                                Message = "Yeu cau khong hop le."
                            };

                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                WriteLog("Loi nghiep vu: " + ex.Message);

                responseType = request.Type == "REGISTER_REQUEST"
                    ? "REGISTER_RESPONSE"
                    : "LOGIN_RESPONSE";

                result = new AuthResponse
                {
                    Success = false,
                    Message = "Server khong the xu ly yeu cau."
                };
            }

            return new NetworkMessage
            {
                Type = responseType,
                RequestId = request.RequestId,
                Data = ProtocolJson.ToElement(result)
            };
        }

        private void WriteLog(string message)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => WriteLog(message)));
                return;
            }

            txtlog.AppendText(
                "[" + DateTime.Now.ToString("HH:mm:ss") + "] " +
                message + Environment.NewLine
            );
        }

        private void btnTestDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                using var connection =
                    DatabaseConnection.GetConnection();

                connection.Open();

                MessageBox.Show(
                    "Ket noi SQL Server thanh cong!\n" +
                    "Server: " + connection.DataSource + "\n" +
                    "Database: " + connection.Database,
                    "Thong bao",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ket noi that bai!\n" + ex.Message,
                    "Loi SQL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isClosing = true;
            server?.Stop();

            base.OnFormClosing(e);
        }
    }
}
